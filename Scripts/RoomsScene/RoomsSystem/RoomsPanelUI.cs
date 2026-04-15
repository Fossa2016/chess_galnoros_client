namespace Rooms
{
    using Fossium.FossiumAuth;
    using LogicViewBinder;
    using UnityEngine;
    using Zenject;
    using Network;
    using System.Collections.Generic;
    using System.Linq;
    using Unity.VisualScripting;

    public class RoomsPanelUI : MonoBehaviour
    {
        [Inject] private User  _user;
        [Inject] private RoomsController  _roomsController;

        private List<RoomUI> _rooms = new();

        public void CreateRoomClick()
        {
            _roomsController.CreateRoom();
        }

        public void AddRoomUI(RoomUI view, string name, bool usersRoom)
        {
            view.SetName(name);
            view.SetButtonCloseVisibility(usersRoom);

            view.transform.SetAsFirstSibling();

            if (usersRoom)
            {
                SetBlockingRaycasts(view);
            }

            _rooms.Add(view);
        }

        public void RemoveRoomUI(Room room)
        {
            RoomUI roomUI = _rooms.Where(r => r.Logic == room).FirstOrDefault();

            if (roomUI != null)
            {
                _rooms.Remove(roomUI);

                Destroy(roomUI.gameObject);
            }
        }

        private void SetBlockingRaycasts(RoomUI view)
        {
            view.AddComponent<CanvasGroup>().blocksRaycasts = false;
        }
    }
}