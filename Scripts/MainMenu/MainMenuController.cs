namespace Chess
{

    using System.Threading.Tasks;
    using Chess.MainMenu;
    using Core;
    using Fossium.FossiumAuth;
    using Fossium.FossiumAuth.Models;
    using Fossium.WS;
    using Network;
    using UnityEngine;

    public class MainMenuController
    {
        private SceneController _sceneController;
        private SaveLoadManager _saveLoadManager;
        private SessionProvider _sessionProvider;
        private MainMenuUI _mainMenuUI;
        private WSNetworkService _networkService;
        private User _user;


        public MainMenuController(SceneController sceneController, SaveLoadManager saveLoadManager
            , SessionProvider sessionProvider, MainMenuUI mainMenuUI, WSNetworkService networkService, User user)
        {
            _sceneController = sceneController;
            _saveLoadManager = saveLoadManager;
            _sessionProvider = sessionProvider;
            _mainMenuUI = mainMenuUI;
            _networkService = networkService;
            _user = user;

            _sceneController.currentScene = C.Scenes.MainMenu;

            ProcessInitialazingFossiumSession();
        }

        public async Task PlayClassic()
        {
            await _mainMenuUI.StartWayIntoClassicChess();
            _sceneController.ChangeScene(C.Scenes.RoomsScene);
        }

        public async Task PlayGalnoros()
        {
            await _mainMenuUI.StartWayIntoGalnorosChess();
        }

        private void ProcessInitialazingFossiumSession()
        {
            if (_sessionProvider.IsLoggedIn) return; // если не в первый раз зашли в главное меню

            TokenInfo tokenInfo = _saveLoadManager.LoadTokenPrefs();

            if (tokenInfo != null)
            {
                _sessionProvider.SetSession(tokenInfo?.Token, tokenInfo?.ExpireTime);
                UserClientInfo clientInfo = _saveLoadManager.LoadUserCredentialsPrefs();

                if (clientInfo != null)
                {
                    _user.SetCredentials(clientInfo);
                }
            }

            if (!_sessionProvider.IsLoggedIn)
            {
                Logg.Log("Панель открывем?");
                _mainMenuUI.OpenAuthPanel();
            }
            else
            {
                _ = _networkService.OpenWSAndConnect(_sessionProvider.Token);
            }
        }
    }
}