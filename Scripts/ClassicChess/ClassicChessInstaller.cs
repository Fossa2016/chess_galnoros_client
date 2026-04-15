namespace ClassicChess
{
    using ClassicChess.ChessLogic;
    using ClassicChess.UI;
    using Core;
    using Core.InputSystem;
    using System;
    using UnityEngine;
    using Zenject;
    using LocalizationSystem;
    using CameraMovementSystem;
    using LightSystem;
    using SkyboxSystem;
    using Chess.UI;

    public class ClassicChessInstaller : MonoInstaller
    {
        [SerializeField] private InputManager _inputManager;
        [SerializeField] private TransformPawnPanel _chooseFigurePanelPrefab;
        [SerializeField] private RectTransform _rtUICanvas;
        [SerializeField] private ChessPieceSpawnerEqual _chessPieceSpawnerEqual;
        [SerializeField] private CameraNavigationClassicChess _cameraNavigation;
        [SerializeField] private SceneEnvironmentController _sceneEnvironmentController;
        [SerializeField] private SkyboxConfig _skyboxConfig;
        [SerializeField] private MatchMenuPanel _matchMenuPanelPrefab;
        [SerializeField] private DrawAgreementPanel _drawAgreementPanelPrefab;
        [SerializeField] private ClassicChessScene _classicChessScene; // типа логика, но не логика.
        [SerializeField] private ClassicChessSceneUI _classicChessSceneUI; // типа UI, но не UI...

        public override void InstallBindings()
        {

            Container.BindFactory<PawnPiece, TransformPawnPanel, TransformPawnPanel.Factory>()
                .FromComponentInNewPrefab(_chooseFigurePanelPrefab)
                .UnderTransform(_rtUICanvas);

            Container.Bind<CheckController>()
                .AsSingle();

            Container.Bind<ChessLogic.BoardState>()
                .AsSingle();

            Container.Bind<LightController>()
                .AsSingle();

            Container.Bind<SkyboxController>()
                .AsSingle();

            Container.Bind<SkyboxConfig>()
                .FromInstance(_skyboxConfig)
                .AsSingle();

            Container.Bind<ChessArbitrator>()
                .AsSingle();

            Container.Bind<UIController>()
                .AsCached()
                .NonLazy();

            Container.Bind<InputManager>()
                .FromInstance(_inputManager) 
                .AsSingle();

            Container.Bind<SceneEnvironmentController>()
                .FromInstance(_sceneEnvironmentController) 
                .AsSingle();

            Container.Bind<ClassicChessScene>()
                .FromInstance(_classicChessScene) 
                .AsSingle();

            Container.Bind<ClassicChessSceneUI>()
                .FromInstance(_classicChessSceneUI) 
                .AsSingle();


            Container.Bind<ChessPieceSpawnerEqual>()
                .FromInstance(_chessPieceSpawnerEqual)
                .AsSingle();

            Container.Bind<CameraNavigationClassicChess>()
                .FromInstance(_cameraNavigation)
                .AsSingle();


            Container.Bind<MatchMenuPanel>()
                .FromInstance(_matchMenuPanelPrefab)
                .AsSingle();

            Container.BindFactory<Transform, bool, MatchMenuPanel, MatchMenuPanel.FactoryMatchMainMenu>()
                .FromFactory<MatchMenuPanel.MatchMenuPanelFactory>();


            Container.Bind<DrawAgreementPanel>()
                .FromInstance(_drawAgreementPanelPrefab)
                .AsSingle();

            Container.BindFactory<Transform, DrawAgreementPanel, DrawAgreementPanel.FactoryDrawAgreementPanel>()
                .FromFactory<DrawAgreementPanel.DrawAgreementPanelFactory>();
        }
    }
}