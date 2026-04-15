using ClassicChess.ChessLogic;
using System;

public class EventBus
{
    public class MatchEvents
    {
        public Action<ChessArbitrator.MatchResult> OnMatchFinished { get; set; }
        public Action<PieceColor> OnTurnChanged { get; set; }
        public Action<PieceColor> OnCheck { get; set; }
        public Action<PieceColor> OnCheckmate { get; set; }
        public Action OnUserMoveWasMade { get; set; }
        public Action OnEnemyMoveWasMade { get; set; }
        public Action OnResignFromUser { get; set; }
        public Action OnUserRunAway { get; set; }
        public Action OnDrawRequested { get; set; }
        public Action<bool> OnDrawResponsed { get; set; }
        public Action OnMakeAskForDraw { get; set; }
        public Action<bool> OnDrawAgreementResult { get; set; }
    }

    public class InputEvents
    {
        public Action<string, float, float> OnDrag { get; set; }
        public Action<string> OnEndDrag { get; set; }
        public Action OnPiecePickedUp { get; set; }
        public Action OnMoveWasMade { get; set; } // по идее надо сюда будет перевести арбитратор в будущем, а не пользовать его локальное событие
    }
}
