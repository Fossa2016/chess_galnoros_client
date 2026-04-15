namespace Network.Routing
{
    using Newtonsoft.Json;
    using System;
    using Network.Models;
    using Core;

    public class ClientMessageRouter
    {
        public Action OnConnect { get; set; }
        public event Action<CreateRoomResponse> OnRoomCreate;
        public event Action<JoinRoomResponse> OnRoomJoin;
        public event Action<CloseRoomResponse> OnRoomClosed;
        public event Action<RoomListResponse> OnRoomList;
        public event Action<RoomEventPacket> OnRoomEvent;

        public event Action<CreateRoomEventInfo> OnClusterEventCreateRoom;
        public event Action<CloseRoomEventInfo> OnClusterEventCloseRoom;

        public event Action<JoinRoomEventInfo> OnRoomEventJoin;
        public event Action<LeaveRoomEventInfo> OnRoomEventLeft;
        public event Action<AllReadyEventInfo> OnAllReady;

        public GameEventsRouter GameEventsRouter { get; set; }

        public ClientMessageRouter()
        {
            GameEventsRouter = new GameEventsRouter();
        }

        public void Route(string json)
        {
            try
            {
                BasePacket basePacket = JsonConvert.DeserializeObject<BasePacket>(json);

                switch (basePacket.Type)
                {
                    case PacketType.Ping:
                        break;

                    case PacketType.ConnectResult:
                        Logg.Log("[Router] Authorized");
                        OnConnect?.Invoke();
                        break;

                    case PacketType.CreateRoom:
                        CreateRoomResponse roomResultCreate = JsonConvert.DeserializeObject<CreateRoomResponse>(json);
                        OnRoomCreate?.Invoke(roomResultCreate);
                        break;

                    case PacketType.JoinRoom:
                        JoinRoomResponse roomResultJoin = JsonConvert.DeserializeObject<JoinRoomResponse>(json);
                        OnRoomJoin?.Invoke(roomResultJoin);
                        break;

                    case PacketType.CloseRoom:
                        CloseRoomResponse roomResultLeave = JsonConvert.DeserializeObject<CloseRoomResponse>(json);
                        OnRoomClosed?.Invoke(roomResultLeave);
                        break;

                    case PacketType.RoomListResponse:
                        RoomListResponse roomList = JsonConvert.DeserializeObject<RoomListResponse>(json);
                        OnRoomList?.Invoke(roomList);
                        break;

                    case PacketType.RoomEvent:
                        RouteRoomEvents(json);
                        break;

                    case PacketType.ClusterEvent:
                        RouteClusterEvents(json);
                        break;

                    case PacketType.GameEvent:
                        GameEventsRouter.Route(json);
                        break;

                    default:
                        Logg.Log("[Router] Unknown: " + basePacket.Type);
                        break;
                }
            }
            catch (JsonException e)
            {
                Logg.LogError("[Router] Parse error: " + e.Message);
            }
        }

        private void RouteClusterEvents(string json)
        {
            ClusterRoomsEventInfo clusterEvent = JsonConvert.DeserializeObject<ClusterRoomsEventInfo>(json);

            switch (clusterEvent.Event)
            {
                case ClusterRoomsEvent.RoomCreated:
                    CreateRoomEventInfo createInfo = JsonConvert.DeserializeObject<CreateRoomEventInfo>(json);
                    OnClusterEventCreateRoom?.Invoke(createInfo);
                    break;

                case ClusterRoomsEvent.RoomClosed:
                    CloseRoomEventInfo closeInfo = JsonConvert.DeserializeObject<CloseRoomEventInfo>(json);
                    OnClusterEventCloseRoom?.Invoke(closeInfo);
                    break;
            }
        }
        private void RouteRoomEvents(string json)
        {
            var e = JsonConvert.DeserializeObject<RoomEventPacket>(json);

            switch (e.Event)
            {
                case RoomEvent.PlayerJoined:
                    OnRoomEventJoin?.Invoke(JsonConvert.DeserializeObject<JoinRoomEventInfo>(json));
                    break;

                case RoomEvent.PlayerLeft:
                    OnRoomEventLeft?.Invoke(JsonConvert.DeserializeObject<LeaveRoomEventInfo>(json));
                    break;

                case RoomEvent.AllReady:
                    OnAllReady?.Invoke(JsonConvert.DeserializeObject<AllReadyEventInfo>(json));
                    break;
            }
        }
    }
}