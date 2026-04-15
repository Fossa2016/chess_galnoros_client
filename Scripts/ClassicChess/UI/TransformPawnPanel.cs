namespace ClassicChess.UI
{
    using ClassicChess.ChessLogic;
    using Core;
    using Core.InputSystem;
    using System.Threading.Tasks;
    using UnityEngine;
    using Zenject;

    public class TransformPawnPanel : MonoBehaviour
    {
        [Inject] private ChessArbitrator _arbitrator;
        [Inject] private PawnPiece _pawn;
        [Inject] private InputManager _inputManager;

        public class Factory : PlaceholderFactory<PawnPiece, TransformPawnPanel>
        {
        }

        public void TransformPawnIntoPawn()
        {
            _pawn.boardState.PromotePawn(_pawn, PieceType.Pawn);
            _arbitrator.LastPromotion = PieceType.Pawn;
            ChoosingTransformationWasFinished();
        }
        public void TransformPawnIntoKnight()
        {
            _pawn.boardState.PromotePawn(_pawn, PieceType.Knight);
            _arbitrator.LastPromotion = PieceType.Knight;
            ChoosingTransformationWasFinished();
        }
        public void TransformPawnIntoBishop()
        {
            _pawn.boardState.PromotePawn(_pawn, PieceType.Bishop);
            _arbitrator.LastPromotion = PieceType.Bishop;
            ChoosingTransformationWasFinished();
        }
        public void TransformPawnIntoRook()
        {
            _pawn.boardState.PromotePawn(_pawn, PieceType.Rook);
            _arbitrator.LastPromotion = PieceType.Rook;
            ChoosingTransformationWasFinished();
        }
        public void TransformPawnIntoQueen()
        {
            _pawn.boardState.PromotePawn(_pawn, PieceType.Queen);
            _arbitrator.LastPromotion = PieceType.Queen;
            ChoosingTransformationWasFinished();
        }

        public void ChoosingTransformationWasFinished()
        {
            _arbitrator.PromotionFinished();

            Destroy(gameObject);
        }

        private void OnDestroy()
        {
            _inputManager.SetIgnoreClickableStuff(false);
        }
    }
}