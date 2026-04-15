namespace ClassicChess.ChessLogic
{
    using Core.InputSystem;
    using Core;
    using System.Collections.Generic;
    using static EventBus;

    public class PawnPiece : ChessPiece
    {
        public bool JustMovedDouble { get; set; }
        public bool NeedsPromotion { get; private set; }

        private int Forward => IsWhite ? 1 : -1;
        private int StartRow => IsWhite ? 1 : 6;
        private int PromotionRow => IsWhite ? 7 : 0;
        private int EnPassantRow => IsWhite ? 4 : 3;

        public PawnPiece(PieceType type, PieceColor color, InputManager inputManager,
                         Figure3D figure, Cell cell, BoardState boardState, ChessArbitrator arbitrator, CleanupController cleanupController, EventBus.InputEvents inputEvents)
            : base(type, color, inputManager, figure, cell, boardState, arbitrator, cleanupController, inputEvents)
        {
        }

        public override ValidMoves ProcessValidMoves()
        {
            var moves = new ValidMoves();

            if (CurrentCell == null) return moves;

            int x = Position.x;
            int y = Position.y;

            // ═══ ХОДЫ ВПЕРЁД ═══

            Cell oneForward = boardState.GetCell(x, y + Forward);
            if (oneForward != null && oneForward.IsEmpty)
            {
                moves.MoveCells.Add(oneForward);

                // Двойной ход с начальной позиции
                if (!HasMoved && y == StartRow)
                {
                    Cell twoForward = boardState.GetCell(x, y + Forward * 2);
                    if (twoForward != null && twoForward.IsEmpty)
                    {
                        moves.MoveCells.Add(twoForward);
                    }
                }
            }

            // ═══ АТАКИ ПО ДИАГОНАЛИ ═══

            TryAddDiagonalAttack(moves, x - 1, y + Forward);
            TryAddDiagonalAttack(moves, x + 1, y + Forward);

            // ═══ ВЗЯТИЕ НА ПРОХОДЕ ═══

            if (y == EnPassantRow)
            {
                //TryAddEnPassant(moves, x - 1, y);
                //TryAddEnPassant(moves, x + 1, y);
            }

            return moves;
        }

        private void TryAddDiagonalAttack(ValidMoves moves, int targetX, int targetY)
        {
            Cell diagonal = boardState.GetCell(targetX, targetY);
            if (diagonal == null) return;

            if (diagonal.IsOccupied && diagonal.Piece.Color != Color)
            {
                moves.AttackCells.Add(diagonal);
            }
        }

        private void TryAddEnPassant(ValidMoves moves, int adjacentX, int currentY)
        {
            Cell adjacentCell = boardState.GetCell(adjacentX, currentY);
            if (adjacentCell == null) return;
            if (adjacentCell.IsEmpty) return;
            if (adjacentCell.Piece.Color == Color) return;
            if (adjacentCell.Piece.Type != PieceType.Pawn) return;

            if (adjacentCell.Piece is PawnPiece enemyPawn && enemyPawn.JustMovedDouble)
            {
                Cell enPassantTarget = boardState.GetCell(adjacentX, currentY + Forward);
                if (enPassantTarget != null && enPassantTarget.IsEmpty)
                {
                    // En passant — клетка пустая, но это атака
                    moves.AttackCells.Add(enPassantTarget);
                }
            }
        }

        // ═══ ПЕРЕОПРЕДЕЛЕНИЯ ДЛЯ СПЕЦИАЛЬНЫХ МЕХАНИК ═══

        protected override void ExecuteMove(Cell targetCell)
        {
            int fromY = Position.y;

            base.ExecuteMove(targetCell);

            // Запомнить двойной ход
            int distance = System.Math.Abs(targetCell.Position.y - fromY);
            JustMovedDouble = (distance == 2);

            // Превращение
            //if (targetCell.Position.y == PromotionRow)
            //{
            //    NeedsPromotion = true;
            //    HandlePromotion();
            //}

            if (targetCell.Position.y == PromotionRow)
            {
                NeedsPromotion = true;
            }
        }

        protected override void ExecuteAttack(Cell targetCell)
        {
            // En passant: целевая клетка пуста, враг на соседней
            //if (targetCell.IsEmpty)
            //{
            //    // Вражеская пешка стоит на том же x, но на нашем y
            //    Cell enemyPawnCell = boardState.GetCell(targetCell.Position.x, Position.y);

            //    if (enemyPawnCell != null && enemyPawnCell.IsOccupied)
            //    {
            //        enemyPawnCell.Piece.OnFigureWasTaken?.Invoke();
            //    }

            //    // НЕ вызываем base — на целевой клетке никого нет
            //    return;
            //}

            // Обычная атака
            base.ExecuteAttack(targetCell);
        }

        public override List<Cell> GetAttackedCells()
        {
            var result = new List<Cell>();
            int x = Position.x;
            int y = Position.y;

            // Пешка ВСЕГДА атакует диагонали, даже если пусто
            Cell left = boardState.GetCell(x - 1, y + Forward);
            Cell right = boardState.GetCell(x + 1, y + Forward);

            if (left != null) result.Add(left);
            if (right != null) result.Add(right);

            return result;
        }

        private void HandlePromotion()
        {
            boardState.OnPawnShouldBeTransformed?.Invoke(this);
            // Ничего больше — ход ещё не завершён
        }
    }
}