namespace Fossium.WS
{
    using System;
    using Network.Routing; // по идее надо бы на интерфейс заменить для роутера (API вот этой штуки ClientMessageRouter туда впихнуть и из вот этого универсального класса
    // обращаться к интерфейсу, бо сейчас мы из этого универсального класса обращаемся к приложениеспецифичному классу напрямую)
    using System.Threading;
    using System.Threading.Tasks;
    using Core;

    public class WSNetworkService : ICleanUp
    {
        private readonly WebSocketClient _webSocketClient;
        private readonly ClientMessageRouter _router;
        private CleanupController _cleanupController;

        private string _token;
        private SynchronizationContext _unityContext;

        public ClientMessageRouter Router => _router;
        public bool IsConnected => _webSocketClient.IsConnected;
        public Action OnDisconnect { get; set; }

        public WSNetworkService(string serverUrl, CleanupController cleanupController)
        {
            _cleanupController = cleanupController;

            _webSocketClient = new WebSocketClient(serverUrl);
            _router = new ClientMessageRouter();

            _cleanupController.Register(this);
        }

        public void Initialize(SynchronizationContext unityContext)
        {
            _unityContext = unityContext;

            _webSocketClient.OnConnected += HandleConnected;
            _webSocketClient.OnDisconnected += HandleDisconnected;
            _webSocketClient.OnMessageReceived += HandleMessage;
        }

        public async Task OpenWSAndConnect(string token)
        {
            if (string.IsNullOrEmpty(token))
            {
                Logg.LogError("[Network] Token is null!");
                return;
            }

            _token = token;
            await _webSocketClient.OpenWS();
        }

        public bool Send(string json)
        {
            return _webSocketClient.Send(json);
        }

        public void Disconnect()
        {
            _webSocketClient.Disconnect();
        }

        public void Dispose()
        {
            _webSocketClient.OnConnected -= HandleConnected;
            _webSocketClient.OnDisconnected -= HandleDisconnected;
            _webSocketClient.OnMessageReceived -= HandleMessage;
            _webSocketClient.Dispose();
        }

        private void HandleConnected()
        {
            Logg.Log("[Network] Connected, authorizing...");
            _webSocketClient.SendConnectPacket(_token);
            _webSocketClient.StartPing();
        }

        private void HandleDisconnected()
        {
            _webSocketClient.StopPing();

            _unityContext?.Post(_ =>
            {
                Logg.Log("[Network] Disconnected");
                OnDisconnect?.Invoke();
            }, null);

        }

        private void HandleMessage(string json)
        {
            _unityContext?.Post(_ =>
            {
                _router.Route(json);
            }, null);
        }
    }
}