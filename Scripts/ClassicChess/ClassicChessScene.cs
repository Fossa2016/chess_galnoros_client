namespace ClassicChess
{
    using CameraMovementSystem;
    using Chess;
    using ClassicChess.ChessLogic;
    using Core;
    using Core.InputSystem;
    using Fossium.WS;
    using Network;
    using Network.Models;
    using Newtonsoft.Json;
    using NotificationSystem;
    using NotificationSystem.Chess;
    using System;
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using UnityEngine;
    using Zenject;

    public class ClassicChessScene : SceneUI, ICleanUp
    {
        public event Action OnMatchFinished;
        public event Action OnUserTurn;
        public event Action OnEnemyTurn;

        [SerializeField] private Transform _tCellsContainer;
        [SerializeField] private Transform _tGameResultNotifPlace;
        [SerializeField] private EnvironmentState _offEnvState;
        [SerializeField] private ChessNotificationTheme _victoryTheme;
        [SerializeField] private ChessNotificationTheme _defeatTheme;
        [SerializeField] private ChessNotificationTheme _drawTheme;
        [SerializeField] private CellModificator _checkModificator;
        [SerializeField] private CellModificator _stalemateModificator;

        [Inject] private User _user;
        [Inject] private CameraMovementController _cameraMovementController;
        [Inject] private SceneEnvironmentController _sceneEnvironmentController;
        [Inject] private CameraNavigationClassicChess _cameraNavigation;
        [Inject] private WSNetworkService _wsService;
        [Inject] private InputManager _inputManager;
        [Inject] private SceneController _sceneController;

        private EventBus.MatchEvents _matchEvents;
        private BoardState _boardState;
        private ChessArbitrator _arbitrator;
        private CleanupController _cleanupController;
        private int _timeDelayBeforeNotice = 2000;
        private AppearingNotification _notificationWaitingEnemy;

        private ReplayableEvent<bool> _enemyReadyWaiter = new();
        private CancellationTokenSource _ctsWaitEnemy = new();
        private CancellationTokenSource _ctsDelayBeforeNotice = new();

        public bool MatchFinished { get; set; } = false;
        public bool EnemyHasCome { get; set; } = false;

        [Inject]
        public void Construct(BoardState boardState, ChessArbitrator arbitrator, CleanupController cleanupController, EventBus.MatchEvents matchEvents)
        {
            _boardState = boardState;
            _arbitrator = arbitrator;
            _cleanupController = cleanupController;
            _matchEvents = matchEvents;
            
            _wsService.Router.OnAllReady += AllReady;
            _matchEvents.OnMatchFinished += PrcoessMatchFinishing;
            _matchEvents.OnCheck += ProcessCheck;
            _matchEvents.OnCheckmate += ProcessCheckmate;
            _matchEvents.OnDrawResponsed += ProcessDrawResponse;
            _matchEvents.OnTurnChanged += HandleTurnChanged;
        }

        protected override void Awake()
        {
            base.Awake();

            _boardState.BuildFromScene(_tCellsContainer);
            notifPlacementRegistryChess.RegisterGameResultNotificationPlace(_tGameResultNotifPlace);            
        }

        private async void Start()
        {
            _inputManager.SetIgnoreClickableStuff(true);

            SetAllUITransparent(0f);

            CancellationToken tokenWaitEnemy = _ctsWaitEnemy.Token;
            CancellationToken tokenDelayNotice = _ctsDelayBeforeNotice.Token;

            //_ = _sceneEnvironmentController.RiseAsync(2f);
            //ProcessCheckForUser(PieceColor.White);
            List<TargetPointCameraMove> way = _user.PlayColour == PieceColor.White ? _cameraNavigation.whiteSideWay : _cameraNavigation.blackSideWay;
            //await _cameraMovementController.ProcessMovementThroughPoints(Camera.main, way);
            
            Timeline timeline = new Timeline()
                .At(0, () => _cameraMovementController.ProcessMovementThroughPoints(Camera.main, way))
                .At(0.2f, () => _sceneEnvironmentController.RiseAsync(2f));

            await timeline.Play();

            _ = DelayBeforeWaitingNotice(tokenDelayNotice);
            _ = RiseAllUI(0.5f);

            PlayerReady();
            //_matchEvents.OnDrawRequested?.Invoke();
            Logg.Log("Ожидаем врага");
            EnemyHasCome = await WaitEnemy(tokenWaitEnemy);
            //bool enemyHasCome = true;

            if (EnemyHasCome)
            {
                Logg.Log("Дождались врага");

                _notificationWaitingEnemy = notificationController.ShowNotification(C.NotificationsKeys.GameStarted, AppearingNotification.TYPE_NOTIFICATION.Success, 3, false);

                _ = _arbitrator.StartGame(_user.PlayColour);
            }
            else
            {
                Logg.Log("Враг по какой-то причине не прибыл (canceled waiting)");

                _notificationWaitingEnemy = notificationController.ShowNotification(C.NotificationsKeys.EnemyHaveCouldntJoin, AppearingNotification.TYPE_NOTIFICATION.Warning, 3, false);
            }

            if (_notificationWaitingEnemy != null)
            {
                _notificationWaitingEnemy.StartFadeNotification();
            }

            _inputManager.SetIgnoreClickableStuff(false);
        }

        private async Task<bool> WaitEnemy(CancellationToken token)
        {
            try
            {
                await _enemyReadyWaiter.WaitAsync(token);
                return true;
            }
            catch
            {
                Logg.Log("Waiting for an enemy was canceled");
                return false;
            }
            finally
            {
                _ctsDelayBeforeNotice?.Cancel();
            }
        }

        private void AllReady(AllReadyEventInfo info)
        {
            _enemyReadyWaiter.Publish(true);
        }

        private void PlayerReady()
        {
            PlayerReadyEventInfo request = new PlayerReadyEventInfo()
            {
                Type = PacketType.RoomEvent,
                RoomId = _user.CurrentRoomId,
                Event = RoomEvent.PlayerReady,
            };

            string json = JsonConvert.SerializeObject(request);

            _wsService.Send(json);
        }

        private async Task DelayBeforeWaitingNotice(CancellationToken token)
        {
            try
            {
                await Task.Delay(_timeDelayBeforeNotice, token);

                _notificationWaitingEnemy = notificationController.ShowNotification(C.NotificationsKeys.WaitingForEnemy, AppearingNotification.TYPE_NOTIFICATION.Warning, -1, false);
            }
            catch (OperationCanceledException) { }
        }
               

        private async void PrcoessMatchFinishing(ChessArbitrator.MatchResult matchResult)
        {
            switch (matchResult)
            {
                case ChessArbitrator.MatchResult.Victory:
                    notificationController.ShowChessNotification(_victoryTheme, C.NotificationsKeys.YouHaveWon, AppearingNotification.TYPE_NOTIFICATION.Specified, 4, false);
                    break;

                case ChessArbitrator.MatchResult.Defeat:
                    notificationController.ShowChessNotification(_defeatTheme, C.NotificationsKeys.YouWasDefeated, AppearingNotification.TYPE_NOTIFICATION.Specified, 4, false);
                    break;

                case ChessArbitrator.MatchResult.Draw:
                    notificationController.ShowChessNotification(_drawTheme, C.NotificationsKeys.Draw, AppearingNotification.TYPE_NOTIFICATION.Specified, 4, false);
                    break;

                case ChessArbitrator.MatchResult.UserResigned:
                    notificationController.ShowChessNotification(_defeatTheme, C.NotificationsKeys.YouResigned, AppearingNotification.TYPE_NOTIFICATION.Specified, 4, false);
                    break;

                case ChessArbitrator.MatchResult.UserRunAway:
                    MatchFinished = true;
                    notificationController.ShowChessNotification(_defeatTheme, C.NotificationsKeys.YouRunAway, AppearingNotification.TYPE_NOTIFICATION.Specified, 2, false);
                    await Task.Delay(2000);
                    _ = TranslateIntoMainMenu();
                    break;

                case ChessArbitrator.MatchResult.EnemyResigned:
                    notificationController.ShowChessNotification(_victoryTheme, C.NotificationsKeys.EnemyResigned, AppearingNotification.TYPE_NOTIFICATION.Specified, 4, false);
                    break;

                case ChessArbitrator.MatchResult.EnemyRunAway:
                    notificationController.ShowChessNotification(_victoryTheme, C.NotificationsKeys.EnemyRunAway, AppearingNotification.TYPE_NOTIFICATION.Specified, 4, false);
                    break;

                case ChessArbitrator.MatchResult.Disconnect:
                    notificationController.ShowNotification(C.NotificationsKeys.EnemyLostConnectionToServer, AppearingNotification.TYPE_NOTIFICATION.Warning, 4, false);
                    notificationController.ShowChessNotification(_victoryTheme, C.NotificationsKeys.YouHaveWon, AppearingNotification.TYPE_NOTIFICATION.Specified, 4, false);
                    break;

                default:
                    Logg.LogWarning("Необработанное окончание матча со стороны UI");
                    break;
            }

            MatchFinished = true;
            OnMatchFinished?.Invoke();
        }

        public async Task TranslateIntoMainMenu()
        {
            _inputManager.SetIgnoreClickableStuff(true);
            _ = FadeAllUI(0.5f);
            await _sceneEnvironmentController.FadeLightsAndSkyboxAsync(1f, _offEnvState);
            _sceneController.ChangeScene(C.Scenes.MainMenu);
        }

        private void HandleTurnChanged(PieceColor colourCurrentTurn)
        {
            if (_user.PlayColour == colourCurrentTurn)
            {
                OnUserTurn?.Invoke();
            }
            else
            {
                OnEnemyTurn?.Invoke();
            }
        }

        #region Check and Checkmate visual

        private Cell3D _userCheckCell;
        private Cell3D _enemyCheckCell;

        private void ProcessCheck(PieceColor colour)
        {
            ApplyKingVisualization(colour, Cell3D.CellVisualization.Check);
        }

        private void ProcessCheckmate(PieceColor colour)
        {
            ApplyKingVisualization(colour, Cell3D.CellVisualization.Checkmate);
        }

        private void ApplyKingVisualization(PieceColor colour, Cell3D.CellVisualization visualization)
        {
            KingPiece king = _boardState.GetKingByColour(colour);
            Cell3D cell = king.CurrentCell.View;
            cell.ApplyVisualization(visualization);

            if (colour == _user.PlayColour)
            {
                if (visualization == Cell3D.CellVisualization.Check)
                {
                    notificationController.ShowNotification(C.NotificationsKeys.Check, AppearingNotification.TYPE_NOTIFICATION.Warning, 2f, false);
                }

                _userCheckCell = cell;
                _matchEvents.OnUserMoveWasMade += ResetUserCheckCell;
            }
            else
            {
                _enemyCheckCell = cell;
                _matchEvents.OnEnemyMoveWasMade += ResetEnemyCheckCell;
            }
        }

        private void ResetUserCheckCell()
        {
            _matchEvents.OnUserMoveWasMade -= ResetUserCheckCell;

            if (_userCheckCell != null)
            {
                _userCheckCell.ApplyVisualization(Cell3D.CellVisualization.Default);
                _userCheckCell = null;
            }
        }

        private void ResetEnemyCheckCell()
        {
            _matchEvents.OnEnemyMoveWasMade -= ResetEnemyCheckCell;

            if (_enemyCheckCell != null)
            {
                _enemyCheckCell.ApplyVisualization(Cell3D.CellVisualization.Default);
                _enemyCheckCell = null;
            }
        }

        #endregion

        private void ProcessDrawResponse(bool isAgree)
        {
            Logg.Log("Ответ врага на наше вопрошение о ничьей: " + isAgree);
            if (isAgree)
            {
                notificationController.ShowNotification(C.NotificationsKeys.YourDrawRequestWasAgreed, AppearingNotification.TYPE_NOTIFICATION.Success, 4, false);
                PrcoessMatchFinishing(ChessArbitrator.MatchResult.Draw);
            }
            else
            {
                notificationController.ShowNotification(C.NotificationsKeys.YourDrawRequestWasRefused, AppearingNotification.TYPE_NOTIFICATION.Warning, 4, false);
            }            
        }

        public override void Dispose()
        {
            base.Dispose();

            _wsService.Router.OnAllReady -= AllReady;
            _matchEvents.OnMatchFinished -= PrcoessMatchFinishing;
            _matchEvents.OnCheck -= ProcessCheck;
            _matchEvents.OnCheckmate -= ProcessCheckmate;
            _matchEvents.OnDrawResponsed -= ProcessDrawResponse;
            _matchEvents.OnUserMoveWasMade -= ResetUserCheckCell;
            _matchEvents.OnEnemyMoveWasMade -= ResetEnemyCheckCell;
            _matchEvents.OnTurnChanged -= HandleTurnChanged;

            if (_ctsWaitEnemy != null)
            {
                _ctsWaitEnemy.Cancel();
                _ctsWaitEnemy.Dispose();
                _ctsWaitEnemy = null;
            }

            if (_ctsDelayBeforeNotice != null)
            {
                _ctsDelayBeforeNotice.Cancel();
                _ctsDelayBeforeNotice.Dispose(); 
                _ctsDelayBeforeNotice = null;
            }
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();

            notifPlacementRegistryChess.UnregisterGameResultNotificationPlace(_tGameResultNotifPlace);
        }
    }
}