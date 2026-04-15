namespace ClassicChess.ChessLogic
{
    using Core;
    using Core.InputSystem;

    public class RookPiece : ChessPiece
    {
        public RookPiece(PieceType type, PieceColor color, InputManager inputManager,
                         Figure3D figure, Cell cell, BoardState boardState, ChessArbitrator arbitrator, CleanupController cleanupController, EventBus.InputEvents inputEvents)
            : base(type, color, inputManager, figure, cell, boardState, arbitrator, cleanupController, inputEvents)
        {
        }

        public override ValidMoves ProcessValidMoves()
        {
            var moves = new ValidMoves();

            if (CurrentCell == null) return moves;

            // Четыре прямых направления
            ScanDirection(moves, 1, 0);   // вправо
            ScanDirection(moves, -1, 0);  // влево
            ScanDirection(moves, 0, 1);   // вверх
            ScanDirection(moves, 0, -1);  // вниз

            return moves;
        }
    }
}