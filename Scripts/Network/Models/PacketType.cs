namespace Network.Models
{
    public enum PacketType
    {
        Ping,
        Connect,
        ConnectResult,
        Disconnect,
        CreateRoom,
        JoinRoom,
        CloseRoom,
        RoomResult,
        RoomEvent,
        ClusterEvent,
        RoomListResponse,
        RoomListRequest,
        GameEvent,
    }
}