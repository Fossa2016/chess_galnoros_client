namespace Network.Models
{
    using ClassicChess.ChessLogic;

    public enum GameEvent
    {
        GameStarted,
        MoveMade,
        GameEnded,
        DragUpdate,
        DragEnd,
        DrawRequest,
        DrawResponse,
    }
    public enum GameEndReason
    {
        Checkmate,
        Stalemate,
        Resignation,
        RuningAway,
        Disconnect,
    }

    public class GameEventPacket : BasePacket
    {
        public string RoomId { get; set; }
        public GameEvent Event { get; set; }
    }

    public class GameStartedPacket : GameEventPacket
    {
        public string WhiteUserId { get; set; }
        public string WhiteUserName { get; set; }
        public string BlackUserId { get; set; }
        public string BlackUserName { get; set; }
    }

    public class MovePacket : GameEventPacket
    {
        public string From { get; set; }
        public string To { get; set; }
        public PieceType? Promotion { get; set; }
    }

    public class MoveResultPacket : GameEventPacket
    {
        public bool Success { get; set; }
        public string From { get; set; }
        public string To { get; set; }
        public PieceType? Promotion { get; set; }
        public string Message { get; set; }
        public PieceColor NextTurn { get; set; }
    }

    public class GameEndedPacket : GameEventPacket
    {
        public GameEndReason Reason { get; set; }
        public PieceColor? Winner { get; set; }  // null при ничьей
    }

    public class DragUpdatePacket : GameEventPacket
    {
        public string PiecePosition { get; set; }  // клетка откуда взяли фигуру, "e2"
        public float X { get; set; }
        public float Z { get; set; }
    }

    public class DragEndPacket : GameEventPacket
    {
        public string PiecePosition { get; set; }
    }

    public class SuggestDrawRequest : GameEventPacket
    {
    }

    public class SuggestDrawResponse : GameEventPacket
    {
        public bool IsAgree { get; set; }
    }
}