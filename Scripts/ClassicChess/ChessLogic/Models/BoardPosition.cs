namespace ClassicChess.ChessLogic
{
    /// <summary>
    /// Координаты клетки на доске. Неизменяемая структура.
    /// x = колонка (0-7, a-h), y = ряд (0-7, 1-8)
    /// </summary>
    [System.Serializable]
    public struct BoardPosition : System.IEquatable<BoardPosition>
    {
        public int x; // колонка: 0=a, 7=h
        public int y; // ряд:     0=1, 7=8

        public BoardPosition(int x, int y)
        {
            this.x = x;
            this.y = y;
        }

        /// <summary>Позиция внутри доски 8×8?</summary>
        public bool IsValid => x >= 0 && x < 8 && y >= 0 && y < 8;

        /// <summary>Шахматная нотация: "e4", "a1" и т.д.</summary>
        public string ToChessNotation()
        {
            char file = (char)('a' + x);
            int rank = y + 1;
            return $"{file}{rank}";
        }

        /// <summary>Парсинг из нотации: "e4" → BoardPosition(4, 3)</summary>
        public static BoardPosition FromNotation(string notation)
        {
            int file = notation[0] - 'a';
            int rank = notation[1] - '1';
            return new BoardPosition(file, rank);
        }

        // ═══ Для использования как ключ в Dictionary ═══

        public bool Equals(BoardPosition other) => x == other.x && y == other.y;
        public override bool Equals(object obj) => obj is BoardPosition other && Equals(other);
        public override int GetHashCode() => x * 8 + y;
        public override string ToString() => ToChessNotation();

        public static bool operator ==(BoardPosition a, BoardPosition b) => a.Equals(b);
        public static bool operator !=(BoardPosition a, BoardPosition b) => !a.Equals(b);

        // ═══ Удобные смещения для генерации ходов ═══

        public BoardPosition Offset(int dx, int dy) => new BoardPosition(x + dx, y + dy);
    }
}