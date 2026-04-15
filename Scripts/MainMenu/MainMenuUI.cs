namespace Chess.MainMenu
{
    using Fossium.FossiumAuth;
    using UnityEngine;
    using Zenject;
    using Network;
    using System.Threading.Tasks;
    using CameraMovementSystem;
    using NotificationSystem;

    public class MainMenuUI : SceneUI
    {
        [SerializeField] private GameObject _panelChooseTypeGame;
        [SerializeField] private EnvironmentState _fullOnEnv;

        [Inject] private PanelGeneralAuth.FactoryAuthPanel _factoryAuthPanel;
        [Inject] private SceneEnvironmentController _envController;
        [Inject] private CameraNavigationMainMenu _cameraNavigation;
        [Inject] private CameraMovementController _cameraMovementController;

        private NetworkController _networkController;
        private PanelGeneralAuth _panelAuth;
        private MainMenuController _controller;

        [Inject]
        public void Construct(MainMenuController controller, NetworkController networkController)
        {
            _networkController = networkController;
            _controller = controller;

            _networkController.OnSuccessLogin += CloseAuthPanel;
            _networkController.OnSuccessLogin += OpenChooseTypeGamePanel;
        }

        protected override void Awake()
        {
            base.Awake();

            _envController.ApplyInstant(_fullOnEnv);
        }

        public void ButtonPlayClassicWasPressed()
        {
            _ = _controller.PlayClassic();
        }
        public void ButtonPlayGalnorosWasPressed()
        {
            _ = _controller.PlayGalnoros();
        }

        public void OpenAuthPanel()
        {
            if (_panelAuth == null) // если уже открыта, не трогаем
            {
                _panelAuth = _factoryAuthPanel.Create();
            }
        }
        public void CloseAuthPanel()
        {
            if (_panelAuth != null) // если открыта
            {
                _panelAuth.ClosePanelAuth();
                _panelAuth = null;
            }
        }
        public void CloseGame()
        {
            Application.Quit();
        }

        public void OpenChooseTypeGamePanel()
        {
            _panelChooseTypeGame.SetActive(true);
        }

        public void CloseChooseTypeGamePanel()
        {
            _panelChooseTypeGame.SetActive(false);
        }

        public async Task StartWayIntoClassicChess()
        {
            await _cameraMovementController.ProcessMovementThroughPoints(Camera.main, _cameraNavigation.classicChessPointsCameraMove);
            //await _envController.FadeLightsAndSkyboxAsync(_timeFadingEnv, _fullOffEnv);
        }

        public async Task StartWayIntoGalnorosChess()
        {
            await _cameraMovementController.ProcessMovementThroughPoints(Camera.main, _cameraNavigation.galnorosChessPointsCameraMove);
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();

            _networkController.OnSuccessLogin -= CloseAuthPanel;
            _networkController.OnSuccessLogin -= OpenChooseTypeGamePanel;

        }
    }
}