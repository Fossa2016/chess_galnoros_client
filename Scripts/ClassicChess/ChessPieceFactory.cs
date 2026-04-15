namespace ClassicChess
{

    using ClassicChess.ChessLogic;
    using Core.InputSystem;
    using Zenject;

    public class ChessPieceFactory : PlaceholderFactory<PieceType, PieceColor, InputManager, Figure3D, Cell, BoardState, ChessPiece>
    {
    }
}