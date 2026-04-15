namespace ClassicChess.Fsm
{
    using UnityEngine;
    using FsmSystem;
    using System.Collections.Generic;
    using ClassicChess.ChessLogic;
    using Core.InputSystem;
    using Core;
    using Chess; 

    public class FsmFigurePickedUp : FsmFigureState
    {
        private Vector3 _topBoardPosition;
        private Vector3 _initialPosition;
        private ValidMoves _currentValidMoves;
        private float _lastDragSendTime;
        private const float DragSendInterval = 0.07f; // ~14 раз в секунду
        private string _dragFromNotation;

        public FsmFigurePickedUp(Fsm fsm, ChessPiece piece, InputManager inputManager, ChessArbitrator arbitrator, EventBus.InputEvents inputEvents) : base(fsm, piece, inputManager, arbitrator, inputEvents)
        {
            _topBoardPosition = piece.CurrentCell.View.transform.position;
        }

        public override void Enter(Dictionary<string, object> initialConditionsEntering) 
        {
            Logg.Log("Вошли в FsmFigurePickedUp");

            inputManager.OnMouseLeftClick += FigureWasReleased;
            inputManager.OnMouseRightClick += FigureWasReleased;
            inputManager.OnCellClick += MoveToCell;
            inputManager.OnFigureClick += MoveToFigure;

            SetUnclickable(true);

            //_currentValidMoves = piece.ProcessValidMoves();

            ValidMoves rawMoves = piece.ProcessValidMoves();
            _currentValidMoves = piece.boardState.CheckController.FilterLegalMoves(piece, rawMoves);

            _currentValidMoves.VisualizeMoves();

            _initialPosition = piece.View.transform.position;

            inputManager.SetIgnoringListeningSpecifiedInput(true); // сделано для того, чтобы в одном и том же  кадре, если мы захотим отпустить фигуру и кликнем на свою же, мы просто
            // отпустили фигуру и не брали другую в том же кадре. После того, как фигура отпущена и мы перейдём в состояние Idle, мы сменим значение на прослушку ввода всего снова.

            _dragFromNotation = piece.Position.ToChessNotation();

            inputEvents.OnPiecePickedUp?.Invoke();

        }
        public override void Exit()
        {
            inputManager.OnMouseLeftClick -= FigureWasReleased;
            inputManager.OnMouseRightClick -= FigureWasReleased;
            inputManager.OnCellClick -= MoveToCell;
            inputManager.OnFigureClick -= MoveToFigure;

            SetUnclickable(false);

            _currentValidMoves.SetDefaultVisualization();
        }

        public override void Update()
        {
            Ray ray = inputManager.Camera.ScreenPointToRay(Input.mousePosition);

            // Плоскость доски (горизонтальная, на уровне y доски)
            Plane boardPlane = new Plane(Vector3.up, _topBoardPosition);

            if (boardPlane.Raycast(ray, out float distance))
            {
                Vector3 worldPoint = ray.GetPoint(distance);

                piece.View.transform.position = new Vector3(
                    worldPoint.x,
                    _initialPosition.y + C.NumValues.PickedUpPieceYOffset,
                    worldPoint.z
                );

                // Отправка drag
                if (Time.time - _lastDragSendTime > DragSendInterval)
                {
                    _lastDragSendTime = Time.time;
                    inputEvents.OnDrag?.Invoke(_dragFromNotation, worldPoint.x, worldPoint.z);
                }
            }
        }

        private void MoveToCell(Cell3D cell3D)
        {
            if (piece.Color != arbitrator.UserColour) return; // по идее блокировку выбора вражеских фигур надо ставить в idle, но пока тут убирать не буду.

            if (!arbitrator.UserTurn)
            {
                FigureWasReleased();
                return;
            }

            string from = piece.Position.ToChessNotation();

            if (piece.TryToMove(_currentValidMoves, cell3D.Cell))
            {
                if (piece is PawnPiece pawn && pawn.NeedsPromotion)
                {
                    arbitrator.LastMoveFrom = from;
                    arbitrator.LastMoveTo = piece.Position.ToChessNotation();
                    WaitPromotionThenFinish();
                }
                else
                {
                    arbitrator.LastMoveFrom = from;
                    arbitrator.LastMoveTo = piece.Position.ToChessNotation();
                    arbitrator.LastPromotion = null;
                    arbitrator.OnMoveWasMade?.Invoke();
                    inputEvents.OnMoveWasMade?.Invoke(); // в случае рефакторинга вышестоящий сигнал нужно перенести сюда. Ну или того, кто будет отвечать за связь с арбитратором
                }

                fsm.SetState<FsmFigurIdle>();
            }
            else
            {
                FigureWasReleased();
            }
        }

        private void MoveToFigure(Figure3D figure3D)
        {
            if (piece.Color != arbitrator.UserColour) return; // по идее блокировку выбора вражеских фигур надо ставить в idle, но пока тут убирать не буду.

            if (!arbitrator.UserTurn)
            {
                FigureWasReleased();
                return;
            }

            string from = piece.Position.ToChessNotation();

            if (piece.TryToMove(_currentValidMoves, figure3D.Piece.CurrentCell))  // ← изменено
            {
                if (piece is PawnPiece pawn && pawn.NeedsPromotion)
                {
                    arbitrator.LastMoveFrom = from;
                    arbitrator.LastMoveTo = piece.Position.ToChessNotation();
                    WaitPromotionThenFinish();
                }
                else
                {
                    arbitrator.LastMoveFrom = from;
                    arbitrator.LastMoveTo = piece.Position.ToChessNotation();
                    arbitrator.LastPromotion = null;
                    arbitrator.OnMoveWasMade?.Invoke();
                    inputEvents.OnMoveWasMade?.Invoke(); // в случае рефакторинга вышестоящий сигнал нужно перенести сюдаю. Ну или того, кто будет отвечать за связь с арбитратором
                }

                fsm.SetState<FsmFigurIdle>();
            }
            else
            {
                FigureWasReleased();
            }
        }

        private void FigureWasReleased()
        {
            ReturnFigureToStartPos();
            inputEvents.OnEndDrag?.Invoke(_dragFromNotation);

            fsm.SetState<FsmFigurIdle>();
        }

        private void ReturnFigureToStartPos()
        {
            piece.View.transform.position = _initialPosition;
        }

        private void SetUnclickable(bool value)
        {
            piece.View.SetUnclickable(value);
        }

        private async void WaitPromotionThenFinish()
        {
            piece.boardState.OnPawnShouldBeTransformed?.Invoke((PawnPiece)piece);
            await arbitrator.WaitForPromotion();
            arbitrator.OnMoveWasMade?.Invoke();
            inputEvents.OnMoveWasMade?.Invoke(); // в случае рефакторинга вышестоящий сигнал нужно перенести сюда. Ну или того, кто будет отвечать за связь с арбитратором
        }

        public override void Dispose()
        {
            inputManager.OnMouseLeftClick -= FigureWasReleased;
            inputManager.OnMouseRightClick -= FigureWasReleased;
            inputManager.OnCellClick -= MoveToCell;
            inputManager.OnFigureClick -= MoveToFigure;
        }

    }
}