namespace Rooms
{
    using ClassicChess.ChessLogic;
    using Core;
    using Network;
    using System.Threading.Tasks;
    using UnityEngine.EventSystems;
    using Zenject;

    public class RoomsScene
    {
        [Inject] private SceneController _sceneController;
        [Inject] private User _user;
        [Inject] private RoomsSceneUI _roomsSceneUI;

        public async Task StartMatch()
        {
            EventSystem.current.enabled = false;

            Logg.Log("Начали партию");

            await _roomsSceneUI.StartTransitionIntoMatch();

            _sceneController.ChangeScene(C.Scenes.ClassicChess);
        }
    }
}