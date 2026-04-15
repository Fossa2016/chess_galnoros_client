namespace ClassicChess.ChessLogic
{
    using Core;
    using Core.InputSystem;
    using System;
    using System.Collections.Generic;
    using UnityEngine;
    using Zenject;
    using Chess;
    using static EventBus;

    /// <summary>
    /// Полное логическое состояние шахматной доски.
    /// Центральный объект — всё проходит через него.
    /// </summary>
    public class BoardState
    {
        [Inject] private ChessPieceSpawnerEqual _сhessPieceSpawnerEqual;
        [Inject] private ChessArbitrator _arbitrator;
        [Inject] private EventBus.InputEvents _inputEvents;

        private Cell[,] _cells = new Cell[8, 8];
        private List<ChessPiece> _whitePieces = new List<ChessPiece>();
        private List<ChessPiece> _blackPieces = new List<ChessPiece>();
        private InputManager _inputManager;
        private CleanupController _cleanupController;

        public PieceColor CurrentTurn { get; private set; } = PieceColor.White;
        public int MoveCount { get; private set; } = 0;

        // ═══ Быстрый доступ к королям (нужно для шаха) ═══
        public KingPiece WhiteKing { get; private set; }
        public KingPiece BlackKing { get; private set; }
        public CheckController CheckController { get; set; }
        public Action<PawnPiece> OnPawnShouldBeTransformed { get; set; }

        // ═══ ИНИЦИАЛИЗАЦИЯ ═══

        public BoardState(InputManager inputManager, CheckController checkController, CleanupController cleanupController)
        {
            _inputManager = inputManager;
            _cleanupController = cleanupController;
            CheckController = checkController;
            CheckController.SetBoardState(this);

            // Создаём 64 клетки
            for (int x = 0; x < 8; x++)
            {
                for (int y = 0; y < 8; y++)
                {
                    _cells[x, y] = new Cell(new BoardPosition(x, y));
                }
            }
        }

        // Сканирует boardRoot, читает Figure3D с клеток,
        // создаёт логические фигуры и связывает их.
        // Вызывать ПОСЛЕ спаунера.
        public void BuildFromScene(Transform tBoard)
        {
            Clear();

            if (tBoard == null)
            {
                Debug.LogError("BoardState: boardRoot не задан! Вызови SetBoardRoot()");
                return;
            }

            int expectedCells = 8 * 8;
            if (tBoard.childCount < expectedCells)
            {
                Debug.LogError($"BoardState: ожидалось {expectedCells} клеток, найдено {tBoard.childCount}");
                return;
            }

            for (int x = 0; x < 8; x++)
            {
                for (int y = 0; y < 8; y++)
                {
                    int index = y * 8 + x;
                    Transform cellTransform = tBoard.GetChild(index);

                    // Сохраняем ссылку на визуальную клетку
                    Cell cell = _cells[x, y];
                    cell.View = cellTransform.GetComponent<Cell3D>();

                    // Ищем Figure3D среди детей клетки
                    Figure3D figure = cellTransform.GetComponentInChildren<Figure3D>();
                    if (figure == null) continue;

                    // Создаём логическую фигуру из данных визуальной
                    //ChessPiece piece = new ChessPiece(figure.PieceType, figure.PieceColor);
                    //ChessPiece piece = _factory.Create(figure.PieceType, figure.PieceColor, _inputManager, figure, cell, this);

                    ChessPiece piece = CreatePiece(figure.PieceType, figure.PieceColor, _inputManager, figure, cell, _arbitrator, _cleanupController, _inputEvents);

                    // Регистрируем
                    if (piece.IsWhite)
                        _whitePieces.Add(piece);
                    else
                        _blackPieces.Add(piece);

                    if (piece.Type == PieceType.King)
                    {
                        if (piece.IsWhite) WhiteKing = (KingPiece)piece;
                        else BlackKing = (KingPiece)piece;
                    }
                }
            }

            CurrentTurn = PieceColor.White;
            MoveCount = 0;

            Debug.Log($"BoardState: считано {_whitePieces.Count} белых, {_blackPieces.Count} чёрных\n{ToDebugString()}");
        }

        // ═══ ДОСТУП К КЛЕТКАМ ═══

        public Cell GetCell(int x, int y)
        {
            if (x < 0 || x >= 8 || y < 0 || y >= 8) return null;
            return _cells[x, y];
        }

        public Cell GetCell(BoardPosition pos)
        {
            return GetCell(pos.x, pos.y);
        }

        /// <summary>Доступ по нотации: GetCell("e4")</summary>
        public Cell GetCell(string notation)
        {
            return GetCell(BoardPosition.FromNotation(notation));
        }

        public ChessPiece PromotePawn(PawnPiece pawn, PieceType newType)
        {
            pawn.Dispose();

            Cell cell = pawn.CurrentCell;
            PieceColor color = pawn.Color;
            Figure3D oldView = pawn.View;

            // Убираем пешку из логики
            cell.RemovePiece();

            if (color == PieceColor.White)
                _whitePieces.Remove(pawn);
            else
                _blackPieces.Remove(pawn);

            // *** КЛЮЧЕВОЕ ИЗМЕНЕНИЕ ***
            // Подменяем визуал: удаляем пешку, спавним новую фигуру
            Figure3D newView = _сhessPieceSpawnerEqual.Replace(oldView, newType, color);

            // Создаём новую логическую фигуру с НОВЫМ визуалом
            ChessPiece newPiece = CreatePiece(
                newType, color, _inputManager, newView, cell, _arbitrator, _cleanupController, _inputEvents
            );

            if (color == PieceColor.White)
                _whitePieces.Add(newPiece);
            else
                _blackPieces.Add(newPiece);

            return newPiece;
        }

        /// <summary>Переместить фигуру (без проверки правил!)</summary>
        public ChessPiece MovePiece(BoardPosition from, BoardPosition to)
        {
            Cell fromCell = GetCell(from);
            Cell toCell = GetCell(to);
            if (fromCell == null || toCell == null) return null;

            ChessPiece piece = fromCell.RemovePiece();

            if (piece == null) return null;

            // Взятие
            ChessPiece captured = toCell.RemovePiece();
            if (captured != null)
            {
                if (captured.Color == PieceColor.White)
                    _whitePieces.Remove(captured);
                else
                    _blackPieces.Remove(captured);
            }

            toCell.SetPiece(piece);
            piece.HasMoved = true;

            // Смена хода
            CurrentTurn = CurrentTurn == PieceColor.White
                ? PieceColor.Black
                : PieceColor.White;
            MoveCount++;

            return captured;
        }

        // ═══ ЗАПРОСЫ ═══

        public List<ChessPiece> GetPieces(PieceColor color)
        {
            return color == PieceColor.White
                ? new List<ChessPiece>(_whitePieces)
                : new List<ChessPiece>(_blackPieces);
        }

        public bool IsSquareEmpty(BoardPosition pos) => GetCell(pos)?.IsEmpty ?? true;

        public bool IsSquareOccupiedBy(BoardPosition pos, PieceColor color)
        {
            var cell = GetCell(pos);
            return cell?.Piece != null && cell.Piece.Color == color;
        }

        // ═══ ОЧИСТКА ═══

        public void Clear()
        {
            for (int x = 0; x < 8; x++)
                for (int y = 0; y < 8; y++)
                    _cells[x, y].RemovePiece();

            _whitePieces.Clear();
            _blackPieces.Clear();
            WhiteKing = null;
            BlackKing = null;
        }

        // ═══ ДЕБАГ ═══

        /// <summary>Текстовая доска для Debug.Log</summary>
        public string ToDebugString()
        {
            var sb = new System.Text.StringBuilder();
            sb.AppendLine("  a b c d e f g h");

            for (int y = 7; y >= 0; y--)
            {
                sb.Append($"{y + 1} ");
                for (int x = 0; x < 8; x++)
                {
                    var piece = _cells[x, y].Piece;
                    sb.Append(piece != null ? PieceToChar(piece) : '.');
                    sb.Append(' ');
                }
                sb.AppendLine($"{y + 1}");
            }

            sb.AppendLine("  a b c d e f g h");
            return sb.ToString();
        }

        public KingPiece GetKingByColour(PieceColor colour)
        {
            return colour == PieceColor.White ? WhiteKing : BlackKing;
        }

        private ChessPiece CreatePiece(PieceType type, PieceColor color,
                                InputManager inputManager, Figure3D figure, Cell cell, ChessArbitrator arbitrator, CleanupController cleanupController, EventBus.InputEvents inputEvents)
        {
            switch (type)
            {
                case PieceType.Pawn:
                    return new PawnPiece(type, color, inputManager, figure, cell, this, arbitrator, cleanupController, inputEvents);

                case PieceType.Bishop:
                    return new BishopPiece(type, color, inputManager, figure, cell, this, arbitrator, cleanupController, inputEvents);

                case PieceType.Rook:
                    return new RookPiece(type, color, inputManager, figure, cell, this, arbitrator, cleanupController, inputEvents);

                case PieceType.Queen:
                    return new QueenPiece(type, color, inputManager, figure, cell, this, arbitrator, cleanupController, inputEvents);

                case PieceType.Knight:
                    return new KnightPiece(type, color, inputManager, figure, cell, this, arbitrator, cleanupController, inputEvents);

                case PieceType.King:
                    return new KingPiece(type, color, inputManager, figure, cell, this, arbitrator, cleanupController, inputEvents);
                // TODO: остальные фигуры
                // case PieceType.Rook:
                //     return new RookPiece(...);

                default:
                    return new ChessPiece(type, color, inputManager, figure, cell, this, arbitrator, cleanupController, inputEvents);
            }
        }

        private char PieceToChar(ChessPiece p)
        {
            char c = p.Type switch
            {
                PieceType.Pawn => 'p',
                PieceType.Rook => 'r',
                PieceType.Knight => 'n',
                PieceType.Bishop => 'b',
                PieceType.Queen => 'q',
                PieceType.King => 'k',
                _ => '?'
            };
            return p.IsWhite ? char.ToUpper(c) : c;
        }
    }
}