namespace ClassicChess.ChessLogic
{
    using Core.InputSystem;
    using UnityEngine;
    using FsmSystem;
    using ClassicChess.Fsm;
    using System;
    using System.Collections.Generic;
    using Core;

    public enum PieceColor
    {
        White,
        Black
    }

    public enum PieceType
    {
        Pawn,
        Rook,
        Knight,
        Bishop,
        Queen,
        King
    }

    /// <summary>
    /// Логическая шахматная фигура. Знает свой тип, цвет и клетку.
    /// </summary>
    public class ChessPiece : ICleanUp
    {
        public Action OnClick;

        protected internal BoardState boardState;

        private Fsm _fsm;
        private InputManager _inputManager;
        private CleanupController _cleanupController;
        private float _initialPosY;

        public PieceType Type { get; }
        public PieceColor Color { get; }

        /// <summary>Клетка, на которой стоит фигура. null = снята с доски.</summary>
        public Cell CurrentCell { get; set; }

        /// <summary>Двигалась ли фигура (для рокировки, первого хода пешки)</summary>
        public bool HasMoved { get; set; }
        public Action OnFigureWasTaken { get; set; }

        /// <summary>Текущая позиция (удобный доступ)</summary>
        public BoardPosition Position => CurrentCell?.Position ?? new BoardPosition(-1, -1);

        public bool IsWhite => Color == PieceColor.White;
        public bool IsBlack => Color == PieceColor.Black;
        public bool IsOnBoard => CurrentCell != null;

        /// <summary>Ссылка на визуальный объект (Figure3D)</summary>
        public Figure3D View { get; set; }

        public ChessPiece(PieceType type, PieceColor color, InputManager inputManager, Figure3D figure, Cell cell, BoardState boardState, ChessArbitrator arbitrator, CleanupController cleanupController, EventBus.InputEvents inputEvents)
        {
            Type = type;
            Color = color;
            View = figure;
            _inputManager = inputManager;
            _cleanupController = cleanupController;
            CurrentCell = cell;
            this.boardState = boardState;

            CurrentCell.SetPiece(this);
            View.SetPiece(this);

            HasMoved = false;
            _initialPosY = View.transform.position.y;

            _cleanupController.RegisterDisposeSceneChanged(this);

            _fsm = new Fsm();

            _fsm.AddState(new FsmFigurIdle(_fsm, this, _inputManager, arbitrator, inputEvents));
            _fsm.AddState(new FsmFigurePickedUp(_fsm, this, _inputManager, arbitrator, inputEvents));
            _fsm.AddState(new FsmFigureTaken(_fsm, this, _inputManager, arbitrator, inputEvents));

            _fsm.SetState<FsmFigurIdle>();
        }

        public override string ToString()
        {
            return $"{Color} {Type}";
        }

        #region Unity live functions

        public void Update()
        {
            _fsm.StateCurrent.Update();
        }

        #endregion

        public void FigureWasClicked()
        {
            OnClick?.Invoke();
        }

        public virtual List<Cell> GetAttackedCells()
        {
            var moves = ProcessValidMoves();
            var result = new List<Cell>();
            result.AddRange(moves.MoveCells);
            result.AddRange(moves.AttackCells);
            return result;
        }


        public virtual ValidMoves ProcessValidMoves()
        {
            return new ValidMoves();
        }

        public virtual bool TryToMove(ValidMoves validMoves, Cell targetCell)
        {
            if (!validMoves.Contains(targetCell))

            {
                return false;
            }

            if (validMoves.IsAttack(targetCell))
            {
                ExecuteAttack(targetCell);
                ExecuteMove(targetCell);
                return true;
            }

            if (validMoves.IsMove(targetCell))
            {
                ExecuteMove(targetCell);
                return true;
            }

            return false;
        }

        // по идее надо для того, чтобы при вражеских ходах безусловно двигать фигуры, минуя все проверки валидности.
        public void ForceMove(Cell targetCell)
        {
            if (targetCell.IsOccupied && targetCell.Piece.Color != Color)
                ExecuteAttack(targetCell);

            ExecuteMove(targetCell);
        }

        /// <summary>Переместить фигуру на клетку</summary>
        protected virtual void ExecuteMove(Cell targetCell)
        {
            Cell fromCell = CurrentCell;
            fromCell.RemovePiece();
            targetCell.SetPiece(this);
            CurrentCell = targetCell;
            View.transform.SetParent(CurrentCell.View.transform);
            HasMoved = true;

            // Переместить визуал
            View.transform.position = new Vector3 (targetCell.View.transform.position.x, _initialPosY, targetCell.View.transform.position.z);
        }

        /// <summary>Убрать вражескую фигуру с клетки</summary>
        protected virtual void ExecuteAttack(Cell targetCell)
        {
            if (targetCell.IsEmpty) return;

            targetCell.Piece.OnFigureWasTaken?.Invoke();
        }
        protected void ScanDirection(ValidMoves moves, int dx, int dy)
        {
            int x = Position.x + dx;
            int y = Position.y + dy;

            while (true)
            {
                Cell cell = boardState.GetCell(x, y);

                if (cell == null) break;

                if (cell.IsEmpty)
                {
                    moves.MoveCells.Add(cell);
                }
                else
                {
                    if (cell.Piece.Color != Color)
                    {
                        moves.AttackCells.Add(cell);
                    }

                    break;
                }

                x += dx;
                y += dy;
            }
        }


        public void Dispose()
        {
            _fsm.StateCurrent.Dispose();
        }
    }
}