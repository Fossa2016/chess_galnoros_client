namespace ClassicChess.Fsm
{
    using Core;
    using FsmSystem;
    using ClassicChess.ChessLogic;
    using System.Collections.Generic;
    using Core.InputSystem;
    using System.Collections;

    public class FsmFigurIdle : FsmFigureState
    {
        public FsmFigurIdle(Fsm fsm, ChessPiece piece, InputManager inputManager, ChessArbitrator arbitrator, EventBus.InputEvents inputEvents) : base(fsm, piece, inputManager, arbitrator, inputEvents)
        {

        }

        public override void Enter(Dictionary<string, object> initialConditionsEntering)
        {
            Logg.Log("Вошли в FsmFigurIdle");

            piece.OnFigureWasTaken += SetTakenState;

            piece.View.StartCoroutine(Delay());

            inputManager.SetIgnoringListeningSpecifiedInput(false);
        }
        public override void Exit()
        {
            Logg.Log("I'm " + piece.Color + " " + piece.Type);

            piece.OnClick -= FigureWasPickedUp;

            if (piece.CurrentCell?.View != null)
            {
                piece.CurrentCell.View.OnCellClick -= FigureWasPickedUp;
            }
            piece.OnFigureWasTaken -= SetTakenState;
        }

        private void FigureWasPickedUp()
        {
            if (piece.Color != arbitrator.UserColour) return;

            fsm.SetState<FsmFigurePickedUp>();
        }
        private void SetTakenState()
        {
            fsm.SetState<FsmFigureTaken>();
        }

        private IEnumerator Delay() // что-то связанное с тем, что после того, как мы вошли в idle после неудачного движения фигуры, она у нас выбиралась снова.
        {
            yield return null;
            piece.OnClick += FigureWasPickedUp;
            piece.CurrentCell.View.OnCellClick += FigureWasPickedUp;
        }
        public override void Dispose()
        {
            piece.OnClick -= FigureWasPickedUp;

            if (piece.CurrentCell?.View != null)
            {
                piece.CurrentCell.View.OnCellClick -= FigureWasPickedUp;
            }
            piece.OnFigureWasTaken -= SetTakenState;
        }
    }
}
