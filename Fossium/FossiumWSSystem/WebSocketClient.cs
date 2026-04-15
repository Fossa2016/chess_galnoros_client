namespace Fossium.WS
{
    using Newtonsoft.Json;
    using System;
    using Network.Models;
    using System.Threading;
    using System.Threading.Tasks;
    using WebSocketSharp;
    using Core;

    public class WebSocketClient : ICleanUp
    {
        private WebSocket _socket;
        private CancellationTokenSource _pingCts;
        private CancellationTokenSource _reconnectCts;

        private readonly string _serverUrl;
        private readonly int _pingIntervalMs;
        private readonly int _reconnectInterval;

        private TaskCompletionSource<bool> _connectTcs;
        private DateTime _connectingSince;
        private bool _disposed;

        public Action OnConnected { get; set; }
        public event Action OnDisconnected;
        public event Action<string> OnMessageReceived;

        public bool IsConnected =>
            _socket?.ReadyState == WebSocketState.Open;

        public WebSocketClient(string serverUrl, int pingIntervalMs = 3000, int reconnectInterval =  5000)
        {
            _serverUrl = serverUrl;
            _pingIntervalMs = pingIntervalMs;
            _reconnectInterval = reconnectInterval;
        }


        //Вместо вызова OnConnected из OnOpen — делаем это снаружи
        public async Task<bool> OpenWS()
        {
            Reset();

            _connectTcs = new TaskCompletionSource<bool>();
            _socket = new WebSocket(_serverUrl);

            _socket.OnOpen += (s, e) =>
            {
                Logg.Log("[WS] Connected");
                _connectingSince = DateTime.MinValue;
                StopReconnect();
                _connectTcs.TrySetResult(true);
                // НЕ вызываем OnConnected здесь!
            };

            _socket.OnMessage += (s, e) =>
            {
                if (e.IsText)
                {
                    OnMessageReceived?.Invoke(e.Data);
                }
            };

            _socket.OnError += (s, e) =>
            {
                Logg.LogError("[WS] Error: " + e.Message);
                _connectTcs.TrySetResult(false); // не exception, а false
            };

            _socket.OnClose += (s, e) =>
            {
                Logg.Log($"[WS] Closed: {e.Code} - {e.Reason}");

                if (!_connectTcs.Task.IsCompleted)
                    _connectTcs.TrySetResult(false);

                OnDisconnected?.Invoke();

                if (_disposed) return;
                StartReconnect();
            };

            _connectingSince = DateTime.UtcNow;
            _socket.ConnectAsync();

            bool connected = await _connectTcs.Task;

            if (connected)
            {
                OnConnected?.Invoke(); // ← БЕЗОПАСНО, вне OnOpen callback'а
            }

            return connected;
        }

        public void SendConnectPacket(string token)
        {
            if (!IsConnected)
            {
                Logg.LogError("[WS] Cannot authorize — not connected");
                return;
            }

            ConnectPacket packet = new()
            {
                Type = PacketType.Connect,
                Token = token
            };

            Send(JsonConvert.SerializeObject(packet));
        }

        public bool Send(string json)
        {
            if (!IsConnected)
            {
                Logg.LogError("[WS] Cannot send — not connected");
                return false;
            }

            try
            {
                _socket.Send(json);
                return true;
            }
            catch (Exception e)
            {
                Logg.LogError("[WS] Send failed: " + e.Message);
                return false;
            }
        }

        public void Disconnect()
        {
            StopPing();

            if (_socket == null) return;

            try
            {
                if (_socket.ReadyState == WebSocketState.Open)
                {
                    _socket.Close();
                }
            }
            catch (Exception e)
            {
                Logg.LogWarning("[WS] Disconnect error: " + e.Message);
            }
        }

        public void StartPing()
        {
            StopPing();
            _pingCts = new CancellationTokenSource();
            _ = PingLoop(_pingCts.Token);
        }

        public void StopPing()
        {
            _pingCts?.Cancel();
            _pingCts?.Dispose();
            _pingCts = null;
        }

        // Полное уничтожение — вызывается из CleanupController
        public void Dispose()
        {
            _disposed = true;

            _reconnectCts?.Cancel();
            _reconnectCts?.Dispose();
            _reconnectCts = null;

            StopPing();
            CloseSocket();
        }

        // Сброс текущего соединения перед новым — вызывается из OpenWS и ReconnectLoop
        private void Reset()
        {
            StopPing();
            CloseSocket();
        }

        private void CloseSocket()
        {
            if (_socket == null) return;

            try { _socket.Close(); }
            catch { }

            _socket = null;
        }

        private async Task PingLoop(CancellationToken token)
        {
            string pingJson = JsonConvert.SerializeObject(new BasePacket() { Type = PacketType.Ping });

            try
            {
                while (!token.IsCancellationRequested)
                {
                    await Task.Delay(_pingIntervalMs, token);

                    if (!IsConnected) continue;

                    Send(pingJson);
                }
            }
            catch (OperationCanceledException)
            {
            }
            catch (Exception e)
            {
                Logg.LogError("[WS] Ping error: " + e.Message);
            }
        }

        private void StopReconnect()
        {
            var cts = Interlocked.Exchange(ref _reconnectCts, null);
            // ↑ Атомарно: забрал ссылку И обнулил поле за одну операцию

            if (cts == null) return;

            cts.Cancel();
            cts.Dispose();
        }

        private void StartReconnect()
        {
            StopReconnect();
            _reconnectCts = new CancellationTokenSource();
            _ = ReconnectLoop(_reconnectCts.Token);
        }

        private async Task ReconnectLoop(CancellationToken token) 
        {
            while (!token.IsCancellationRequested)
            {
                await Task.Delay(_reconnectInterval, token);

                if (IsConnected)
                    continue;

                Logg.Log("[WS] Reconnecting...");

                try
                {
                    await OpenWS();
                }
                catch (Exception e)
                {
                    Logg.LogError("[WS] Reconnect failed: " + e.Message);
                }
            }
        }
    }
}
