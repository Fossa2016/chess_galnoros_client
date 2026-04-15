namespace ClassicChess.ChessLogic
{
    using Core;
    using Core.InputSystem;

    public class QueenPiece : ChessPiece
    {
        public QueenPiece(PieceType type, PieceColor color, InputManager inputManager,
                          Figure3D figure, Cell cell, BoardState boardState, ChessArbitrator arbitrator, CleanupController cleanupController, EventBus.InputEvents inputEvents)
            : base(type, color, inputManager, figure, cell, boardState, arbitrator, cleanupController, inputEvents)
        {
        }

        public override ValidMoves ProcessValidMoves()
        {
            var moves = new ValidMoves();

            if (CurrentCell == null) return moves;

            // Диагонали (слон)
            ScanDirection(moves, 1, 1);
            ScanDirection(moves, 1, -1);
            ScanDirection(moves, -1, 1);
            ScanDirection(moves, -1, -1);

            // Прямые (ладья)
            ScanDirection(moves, 1, 0);
            ScanDirection(moves, -1, 0);
            ScanDirection(moves, 0, 1);
            ScanDirection(moves, 0, -1);

            return moves;
        }
    }
}