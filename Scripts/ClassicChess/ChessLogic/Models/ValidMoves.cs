namespace ClassicChess.ChessLogic
{
    using System.Collections.Generic;

    public class ValidMoves
    {
        public List<Cell> MoveCells = new();
        public List<Cell> AttackCells = new();

        public bool Contains(Cell cell) => MoveCells.Contains(cell) || AttackCells.Contains(cell);
        public bool IsMove(Cell cell) => MoveCells.Contains(cell);
        public bool IsAttack(Cell cell) => AttackCells.Contains(cell);
        public bool IsEmpty => MoveCells.Count == 0 && AttackCells.Count == 0;

        public void VisualizeMoves()
        {
            foreach (Cell move in MoveCells)
            {
                //move.View.SetValidMoveVisualization();
                move.View.ApplyVisualization(Chess.Cell3D.CellVisualization.ValidMove);
            }
            foreach (Cell attack in AttackCells)
            {
                //attack.View.SetValidAttackVisualization();
                attack.View.ApplyVisualization(Chess.Cell3D.CellVisualization.ValidAttack);
            }
        }
        public void SetDefaultVisualization()
        {
            foreach (Cell move in MoveCells)
            {
                //move.View.SetDefaultVisualization();
                move.View.ApplyVisualization(Chess.Cell3D.CellVisualization.Default);
            }
            foreach (Cell attack in AttackCells)
            {
                //attack.View.SetDefaultVisualization();
                attack.View.ApplyVisualization(Chess.Cell3D.CellVisualization.Default);
            }
        }
    }
}