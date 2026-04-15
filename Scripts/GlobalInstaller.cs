
using Core;
using Fossium.FossiumAuth;
using Fossium.WS;
using LocalizationSystem;
using Network;
using UnityEngine;
using System.Threading;
using Zenject;
using Chess.UI;
using CameraMovementSystem;
using Chess.Settings;
using NotificationSystem;
using static NotificationSystem.AppearingNotification;
using AudioSystem;
using NotificationSystem.Chess;
using static NotificationSystem.Chess.ChessNotification;
using static EventBus;
using Chess.Audio;
using Fossium.Audio;

public class GlobalInstaller : MonoInstaller
{
    [SerializeField] private MenuPanel _menuPanel;
    [SerializeField] private AppearingNotification _appearingNotificationPrefab;
    [SerializeField] private ChessNotification _chessNotificationPrefab;
    [SerializeField] private SettingsPanel _settingsPanelPrefab;
    //[SerializeField] private MusicManager _musicManagerPrefab; // потомм.... когда-то.

    public override void InstallBindings()
    {
        Container.Bind<CleanupController>()
            .AsSingle();

        Container.Bind<SaveLoadManager>()
            .AsSingle();

        Container.Bind<SettingsController>()
            .AsSingle();


        Container.Bind(typeof(ILocalizationSettings), typeof(IAudioSettings))
            .FromMethod(ctx => ctx.Container.Resolve<SettingsController>())
            .AsSingle();

        // IAudioSettings → берём из SettingsController.Settings
        //Container.Bind<IAudioSettings>()
        //    .FromMethod(ctx => ctx.Container.Resolve<SettingsController>()) 
        //    .AsSingle();

        // SoundManager — теперь Zenject сам прокинет IAudioSettings
        var go = new GameObject("SoundSource");
        DontDestroyOnLoad(go);
        var source = go.AddComponent<AudioSource>();

        Container.Bind<SoundController>()
            .FromMethod(ctx => new SoundController(
                source,
                ctx.Container.Resolve<IAudioSettings>(),
                ctx.Container.Resolve<CleanupController>(),
                C.Paths.PathSounds))
            .AsSingle();

        var musicGo = new GameObject("MusicSource");
        DontDestroyOnLoad(musicGo);
        var musicSource = musicGo.AddComponent<AudioSource>();
        musicSource.loop = false;
        musicSource.playOnAwake = false;

        Container.Bind<MusicController>()
            .FromMethod(ctx => new MusicController(
                musicSource,
                ctx.Container.Resolve<IAudioSettings>(),
                ctx.Container.Resolve<CleanupController>(),
                C.Paths.PathMusic,
                2f))
            .AsSingle();

        Container.Bind(new[]
            {
                typeof(GameSounds),
                typeof(IDoorSounder),
                typeof(IButtonClickSounder),
                typeof(IRoomSounder),
                typeof(ITestSoundVolumeSounder),
                typeof(IPressCustomToggleSounder),
                typeof(IPressNavigationToggleSounder),
            })
            .To<GameSounds>()
            .AsSingle();

        Container.Bind<GameMusic>()
            .AsSingle()
            .NonLazy();

        //Container
        //.Bind<MusicManager>()
        //.FromComponentInNewPrefab(_musicManagerPrefab) // потомм.... когда-то.
        //.AsSingle()
        //.NonLazy();

        Container.Bind<InputEvents>()
            .AsSingle();

        Container.Bind<MatchEvents>()
            .AsSingle();

        Container.Bind<LocalizationController>()
            .AsSingle();

        Container.Bind<WSNetworkService>()
            .AsSingle()
            .WithArguments(Config.WsURL);

        Container.Bind<SessionProvider>()
            .AsSingle();

        Container.Bind<User>()
            .AsSingle();

        Container.Bind<SceneController>()
            .AsSingle();
         
        Container.Bind<SynchronizationContext>()
            .FromInstance(SynchronizationContext.Current)
            .AsSingle();


        Container.Bind<MenuPanel>()
            .FromInstance(_menuPanel)
            .AsSingle();

        Container.Bind<SettingsPanel>()
            .FromInstance(_settingsPanelPrefab)
            .AsSingle();

        Container.Bind<CameraMovementController>()
            .AsSingle();

        Container.Bind<AppearingNotification>()
            .FromInstance(_appearingNotificationPrefab)
            .AsSingle(); // префаб как синглтон-шаблон

        Container.Bind<ChessNotification>()
            .FromInstance(_chessNotificationPrefab)
            .AsSingle(); // префаб как синглтон-шаблон

        Container.Bind(typeof(NotificationPlacementRegistry), typeof(NotificationPlacementRegistryChess))
            .To<NotificationPlacementRegistryChess>()
            .AsSingle();

        Container.Bind(typeof(NotificationController), typeof(NotificationControllerChess))
            .To<NotificationControllerChess>()
            .AsSingle();

        #region Factories

        Container.BindFactory<Transform, AppearingNotification, FactoryAppearNotif>()
            .FromFactory<AppearNotifFactory>();

        Container.BindFactory<Transform, ChessNotification, FactoryChessNotif>()
            .FromFactory<ChessNotifFactory>();

        Container.BindFactory<Transform, MenuPanel, MenuPanel.FactoryMainMenu>()
            .FromFactory<MenuPanel.MenuPanelFactory>();

        Container.BindFactory<Transform, SettingsPanel, SettingsPanel.FactorySettingsPanel>()
            .FromFactory<SettingsPanel.SettingsPanelFactory>();

        #endregion

        Container.BindInterfacesAndSelfTo<NetworkController>().AsSingle();
    }
}