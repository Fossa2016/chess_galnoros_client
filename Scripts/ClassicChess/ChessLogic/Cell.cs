namespace ClassicChess.ChessLogic
{
    using Chess;

    /// <summary>
    /// Логическая клетка доски. Знает свою позицию и фигуру (если есть).
    /// </summary>
    public class Cell
    {
        public BoardPosition Position { get; }

        /// <summary>Фигура на клетке. null = пусто.</summary>
        public ChessPiece Piece { get; private set; }

        /// <summary>Ссылка на визуальный 3D-компонент клетки</summary>
        public Cell3D View 
        { 
            get 
            {
                return _view;
            }
            set 
            {
                _view = value;
                _view.Cell = this;
            }
        }

        public bool IsEmpty => Piece == null;
        public bool IsOccupied => Piece != null;

        public bool IsWhiteSquare => (Position.x + Position.y) % 2 == 0;

        private Cell3D _view;

        public Cell(BoardPosition position)
        {
            Position = position;
            Piece = null;
        }

        /// <summary>Поставить фигуру на клетку (двусторонняя связь)</summary>
        public void SetPiece(ChessPiece piece)
        {
            Piece = piece;
        }

        /// <summary>Убрать фигуру с клетки</summary>
        public ChessPiece RemovePiece()
        {
            var piece = Piece;
            if (piece != null)
            {
                piece.CurrentCell = null;
            }
            Piece = null;
            return piece;
        }

        public override string ToString()
        {
            string content = IsEmpty ? "пусто" : Piece.ToString();
            return $"[{Position}] {content}";
        }
    }
}