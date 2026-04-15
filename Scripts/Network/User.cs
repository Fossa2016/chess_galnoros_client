using ClassicChess.ChessLogic;
using Fossium.FossiumAuth.Models;
using Zenject;

namespace Network
{
    public class User
    {
        [Inject] private NetworkController _networkController;

        public string Id { get; set; }
        public string Name { get; set; }
        public string CurrentRoomId { get; set; }
        public string CurrentEnemyName { get; set; }
        public PieceColor? PlayColour { get; set; }


        public void SetCredentials(UserClientInfo clientInfo)
        {
            Id = clientInfo.UserId;
            Name = clientInfo.UserName;
        }
    }
}