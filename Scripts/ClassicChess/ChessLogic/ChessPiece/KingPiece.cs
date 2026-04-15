namespace ClassicChess.ChessLogic
{
    using Core;
    using Core.InputSystem;
    using System.Collections.Generic;

    public class KingPiece : ChessPiece
    {
        private static readonly (int dx, int dy)[] _offsets =
        {
            (1,0),(-1,0),(0,1),(0,-1),
            (1,1),(1,-1),(-1,1),(-1,-1)
        };

        public KingPiece(PieceType type, PieceColor color, InputManager inputManager,
            Figure3D figure, Cell cell, BoardState boardState, ChessArbitrator arbitrator, CleanupController cleanupController, EventBus.InputEvents inputEvents)
            : base(type, color, inputManager, figure, cell, boardState, arbitrator, cleanupController, inputEvents)
        {
        }

        public override ValidMoves ProcessValidMoves()
        {
            ValidMoves moves = new ValidMoves();

            if (CurrentCell == null)
                return moves;

            int x = Position.x;
            int y = Position.y;

            HashSet<Cell> enemyAttackMap = BuildEnemyAttackMap();

            // обычные ходы
            foreach (var (dx, dy) in _offsets)
            {
                Cell cell = boardState.GetCell(x + dx, y + dy);
                if (cell == null) continue;

                if (enemyAttackMap.Contains(cell))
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

            TryAddCastling(moves, enemyAttackMap);

            return moves;
        }

        private HashSet<Cell> BuildEnemyAttackMap()
        {
            HashSet<Cell> map = new HashSet<Cell>();

            var enemyColor = IsWhite ? PieceColor.Black : PieceColor.White;
            List<ChessPiece> enemyPieces = boardState.GetPieces(enemyColor);

            foreach (var enemy in enemyPieces)
            {
                if (!enemy.IsOnBoard) continue;

                // Пропускаем вражеского короля — иначе рекурсия
                if (enemy.Type == PieceType.King)
                {
                    // Для короля добавляем просто 8 клеток вокруг него
                    AddKingRawAttacks(map, enemy);
                    continue;
                }

                ValidMoves enemyMoves = enemy.ProcessValidMoves();

                foreach (var c in enemy.GetAttackedCells())
                    map.Add(c);
            }

            return map;
        }

        private void AddKingRawAttacks(HashSet<Cell> map, ChessPiece enemyKing)
        {
            int x = enemyKing.Position.x;
            int y = enemyKing.Position.y;

            foreach (var (dx, dy) in _offsets)
            {
                Cell cell = boardState.GetCell(x + dx, y + dy);
                if (cell != null)
                    map.Add(cell);
            }
        }

        private void TryAddCastling(ValidMoves moves, HashSet<Cell> enemyAttackMap)
        {
            if (HasMoved)
                return;

            int y = Position.y;

            // короткая рокировка
            TryAddCastleSide(moves, enemyAttackMap, 1, 7, 5, 6, y);

            // длинная рокировка
            TryAddCastleSide(moves, enemyAttackMap, -1, 0, 3, 2, y);
        }

        private void TryAddCastleSide(
            ValidMoves moves,
            HashSet<Cell> enemyAttackMap,
            int dir,
            int rookX,
            int checkX1,
            int checkX2,
            int y)
        {
            Cell rookCell = boardState.GetCell(rookX, y);
            if (rookCell == null || rookCell.IsEmpty)
                return;

            if (rookCell.Piece.Type != PieceType.Rook)
                return;

            if (rookCell.Piece.HasMoved)
                return;

            int startX = Position.x;

            for (int x = startX + dir; x != rookX; x += dir)
            {
                Cell between = boardState.GetCell(x, y);
                if (!between.IsEmpty)
                    return;
            }

            Cell kingStart = boardState.GetCell(startX, y);
            Cell kingPass = boardState.GetCell(checkX1, y);
            Cell kingEnd = boardState.GetCell(checkX2, y);

            if (enemyAttackMap.Contains(kingStart)) return;
            if (enemyAttackMap.Contains(kingPass)) return;
            if (enemyAttackMap.Contains(kingEnd)) return;

            moves.MoveCells.Add(kingEnd);
        }

        protected override void ExecuteMove(Cell targetCell)
        {
            int dx = targetCell.Position.x - Position.x;

            if (System.Math.Abs(dx) == 2)
            {
                HandleCastling(targetCell);
            }

            base.ExecuteMove(targetCell);
        }

        private void HandleCastling(Cell targetCell)
        {
            int y = Position.y;

            if (targetCell.Position.x > Position.x)
            {
                // короткая рокировка
                Cell rookFrom = boardState.GetCell(7, y);
                Cell rookTo = boardState.GetCell(5, y);

                MoveRook(rookFrom, rookTo);
            }
            else
            {
                // длинная рокировка
                Cell rookFrom = boardState.GetCell(0, y);
                Cell rookTo = boardState.GetCell(3, y);

                MoveRook(rookFrom, rookTo);
            }
        }

        private void MoveRook(Cell from, Cell to)
        {
            if (from == null || from.IsEmpty)
                return;

            ChessPiece rook = from.RemovePiece();
            to.SetPiece(rook);
            rook.CurrentCell = to;
            rook.HasMoved = true;

            rook.View.transform.position = new UnityEngine.Vector3(
                to.View.transform.position.x,
                rook.View.transform.position.y,
                to.View.transform.position.z);
        }
    }
}