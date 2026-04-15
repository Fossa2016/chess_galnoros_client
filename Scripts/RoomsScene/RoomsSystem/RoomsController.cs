namespace Rooms
{
    using Fossium.WS;
    using System.Collections.Generic;
    using Zenject;
    using System;
    using Network.Models;
    using Newtonsoft.Json;
    using Core;
    using System.Threading.Tasks;
    using LogicViewBinder;
    using System.Linq;
    using Network;
    using UnityEngine;

    public class RoomsController : ICleanUp
    {
        [Inject] private ViewLogicFactory<RoomUI, Room> _roomFactory;
        [Inject] private RoomsPanelUI _roomsPanelUI;
        [Inject] private RoomsScene _roomsScene;
        [Inject] private User _user;

        private WSNetworkService _wsService;
        private CleanupController _cleanupController;
        private List<Room> _rooms = new();
        private TaskCompletionSource<CreateRoomResponse> _tcsRoomCreating;
        private TaskCompletionSource<RoomListResponse> _tcsGetAllRooms;
        private TaskCompletionSource<JoinRoomResponse> _tcsJoinRoom;
        private bool _loadingIntoMatch = false;

        public RoomsController(WSNetworkService wsService, CleanupController cleanupController)
        {
            _wsService = wsService;
            _cleanupController = cleanupController;

            _cleanupController.RegisterDisposeSceneChanged(this);

            _wsService.Router.OnRoomCreate += ResultRoomCreating;
            _wsService.Router.OnClusterEventCreateRoom += SomeRoomWasCreated;
            _wsService.Router.OnClusterEventCloseRoom += SomeRoomWasClosed;
            _wsService.Router.OnRoomEventJoin += ProcessSomeoneJoinRoom;
            _wsService.Router.OnRoomJoin += ResultRoomJoining;
            _wsService.OnDisconnect += ProcessDisconnect;
            _wsService.Router.OnRoomList += ResultGetAllRooms;
            _wsService.Router.OnConnect += UpdateRoomsList;

            UpdateRoomsList();
        }

        public async void CreateRoom()
        {
            if (_tcsRoomCreating != null) return;

            if (_user.CurrentRoomId != null)
            {
                CloseRoom(_user.CurrentRoomId);
            }

            CreateRoomRequest request = new CreateRoomRequest()
            {
                Type = PacketType.CreateRoom,
            };

            string json = JsonConvert.SerializeObject(request);
            
            _tcsRoomCreating = new();

            Task<CreateRoomResponse> task = _tcsRoomCreating.Task;

            bool successSend = _wsService.Send(json);

            if (!successSend)
            {
                Logg.LogError("Ошибка отправки пакета создания комнаты");

                _tcsRoomCreating = null;

                return;
            }

            try
            {
                CreateRoomResponse response = await task;

                if (response.Success)
                {
                    Logg.Log("Создали комнату");

                    _user.CurrentRoomId = response.RoomId;
                    _user.PlayColour = response.AssignedColor; // надо будет сбросить при конце партии

                    ProcessCreateRoom(response.RoomId, _user.Name, true);
                }
                else
                {
                    Logg.Log("Something went wring with room creating");
                    Logg.Log(response.Message);
                }
            }
            catch (OperationCanceledException)
            {
                Logg.Log("Room creating was canceled");
            }
            finally
            {
                _tcsRoomCreating = null;
            }
        }

        public void CloseRoom(string roomId)
        {
            Room room = _rooms.FirstOrDefault(r => r.RoomId == roomId);

            if (room == null || !room.IsOwner(_user.Id)) return;

            ProcessCloseRoom(roomId);

            _user.CurrentRoomId = null;

            CloseRoomRequest request = new CloseRoomRequest()
            {
                Type = PacketType.CloseRoom,
                RoomId = roomId
            };

            string json = JsonConvert.SerializeObject(request);
            _wsService.Send(json);
        }

        public async Task JoinRoom(string roomId, string ownerRoom)
        {
            if (_user.CurrentRoomId != null)
            {
                CloseRoom(_user.CurrentRoomId);
            }

            Logg.Log("Заходим в комнату");

            JoinRoomRequest request = new JoinRoomRequest()
            {
                Type = PacketType.JoinRoom,
                RoomId = roomId
            };

            string json = JsonConvert.SerializeObject(request);

            _tcsJoinRoom = new();

            Task<JoinRoomResponse> task = _tcsJoinRoom.Task;

            _wsService.Send(json); 

            try
            {
                JoinRoomResponse response = await task;

                if (response.Success)
                {
                    Logg.Log("Зашли в комнату");

                    _loadingIntoMatch = true;

                    _user.CurrentRoomId = response.RoomId;
                    _user.PlayColour = response.AssignedColor;
                    _user.CurrentEnemyName = ownerRoom;

                    _ = _roomsScene.StartMatch();
                }
            }
            catch (OperationCanceledException)
            {
                Logg.Log("Getting all rooms was canceled");
            }
            finally
            {
                _tcsJoinRoom = null;
            }
        }

        public async Task<List<RoomInfo>> GetAvailableRooms() 
        {
            if (_tcsGetAllRooms != null) return null;

            RoomListRequest request = new RoomListRequest()
            {
                Type = PacketType.RoomListRequest,
            };

            string json = JsonConvert.SerializeObject(request);

            _tcsGetAllRooms = new();

            Task<RoomListResponse> task = _tcsGetAllRooms.Task;

            _wsService.Send(json);

            try
            {
                RoomListResponse response = await task;
                
                return response.Rooms;
            }
            catch (OperationCanceledException)
            {
                Logg.Log("Getting available rooms was canceled");

                return null;
            }
            finally
            {
                _tcsGetAllRooms = null;
            }
        }

        public async void UpdateRoomsList()
        {
            List<RoomInfo> rooms = await GetAvailableRooms();
            if (rooms == null) return;

            // Быстрый доступ по id
            var serverRoomIds = new HashSet<string>(rooms.Select(r => r.RoomId));
            var localRoomIds = new HashSet<string>(_rooms.Select(r => r.RoomId));

            // 1. Удаляем те, которых больше нет на сервере
            var toRemove = _rooms
                .Where(r => !serverRoomIds.Contains(r.RoomId))
                .ToList(); // важно, чтобы не менять коллекцию во время итерации

            foreach (var room in toRemove)
            {
                ProcessCloseRoom(room.RoomId);
            }

            // 2. Добавляем новые комнаты
            var toAdd = rooms
                .Where(r => !localRoomIds.Contains(r.RoomId));

            foreach (var roomInfo in toAdd)
            {
                ProcessCreateRoom(roomInfo.RoomId, roomInfo.UserName, false);
                // userName лучше брать из RoomInfo, если он там есть
            }

            // 3. Существующие не трогаем
        }

        private void ResultRoomCreating(CreateRoomResponse result)
        {
            _tcsRoomCreating?.TrySetResult(result);
            _tcsRoomCreating = null;
        }

        private void ResultGetAllRooms(RoomListResponse result)
        {
            _tcsGetAllRooms?.TrySetResult(result);
            _tcsGetAllRooms = null;
        }

        private void ResultRoomJoining(JoinRoomResponse result) 
        {
            _tcsJoinRoom?.TrySetResult(result);
            _tcsJoinRoom = null;
        }

        private void SomeRoomWasCreated(CreateRoomEventInfo info)
        {
            ProcessCreateRoom(info.RoomId, info.UserName, false);
        }
        private void SomeRoomWasClosed(CloseRoomEventInfo info)
        {
            ProcessCloseRoom(info.RoomId);
        }

        private void ProcessCreateRoom(string roomId, string userName, bool usersRoom)
        {
            var (view, logic) = _roomFactory.Create();
            logic.RoomId = roomId;
            logic.UserName = userName;
            logic.OwnerUserId = usersRoom? _user.Id : null;

            _rooms.Add(logic);

            _roomsPanelUI.AddRoomUI(view, userName, usersRoom);
        }

        private void ProcessCloseRoom(string roomId)
        {
            Room room = _rooms.FirstOrDefault(r => r.RoomId == roomId);

            if (room == null) return;

            _roomsPanelUI.RemoveRoomUI(room);
            _rooms.Remove(room);
        }

        private void ProcessSomeoneJoinRoom(JoinRoomEventInfo info)
        {
            Logg.Log("В нашу комнату вошел " + info.UserName);

            _loadingIntoMatch = true;

            _user.CurrentEnemyName = info.UserName;

            _ = _roomsScene.StartMatch();
        }

        private void ProcessDisconnect()
        {
            if (_user.CurrentRoomId != null)
            {
                ProcessCloseRoom(_user.CurrentRoomId);
            }
        }

        public void Dispose()
        {
            if (!_loadingIntoMatch) // типа чтоб если в менюшку мы уйдём вот это сталось. Или игру закроем коли. Хотя вот что будет если мы начнём загружаться уже и тут что-то произойдёт...
            {
                if (_user.CurrentRoomId != null)
                {
                    CloseRoom(_user.CurrentRoomId);
                }
            }

            _wsService.Router.OnRoomCreate -= ResultRoomCreating;
            _wsService.Router.OnClusterEventCreateRoom -= SomeRoomWasCreated;
            _wsService.Router.OnClusterEventCloseRoom -= SomeRoomWasClosed;
            _wsService.Router.OnRoomEventJoin -= ProcessSomeoneJoinRoom;
            _wsService.OnDisconnect -= ProcessDisconnect;
            _wsService.Router.OnRoomJoin -= ResultRoomJoining;
            _wsService.Router.OnRoomList -= ResultGetAllRooms;
            _wsService.Router.OnConnect -= UpdateRoomsList;

            _tcsRoomCreating?.TrySetCanceled();
            _tcsRoomCreating = null;

            _tcsGetAllRooms?.TrySetCanceled();
            _tcsGetAllRooms = null;

            _tcsJoinRoom?.TrySetCanceled();
            _tcsJoinRoom = null;
        }
    }
}
   