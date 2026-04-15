using LightSystem;
using LogicViewBinder;
using SkyboxSystem;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;
using Zenject;

namespace Rooms
{
    public class RoomsInstaller : MonoInstaller
    {
        [SerializeField] private GameObject _roomUI;
        [SerializeField] private Transform _tRoomsContainer;
        [SerializeField] private RoomsPanelUI _roomPanelUI;
        [SerializeField] private RoomsInputManager _inputManager;
        [SerializeField] private RoomsSceneUI _roomsSceneUI;
        [SerializeField] private SceneEnvironmentController _environmentController;
        [SerializeField] private PostProcessVolume _postProcessVolume;

        public override void InstallBindings()
        {
            Container.Bind<ViewLogicFactory<RoomUI, Room>>()
                .AsSingle()
                .WithArguments(_roomUI, _tRoomsContainer);

            Container.Bind<LightController>()
                .AsSingle();

            Container.Bind<SkyboxController>()
                .AsSingle();

            Container.Bind<SkyboxConfig>()
                .AsSingle();

            Container.Bind<RoomsPanelUI>()
                .FromInstance(_roomPanelUI)
                .AsSingle();

            Container.Bind<RoomsInputManager>()
                .FromInstance(_inputManager)
                .AsSingle();

            Container.Bind<RoomsScene>()
                .AsSingle()
                .NonLazy();

            Container.Bind<RoomsSceneUI>() 
                .FromInstance(_roomsSceneUI)
                .AsSingle();

            Container.Bind<PostProcessController>()
                .AsSingle()
                .WithArguments(_postProcessVolume);

            Container.Bind<SceneEnvironmentController>() 
                .FromInstance(_environmentController)
                .AsSingle();

            Container.Bind<RoomsController>().AsSingle();
        }
    }
}