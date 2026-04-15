namespace Chess.MainMenu
{

    using UnityEngine;
    using Zenject;
    using CameraMovementSystem;
    using Core;
    using Fossium.FossiumAuth;
    using LightSystem;
    using SkyboxSystem;
    using AudioSystem;

    public class MainMenuInstaller : MonoInstaller
    {
        [SerializeField] private GameManager _gameManager;
        [SerializeField] private MainMenuUI _mainMenuUI;
        [SerializeField] private CameraNavigationMainMenu _cameraNavigation;
        [SerializeField] private CameraEventsManagerMainMenu _cameraEventsManager;
        [SerializeField] private PanelGeneralAuth _panelGeneralAuth;
        [SerializeField] private RectTransform _rtForAuthPanel;
        [SerializeField] private SceneEnvironmentController _sceneEnvController;
        [SerializeField] private SkyboxConfig _skyboxConfig;

        public override void InstallBindings()
        {
            Container.Bind<GameManager>()
              .FromInstance(_gameManager)
              .AsCached();

            Container.Bind<MainMenuUI>()
              .FromInstance(_mainMenuUI)
              .AsCached();

            Container.Bind<CameraNavigationMainMenu>()
              .FromInstance(_cameraNavigation)
              .AsCached();

            Container.Bind<CameraEventsManager>()
              .FromInstance(_cameraEventsManager)
              .AsCached();

            Container.Bind<LightController>()
                .AsSingle();

            Container.Bind<SkyboxController>()
                .AsSingle();

            Container.Bind<SkyboxConfig>()
                .FromInstance(_skyboxConfig)
                .AsSingle();

            Container.Bind<MainMenuController>()
                .AsSingle();

            Container.Bind<SceneEnvironmentController>()
                .FromInstance(_sceneEnvController)
                .AsSingle();

            Container.BindFactory<PanelGeneralAuth, PanelGeneralAuth.FactoryAuthPanel>()
                .FromComponentInNewPrefab(_panelGeneralAuth)
                .UnderTransform(_rtForAuthPanel);
        }
    }
}