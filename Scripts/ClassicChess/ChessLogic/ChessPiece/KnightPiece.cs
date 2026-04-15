namespace ClassicChess.ChessLogic
{
    using Core;
    using Core.InputSystem;

    public class KnightPiece : ChessPiece
    {
        private static readonly (int dx, int dy)[] _offsets =
        {
            (1, 2), (2, 1),
            (2, -1), (1, -2),
            (-1, -2), (-2, -1),
            (-2, 1), (-1, 2)
        };

        public KnightPiece(PieceType type, PieceColor color, InputManager inputManager,
                           Figure3D figure, Cell cell, BoardState boardState, ChessArbitrator arbitrator, CleanupController cleanupController, EventBus.InputEvents inputEvents)
            : base(type, color, inputManager, figure, cell, boardState, arbitrator, cleanupController, inputEvents)
        {
        }

        public override ValidMoves ProcessValidMoves()
        {
            var moves = new ValidMoves();

            if (CurrentCell == null)
                return moves;

            int x = Position.x;
            int y = Position.y;

            foreach (var (dx, dy) in _offsets)
            {
                Cell cell = boardState.GetCell(x + dx, y + dy);
                if (cell == null)
                    continue;

                if (cell.IsEmpty)
                {
                    moves.MoveCells.Add(cell);
                }
                else if (cell.Piece.Color != Color)
                {
                    moves.AttackCells.Add(cell);
                }
            }

            return moves;
        }
    }
}