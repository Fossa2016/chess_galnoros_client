namespace ClassicChess.ChessLogic
{
    using Core;
    using System;
    using System.Collections.Generic;

    public class CheckController
    {
        private BoardState _boardState;

        /// <summary>Вызывается при шахе. Аргумент — цвет короля под шахом.</summary>
        public Action<PieceColor> OnCheck { get; set; }

        /// <summary>Вызывается при мате. Аргумент — цвет проигравшего.</summary>
        public Action<PieceColor> OnCheckmate { get; set; }

        /// <summary>Вызывается при пате (ничья).</summary>
        public Action OnStalemate { get; set; }

        public CheckController()
        {
            
        }

        public void SetBoardState(BoardState boardState)
        {
            _boardState = boardState;
        }
        // ═══ ВЫЗЫВАЕТСЯ АРБИТРАТОРОМ ПОСЛЕ КАЖДОГО ХОДА ═══

        /// <summary>
        /// Оценивает позицию после хода.
        /// Проверяет шах, мат, пат для указанного цвета (того, кто ходит следующим).
        /// </summary>
        public void EvaluatePosition(PieceColor colorToMove)
        {
            bool inCheck = IsKingInCheck(colorToMove);
            bool hasLegalMoves = HasAnyLegalMove(colorToMove);

            if (inCheck && !hasLegalMoves)
            {
                OnCheckmate?.Invoke(colorToMove);
            }
            else if (inCheck)
            {
                OnCheck?.Invoke(colorToMove);
            }
            else if (!hasLegalMoves)
            {
                OnStalemate?.Invoke();
            }
            else if (IsInsufficientMaterial())
            {
                OnStalemate?.Invoke();
            }
        }

        // ═══ ВЫЗЫВАЕТСЯ ФИГУРАМИ ПРИ ГЕНЕРАЦИИ ХОДОВ ═══

        /// <summary>
        /// Фильтрует ходы фигуры, убирая те, после которых свой король под шахом.
        /// </summary>
        public ValidMoves FilterLegalMoves(ChessPiece piece, ValidMoves rawMoves)
        {
            var filtered = new ValidMoves();

            foreach (var cell in rawMoves.MoveCells)
            {
                if (IsMoveSafe(piece, cell))
                    filtered.MoveCells.Add(cell);
            }

            foreach (var cell in rawMoves.AttackCells)
            {
                if (IsMoveSafe(piece, cell))
                    filtered.AttackCells.Add(cell);
            }

            return filtered;
        }

        // ═══ ПРОВЕРКИ ═══

        /// <summary>Король данного цвета под шахом?</summary>
        public bool IsKingInCheck(PieceColor color)
        {
            ChessPiece king = color == PieceColor.White
                ? _boardState.WhiteKing
                : _boardState.BlackKing;

            if (king == null || !king.IsOnBoard) return false;

            return IsCellUnderAttack(king.CurrentCell, color);
        }

        /// <summary>Клетка атакуется противником данного цвета?</summary>
        public bool IsCellUnderAttack(Cell cell, PieceColor defendingColor)
        {
            var attackerColor = defendingColor == PieceColor.White
                ? PieceColor.Black
                : PieceColor.White;

            List<ChessPiece> enemies = _boardState.GetPieces(attackerColor);

            foreach (var enemy in enemies)
            {
                if (!enemy.IsOnBoard) continue;

                List<Cell> attackedCells = enemy.GetAttackedCells();

                if (attackedCells.Contains(cell))
                {
                    return true;
                }
            }

            return false;
        }

        // ═══ ПРИВАТНЫЕ ═══

        /// <summary>
        /// Симулирует ход и проверяет, не окажется ли свой король под шахом.
        /// </summary>
        private bool IsMoveSafe(ChessPiece piece, Cell targetCell)
        {
            // Запоминаем состояние
            Cell originalCell = piece.CurrentCell;
            ChessPiece capturedPiece = targetCell.Piece;

            // Симулируем ход
            originalCell.RemovePiece();
            if (capturedPiece != null)
                targetCell.RemovePiece();
            targetCell.SetPiece(piece);
            piece.CurrentCell = targetCell;

            // Проверяем
            bool safe = !IsKingInCheck(piece.Color);

            // Откатываем
            targetCell.RemovePiece();
            piece.CurrentCell = originalCell;
            originalCell.SetPiece(piece);

            if (capturedPiece != null)
            {
                targetCell.SetPiece(capturedPiece);
                capturedPiece.CurrentCell = targetCell;
            }

            return safe;
        }

        /// <summary>Есть ли хоть один легальный ход у данного цвета?</summary>
        private bool HasAnyLegalMove(PieceColor color)
        {
            List<ChessPiece> pieces = _boardState.GetPieces(color);

            foreach (var piece in pieces)
            {
                if (!piece.IsOnBoard) continue;

                ValidMoves rawMoves = piece.ProcessValidMoves();
                ValidMoves legalMoves = FilterLegalMoves(piece, rawMoves);

                if (!legalMoves.IsEmpty)
                    return true;
            }

            return false;
        }
        private bool IsInsufficientMaterial()
        {
            List<ChessPiece> whites = _boardState.GetPieces(PieceColor.White);
            List<ChessPiece> blacks = _boardState.GetPieces(PieceColor.Black);

            List<ChessPiece> whitePieces = GetAliveNonKing(whites);
            List<ChessPiece> blackPieces = GetAliveNonKing(blacks);

            int whiteCount = whitePieces.Count;
            int blackCount = blackPieces.Count;

            // Король vs Король
            if (whiteCount == 0 && blackCount == 0)
                return true;

            // Король+Слон vs Король  или  Король+Конь vs Король
            if (whiteCount == 0 && blackCount == 1 && IsMinorPiece(blackPieces[0]))
                return true;

            if (blackCount == 0 && whiteCount == 1 && IsMinorPiece(whitePieces[0]))
                return true;

            // Король+Слон vs Король+Слон (одного цвета полей)
            if (whiteCount == 1 && blackCount == 1
                && whitePieces[0].Type == PieceType.Bishop
                && blackPieces[0].Type == PieceType.Bishop
                && whitePieces[0].CurrentCell.IsWhiteSquare == blackPieces[0].CurrentCell.IsWhiteSquare)
                return true;

            return false;
        }

        private List<ChessPiece> GetAliveNonKing(List<ChessPiece> pieces)
        {
            List<ChessPiece> result = new();
            foreach (var p in pieces)
            {
                if (p.IsOnBoard && p.Type != PieceType.King)
                    result.Add(p);
            }
            return result;
        }

        private bool IsMinorPiece(ChessPiece piece)
        {
            return piece.Type == PieceType.Bishop || piece.Type == PieceType.Knight;
        }
    }
}