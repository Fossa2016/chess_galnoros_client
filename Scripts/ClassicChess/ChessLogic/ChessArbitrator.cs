namespace ClassicChess.ChessLogic
{
    using Chess;
    using Core;
    using Fossium.WS;
    using Network;
    using Network.Models;
    using Newtonsoft.Json;
    using NotificationSystem;
    using System;
    using System.Drawing;
    using System.Threading;
    using System.Threading.Tasks;
    using UnityEngine;
    using Zenject;
    using static EventBus;

    public class ChessArbitrator : ICleanUp
    {
        public enum MatchResult { Victory, Defeat, Draw, EnemyResigned, EnemyRunAway, UserResigned, UserRunAway, Disconnect }

        [Inject] private User _user;
        [Inject] private BoardState _boardState;

        private MatchEvents _matchEvents;
        private WSNetworkService _wsService;
        private bool _gameFinished = false;
        private PieceColor _currentTurn;
        private CleanupController _cleanupController;
        private CheckController _checkController;
        private CancellationTokenSource _ctsStopGame;
        private TaskCompletionSource<bool> _tcsUserMove;
        private TaskCompletionSource<bool> _tcsPromotionChoice;
        private TaskCompletionSource<MoveResultPacket> _tcsEnemyMove;


        public PieceType? LastPromotion { get; set; }
        public string LastMoveFrom { get; set; }
        public string LastMoveTo { get; set; }
        public PieceColor UserColour { get; set; }
        public bool UserTurn => _currentTurn == UserColour;

        public Action OnMoveWasMade { get; set; }

        public ChessArbitrator(CleanupController cleanupController, CheckController checkController, WSNetworkService wsService, MatchEvents matchEvents)
        {
            _cleanupController = cleanupController; 
            _checkController = checkController;
            _wsService = wsService;
            _matchEvents = matchEvents;

            _checkController.OnCheckmate += HandleCheckmate;
            _checkController.OnStalemate += HandleStalemate;
            _checkController.OnCheck += HandleCheck; 
            _wsService.Router.GameEventsRouter.OnMoveMade += EnemyMoveWasMade;
            _wsService.Router.GameEventsRouter.OnDragUpdate += HandleDragUpdate;
            _wsService.Router.GameEventsRouter.OnDragEnd += HandleDragEnd;
            _wsService.Router.GameEventsRouter.OnGameEnded += HandleEndGamePacket;
            _wsService.Router.GameEventsRouter.OnDrawRequest += HandleDrawRequest;
            _wsService.Router.GameEventsRouter.OnDrawResponse += HandleDrawResponse;
            _matchEvents.OnResignFromUser += HandleUserResignation;
            _matchEvents.OnUserRunAway += HandleUserRunAway;
            _matchEvents.OnDrawAgreementResult += HandleUserAgreementResult;
            _matchEvents.OnDrawResponsed += HandleDraw;

            _cleanupController.RegisterDisposeSceneChanged(this);
        }

        public async Task StartGame(PieceColor? colour)
        {
            Logg.Log("Начали игру!");
            if (colour == null)
            {
                Logg.Log("Не инициализирован цвет игрока при старте игры");
                return;
            }

            InitializeGameConditions((PieceColor)colour);

            OnMoveWasMade += UserMoveWasMade;

            await Task.WhenAll(UserReadyForGame(), EnemyReadyForGame());

            while (!_gameFinished)
            {
                try
                {
                    _ctsStopGame?.Cancel();
                    _ctsStopGame?.Dispose();
                    _ctsStopGame = new CancellationTokenSource();

                    CancellationToken token = _ctsStopGame.Token;

                    Logg.Log("Сейчас ваш ход:" + UserTurn);

                    if (UserTurn)
                    {
                        await WaitingYourMove(token);
                    }
                    else
                    {
                        await WaitingEnemyMove(token);
                    }

                    _currentTurn = _currentTurn == PieceColor.White
                        ? PieceColor.Black
                        : PieceColor.White;

                    _checkController.EvaluatePosition(_currentTurn);

                    _matchEvents.OnTurnChanged?.Invoke(_currentTurn);
                }
                catch (TaskCanceledException)
                {
                    break;
                }
            }

            Logg.Log("Матч закончили");

            _ctsStopGame?.Cancel();
            _ctsStopGame?.Dispose();
            _ctsStopGame = null;
        }

        public void InitializeGameConditions(PieceColor colour)
        {
            UserColour = colour;
            _currentTurn = PieceColor.White;
            _matchEvents.OnTurnChanged?.Invoke(_currentTurn);
        }

        public void StopGame()
        {
            if (_user.PlayColour != null)
            {
                _currentTurn = (PieceColor)_user.PlayColour;
            }

            CloseCurrentRoom(); // потом в более подобающее место засунем // по идее надо вынести это в интерфейс для общего обработчика происходящего с видом
                                // ProcessFinishMatchWithResult(MatchResult)

            _gameFinished = true;

            _ctsStopGame?.Cancel();
            _ctsStopGame?.Dispose();
            _ctsStopGame = null;

            _tcsUserMove?.TrySetCanceled();
            _tcsUserMove = null;

            _tcsEnemyMove?.TrySetCanceled();
            _tcsEnemyMove = null;

            _tcsPromotionChoice?.TrySetCanceled();
            _tcsPromotionChoice = null;
        }

        public async Task WaitForPromotion()
        {
            _tcsPromotionChoice = new();
            try
            {
                await _tcsPromotionChoice.Task;
            }
            catch (TaskCanceledException)
            {
                Logg.Log("[Arbitrator] Promotion canceled");
            }
        }

        public void PromotionFinished()
        {
            _tcsPromotionChoice?.TrySetResult(true);
        }

        private async Task UserReadyForGame()
        {
            await Task.Yield();
        }
        private async Task EnemyReadyForGame()
        {
            await Task.Yield();
        }

        private async Task WaitingYourMove(CancellationToken token)
        {
            _tcsUserMove = new();
            await _tcsUserMove.Task;

            MovePacket packet = new MovePacket
            {
                Type = PacketType.GameEvent,
                Event = GameEvent.MoveMade,
                RoomId = _user.CurrentRoomId,
                From = LastMoveFrom,
                To = LastMoveTo,
                Promotion = LastPromotion,
            };

            LastPromotion = null;

            _wsService.Send(JsonConvert.SerializeObject(packet));

            _matchEvents.OnUserMoveWasMade?.Invoke();

            Logg.Log("Вы походили!");
        }

        private async Task WaitingEnemyMove(CancellationToken token)
        {
            _tcsEnemyMove = new();
            MoveResultPacket move = await _tcsEnemyMove.Task;

            Cell fromCell = _boardState.GetCell(move.From);
            Cell toCell = _boardState.GetCell(move.To);

            ChessPiece piece = fromCell.Piece;

            if (piece == null)
            {
                Logg.LogError($"[Arbitrator] No piece at {move.From}");
                return;
            }

            if (piece.View.IsDragging)
                piece.View.StopDrag(new Vector3(toCell.View.transform.position.x,
                    toCell.View.transform.position.y + C.NumValues.StringPieceYOffset,
                    toCell.View.transform.position.z));

            piece.ForceMove(toCell);
             
            // Превращение пешки
            if (move.Promotion != null && piece is PawnPiece pawn)
            {
                _boardState.PromotePawn(pawn, move.Promotion.Value);
            }

            _matchEvents.OnEnemyMoveWasMade?.Invoke();

            Logg.Log("Враг походил!");
        }

        private void UserMoveWasMade()
        {
            _tcsUserMove?.TrySetResult(true);
        }
        private void EnemyMoveWasMade(MoveResultPacket move)
        {
            _tcsEnemyMove?.TrySetResult(move);
        }

        private void HandleCheck(PieceColor color)
        {
            Logg.Log($"Шах королю {color}!");

            _matchEvents.OnCheck?.Invoke(color);            
        }

        private void HandleCheckmate(PieceColor color)
        {
            Logg.Log($"Мат! {color} проиграл!");

            _matchEvents.OnMatchFinished?.Invoke(_user.PlayColour == color? MatchResult.Defeat : MatchResult.Victory);
            _matchEvents.OnCheckmate?.Invoke(color);

            //CloseCurrentRoom(); // потом в более подобающее место засунем // по идее надо вынести это в интерфейс для общего обработчика происходящего с видом
            // ProcessFinishMatchWithResult(MatchResult)
            StopGame();
        }

        private void HandleStalemate()
        {
            Logg.Log("Пат!");

            HandleDraw(true);
        }

        private void CloseCurrentRoom()
        {
            if (_user.CurrentRoomId == null) return;

            CloseRoomRequest request = new CloseRoomRequest
            {
                Type = PacketType.CloseRoom,
                RoomId = _user.CurrentRoomId
            };

            _wsService.Send(JsonConvert.SerializeObject(request));
            _user.CurrentRoomId = null;
        }

        private void HandleUserResignation()
        {
            _matchEvents.OnMatchFinished?.Invoke(MatchResult.UserResigned);
            StopGame();
        }

        private void HandleUserRunAway()
        {
            _matchEvents.OnMatchFinished?.Invoke(MatchResult.UserRunAway);
            StopGame();
        }

        private void HandleEndGamePacket(GameEndedPacket packet)
        {
            if (_gameFinished) return; // хотя по идее такого тут быть и не может, у нас архитектур исключает подобное, но на всякий...
            // хотя может быть такое, что мы сдались, у нас локально поражение засчитано, но при этом врага ещё не успели уведомить, и он в это время тоже сдался...
            // и в итоге... к нам его сдача придёт. Что любопытно, тогда на сервере поражение засчитает (и закроет сессию там!) тому, от кого первого туда сигнал дойдёт.
            // сигнал второго проигнорируется. Но если мы сдадимся, и враг сдастся, и от него быстрее нашего придёт эта иноформации на сервер, то он перешлёт это нам.
            // Но у нас вот введена проверка выше, так что всё в порядке. Что ж, проверка эта действительно нужна.
                        
            Logg.Log("Враг уведомил о завершении игры путём " + packet.Reason);

            StopGame();

            switch (packet.Reason)
            {
                case GameEndReason.Resignation:
                    _matchEvents.OnMatchFinished?.Invoke(MatchResult.EnemyResigned);                    
                    break;

                case GameEndReason.RuningAway:
                    _matchEvents.OnMatchFinished?.Invoke(MatchResult.EnemyRunAway);                    
                    break;

                case GameEndReason.Disconnect:
                    _matchEvents.OnMatchFinished?.Invoke(MatchResult.Disconnect);                    
                    break;
            }
        }

        #region Drag mechanic

        private float posYPickedUp = C.NumValues.PickedUpPieceYOffset + C.NumValues.StringPieceYOffset;
        private void HandleDragUpdate(DragUpdatePacket packet)
        {
            Cell cell = _boardState.GetCell(packet.PiecePosition);
            if (cell?.Piece == null) return;

            Figure3D view = cell.Piece.View;

            Vector3 target = new Vector3(packet.X, cell.View.transform.position.y + posYPickedUp, packet.Z);
            if (!view.IsDragging)
            {
                view.StartDrag(target);
            }
            else
            {
                view.UpdateTarget(target);
            }
        }

        private void HandleDragEnd(DragEndPacket packet)
        {
            Cell cell = _boardState.GetCell(packet.PiecePosition);
            if (cell?.Piece == null) return;

            Figure3D view = cell.Piece.View;

            Vector3 cellPos = cell.View.transform.position;

            Vector3 returnPos = new Vector3(
                cellPos.x,
                cellPos.y + C.NumValues.StringPieceYOffset,
                cellPos.z
            );

            if (view.IsDragging)
            {
                Logg.Log("Закончили, ебать нахуй");
                view.StopDrag(returnPos);
            }
        }

        #endregion

        #region Draw mechanic

        private void HandleDrawRequest(SuggestDrawRequest request) // нас вопрошают о ничьей
        {
            _matchEvents.OnDrawRequested?.Invoke();
        }
        private void HandleDrawResponse(SuggestDrawResponse response) //  нам ответили на наше прошение
        {
            _matchEvents.OnDrawResponsed?.Invoke(response.IsAgree);
        }

        public void HandleUserAgreementResult(bool isAgree) // локально обрабатываем наш ответ на прошение врага
        { 
            if (isAgree)
            {
                Logg.Log("Мы согласились на ничью");

                HandleDraw(isAgree);
            }
        }

        private void HandleDraw(bool isDraw) // по идее это всда ничья. Сделана заглушка для подписки на событие _matchEvents.OnDrawResponsed. Надо бы сделать обёртку...
        {
            if (isDraw)
            {
                Logg.Log("Ничья");

                _matchEvents.OnMatchFinished?.Invoke(MatchResult.Draw);

                StopGame();
            }
        }

        #endregion

        public void Dispose()
        {
            OnMoveWasMade -= UserMoveWasMade; 

            _checkController.OnCheckmate -= HandleCheckmate;
            _checkController.OnStalemate -= HandleStalemate;
            _checkController.OnCheck -= HandleCheck;
            _wsService.Router.GameEventsRouter.OnMoveMade -= EnemyMoveWasMade;
            _wsService.Router.GameEventsRouter.OnDragUpdate -= HandleDragUpdate;
            _wsService.Router.GameEventsRouter.OnDragEnd -= HandleDragEnd;
            _wsService.Router.GameEventsRouter.OnGameEnded -= HandleEndGamePacket;
            _wsService.Router.GameEventsRouter.OnDrawResponse -= HandleDrawResponse;
            _wsService.Router.GameEventsRouter.OnDrawRequest -= HandleDrawRequest;
            _matchEvents.OnResignFromUser -= HandleUserResignation;
            _matchEvents.OnUserRunAway -= HandleUserRunAway;
            _matchEvents.OnDrawAgreementResult -= HandleUserAgreementResult;
            _matchEvents.OnDrawResponsed -= HandleDraw;

            //CloseCurrentRoom(); // потом в более подобающее место засунем

            StopGame();
        }
    }
}