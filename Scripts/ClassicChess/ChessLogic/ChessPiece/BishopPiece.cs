namespace ClassicChess.ChessLogic
{
    using Core;
    using Core.InputSystem;

    public class BishopPiece : ChessPiece
    {
        public BishopPiece(PieceType type, PieceColor color, InputManager inputManager,
                           Figure3D figure, Cell cell, BoardState boardState, ChessArbitrator arbitrator, CleanupController cleanupController, EventBus.InputEvents inputEvents)
            : base(type, color, inputManager, figure, cell, boardState, arbitrator, cleanupController, inputEvents)
        {
        }

        public override ValidMoves ProcessValidMoves()
        {
            var moves = new ValidMoves();

            if (CurrentCell == null) return moves;

            // Четыре диагональных направления
            ScanDirection(moves, 1, 1);   // вправо-вверх
            ScanDirection(moves, 1, -1);  // вправо-вниз
            ScanDirection(moves, -1, 1);  // влево-вверх
            ScanDirection(moves, -1, -1); // влево-вниз

            return moves;
        }

        /// <summary>
        /// Сканирует диагональ в заданном направлении.
        /// Идёт пока не упрётся в край доски или фигуру.
        /// </summary>
    }
}