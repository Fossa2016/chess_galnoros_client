namespace Network
{
    using Core;
    using Fossium.FossiumAuth;
    using Fossium.WS;
    using Fossium.FossiumAuth.Models;
    using System;
    using System.Threading.Tasks;
    using Zenject;
    using System.Threading;
    using Newtonsoft.Json;
    using Network.Models;
    using NotificationSystem;
    using static NotificationSystem.AppearingNotification;
    using static EventBus;

    public class NetworkController : ILogin, ICreateAccount, ICleanUp
    {
        public Action OnSuccessLogin { get; set; }

        private BasicLogin _logger;
        private BasicAccountCreator _accCreator;
        private SynchronizationContext _syncContext;
        private WSNetworkService _networkService;
        private CleanupController _cleanupController;
        private float _lifeTimeNotifications = 3f;
        private InputEvents _inputEvents;
        private MatchEvents _matchEvents;

        [Inject] private SessionProvider _sessionProvider;
        [Inject] private User _user;
        [Inject] private SaveLoadManager _saveLoadManager;
        [Inject] private NotificationController _notificationController;

        public NetworkController(WSNetworkService networkService, SynchronizationContext syncContext, CleanupController cleanupController, InputEvents inputEvents, MatchEvents matchEvents)
        {
            _logger = new BasicLogin();
            _accCreator = new BasicAccountCreator();

            _syncContext = syncContext;
            _networkService = networkService;
            _cleanupController = cleanupController;
            _inputEvents = inputEvents;
            _matchEvents = matchEvents;

            _networkService.Initialize(_syncContext);
            _cleanupController.Register(this);

            _inputEvents.OnDrag += SendDragUpdate;
            _inputEvents.OnEndDrag += SendDragEnd;
            _networkService.Router.OnConnect += InformAboutConnecting;
            _matchEvents.OnResignFromUser += HandleUserResignation;
            _matchEvents.OnUserRunAway += HandleUserRunAway;
            _matchEvents.OnDrawAgreementResult += SendUserDrawAgreementResult;
            _matchEvents.OnMakeAskForDraw += SendRequestDraw;
            _networkService.OnDisconnect += HandleDisconnect;
        }

        public async Task<LoginResponse> Login(string id, string password, bool rememberMe)
        {
            LoginResponse response = await _logger.Login(id, password, rememberMe);
                        
            if (response.Result == LoginResult.Success)
            {
                _sessionProvider.SetSession(response.TokenInfo.Token, response.TokenInfo.ExpireTime);

                OnSuccessLogin?.Invoke();

                _user.SetCredentials(response.ClientInfo);

                _ = _networkService.OpenWSAndConnect(response.TokenInfo.Token);

                _notificationController.ShowNotification(C.NotificationsKeys.LoginSuccess, TYPE_NOTIFICATION.Success, _lifeTimeNotifications, false);

                if (rememberMe)
                {
                    Logg.Log("Сохраняем токен");

                    _saveLoadManager.SaveTokenPrefs(response.TokenInfo);
                    _saveLoadManager.SaveUserCredentialsPrefs(response.ClientInfo);
                }
            }
            else
            {
                _notificationController.ShowNotification(C.NotificationsKeys.LoginFailure, TYPE_NOTIFICATION.Failure, _lifeTimeNotifications, false);

                switch (response.Result)
                {
                    case LoginResult.UserNotFound:
                        _notificationController.ShowNotification(C.NotificationsKeys.UserNotFound, TYPE_NOTIFICATION.Failure, _lifeTimeNotifications, false);
                        break;

                    case LoginResult.InvalidPassword:
                        _notificationController.ShowNotification(C.NotificationsKeys.InvalidPassword, TYPE_NOTIFICATION.Failure, _lifeTimeNotifications, false);
                        break;
                }
            }



            return response;
        }
        public async Task<RegisterResponse> CreateAccount(string id, string password, string name, bool rememberMe)
        {
            Logg.Log("Создаём аккаунт");

            RegisterResponse responseRegister = await _accCreator.CreateAccount(id, password, name, rememberMe);

            Logg.Log(responseRegister.Message);

            if (responseRegister.Success)
            {
                LoginResponse responseLogin = await Login(id, password, rememberMe);

                _notificationController.ShowNotification(C.NotificationsKeys.AccountCreated, TYPE_NOTIFICATION.Success, _lifeTimeNotifications, false);
            }
            else
            {
                _notificationController.ShowNotification(C.NotificationsKeys.AccountWasntCreated, TYPE_NOTIFICATION.Failure, _lifeTimeNotifications, false);

                switch (responseRegister.Result)
                {
                    case AccountCreateResult.AlreadyExists:
                        _notificationController.ShowNotification(C.NotificationsKeys.AccountAlreadyExist, TYPE_NOTIFICATION.Failure, _lifeTimeNotifications, false);
                        break;

                    case AccountCreateResult.AllDataFieldsShouldBeFilled:
                        _notificationController.ShowNotification(C.NotificationsKeys.AllDataFieldsShouldBeFilled, TYPE_NOTIFICATION.Failure, _lifeTimeNotifications, false);
                        break;
                }
            }

            return responseRegister; 
        }

        public void SendDragUpdate(string dragFromNotation, float x, float z)
        {
            var packet = new DragUpdatePacket
            {
                Type = PacketType.GameEvent,
                Event = GameEvent.DragUpdate,
                RoomId = _user.CurrentRoomId,
                PiecePosition = dragFromNotation,
                X = x,
                Z = z
            };

            _networkService.Send(JsonConvert.SerializeObject(packet));
        }

        public void SendDragEnd(string dragFromNotation)
        {
            var packet = new DragEndPacket
            {
                Type = PacketType.GameEvent,
                Event = GameEvent.DragEnd,
                RoomId = _user.CurrentRoomId,
                PiecePosition = dragFromNotation,
            };

            _networkService.Send(JsonConvert.SerializeObject(packet));
        }

        public void SendRequestDraw()
        {
            _notificationController.ShowNotification(C.NotificationsKeys.DrawRequestSend, TYPE_NOTIFICATION.Warning, _lifeTimeNotifications, false);  
            var packet = new SuggestDrawRequest
            {
                Type = PacketType.GameEvent,
                Event = GameEvent.DrawRequest,
                RoomId = _user.CurrentRoomId,
            };

            _networkService.Send(JsonConvert.SerializeObject(packet));
        }

        public void SendUserDrawAgreementResult(bool isAgree) // отправляем, согласились мы или нет
        {
            var packet = new SuggestDrawResponse
            {
                Type = PacketType.GameEvent,
                Event = GameEvent.DrawResponse,
                RoomId = _user.CurrentRoomId,
                IsAgree = isAgree
            };

            _networkService.Send(JsonConvert.SerializeObject(packet));
        }

        private void InformAboutConnecting()
        {
            _notificationController.ShowNotification(C.NotificationsKeys.ServerConnectSuccess, TYPE_NOTIFICATION.Success, _lifeTimeNotifications, false);
        }

        private void HandleUserResignation()
        {
            var packet = new GameEndedPacket
            {
                Type = PacketType.GameEvent,
                Event = GameEvent.GameEnded,
                RoomId = _user.CurrentRoomId,
                Reason = GameEndReason.Resignation,
                Winner = _user.PlayColour == ClassicChess.ChessLogic.PieceColor.White? ClassicChess.ChessLogic.PieceColor.Black : ClassicChess.ChessLogic.PieceColor.White
            };

            _networkService.Send(JsonConvert.SerializeObject(packet));
        }

        private void HandleUserRunAway()
        {
            var packet = new GameEndedPacket
            {
                Type = PacketType.GameEvent,
                Event = GameEvent.GameEnded,
                RoomId = _user.CurrentRoomId,
                Reason = GameEndReason.RuningAway,
                Winner = _user.PlayColour == ClassicChess.ChessLogic.PieceColor.White ? ClassicChess.ChessLogic.PieceColor.Black : ClassicChess.ChessLogic.PieceColor.White
            };

            _networkService.Send(JsonConvert.SerializeObject(packet));
        }

        private void HandleDisconnect()
        {
            _notificationController.ShowNotification(C.NotificationsKeys.NoServerDestination, TYPE_NOTIFICATION.Failure, 4f, false);
        }

        public void Dispose()
        {
            _inputEvents.OnDrag -= SendDragUpdate;
            _inputEvents.OnEndDrag -= SendDragEnd;
            _networkService.Router.OnConnect -= InformAboutConnecting;
            _matchEvents.OnResignFromUser -= HandleUserResignation;
            _matchEvents.OnUserRunAway -= HandleUserRunAway;
            _matchEvents.OnDrawAgreementResult -= SendUserDrawAgreementResult;
            _matchEvents.OnMakeAskForDraw -= SendRequestDraw;
            _networkService.OnDisconnect -= HandleDisconnect;
        }
    }
}