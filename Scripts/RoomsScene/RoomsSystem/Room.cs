using ClassicChess.ChessLogic;
using LogicViewBinder;
using Zenject;

namespace Rooms
{
    public class Room : ILogic<RoomUI>
    {
        [Inject] private RoomsController _roomsController;

        public RoomUI View { get; set; }
        public string RoomId { get; set; }
        public string UserName { get; set; }
        public string OwnerUserId { get; set; }
        public bool IsOwner (string id) => OwnerUserId == id;

        public void CloseRoom()
        {
            _roomsController.CloseRoom(RoomId);
        }
        public void JoinRoom()
        {
            _ = _roomsController.JoinRoom(RoomId, UserName);
        }
    }
}