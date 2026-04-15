using CameraMovementSystem;
using LightSystem;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;
using Core;
using AudioSystem;
using SkyboxSystem;

public class IntroInstaller : MonoInstaller
{
    [SerializeField] private CameraNavigationIntro _cameraNavigation;
    [SerializeField] private IntroScene _introScene;
    [SerializeField] private GameManager _gameManager;
    [SerializeField] private SkyboxConfig _skyboxConfig;
    [SerializeField] private Moon _moon;
    [SerializeField] private Sun _sun;
    [SerializeField] private IntroUI _introUI;

    public override void InstallBindings()
    {
        Container.Bind<IntroScene>()
          .FromInstance(_introScene) 
          .AsCached();

        Container.Bind<GameManager>()
          .FromInstance(_gameManager)
          .AsCached();

        Container.Bind<CameraNavigationIntro>()
          .FromInstance(_cameraNavigation)
          .AsCached();

        Container.Bind<Sun>()
          .FromInstance(_sun)
          .AsCached();

        Container.Bind<Moon>()
          .FromInstance(_moon)
          .AsCached();

        Container.Bind<IntroUI>()
          .FromInstance(_introUI)
          .AsCached();

        Container.Bind<CleanupController>()
            .AsSingle();

        Container.Bind<LightController>()
            .AsSingle();

        Container.Bind<SkyboxController>()
            .AsSingle();

        Container.Bind<PlanetController>()
            .AsSingle();
        
        Container.Bind<SkyboxConfig>()
            .FromInstance(_skyboxConfig)
            .AsSingle();
    }
}