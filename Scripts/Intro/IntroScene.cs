using CameraMovementSystem;
using System.Threading.Tasks;
using UnityEngine;
using Zenject;
using Core;
using LightSystem;
using AudioSystem;
using SkyboxSystem;

public class IntroScene : MonoBehaviour
{
    [SerializeField] private Camera _cameraFirstWay;
    [SerializeField] private Camera _cameraSecondWay;
    [SerializeField] private float _fadeDuration = 2f;
    [SerializeField] private float _riseButtonQuitDuration = 1.2f;
    [SerializeField] private float _darkAmbientIntensity = -10f;
    [SerializeField] private float _darkSkyboxExposure = 0f;
    [SerializeField] private float _riseDuration = 2f;
    [SerializeField] private EnvironmentState _fullOnEnironment;
    [SerializeField] private EnvironmentState _fullOffEnironment;
    [SerializeField] private Transform _chessBoardTransform;
    [SerializeField] private Light _globalLight;

    private CameraNavigationIntro _cameraNavigationIntro;
    private CameraMovementController _cameraMovementController;
    private CleanupController _cleanupController;
    private SkyboxController _skyboxController;
    private LightController _lightController;
    private PlanetController _planetController;
    private MusicController _musicController;
    private Moon _moon;
    private Sun _sun;
    private IntroUI _introUI;

    [Inject]
    public void Construct(CameraNavigationIntro cameraNavigation,
                          CameraMovementController cameraMovementController,
                          CleanupController cleanupController,
                          SkyboxController skyboxController,
                          LightController lightController,
                          PlanetController planetController,
                          MusicController musicController,
                          Sun sun,
                          Moon moon,
                          IntroUI introUI)
    {
        _cameraMovementController = cameraMovementController;
        _cameraNavigationIntro = cameraNavigation;
        _cleanupController = cleanupController;
        _skyboxController = skyboxController;
        _lightController = lightController;
        _planetController = planetController;
        _musicController = musicController;
        _moon = moon;
        _sun = sun;
        _introUI = introUI;

    }

    private void Awake()
    {
        _lightController.SetGlobalLight(_globalLight);
        _planetController.SetTargetForMainIllumination(_chessBoardTransform);

    }

    private void Start()
    {
        ApplyEnironmentSettings(_fullOffEnironment);
        _ = StartIntro();
    }

    private async Task StartIntro()
    {
        _skyboxController.SetSkybox(SkyboxController.Skyboxed.Space);
        _musicController.PlayByName("GameOfThrones");
        _moon.SetAsMainLuminary();
        _sun.SetVisiblePlanet(false);
        _moon.SetVisiblePlanet(true);

        _ = Task.WhenAll(
            _lightController.RiseAllLightsAsync(_riseDuration),
            _skyboxController.RiseSkyboxAsync(_riseDuration),
            _planetController.FadeOrRisePlanetsColour(fade: false, duration: _riseDuration));

        await _cameraMovementController.ProcessMovementThroughPoints(_cameraFirstWay, _cameraNavigationIntro.mainWay);

        _ = Task.WhenAll(
            _lightController.FadeAllLightsAsync(_fadeDuration, _darkAmbientIntensity),
            _skyboxController.FadeSkyboxAsync(_fadeDuration, _darkSkyboxExposure),
            _planetController.FadeOrRisePlanetsColour(fade: true, duration: _fadeDuration));

        await _cameraMovementController.ProcessMovementThroughPoints(_cameraFirstWay, _cameraNavigationIntro.hidingEnvironmentWay);

        _cameraSecondWay.gameObject.active = true;
        _skyboxController.SetSkybox(SkyboxController.Skyboxed.CloudSky);
        _sun.SetAsMainLuminary();
        _sun.SetVisiblePlanet(true);
        _moon.SetVisiblePlanet(false);

        await _cameraMovementController.ProcessMovementThroughPoints(_cameraSecondWay, _cameraNavigationIntro.risingEnvironmentWay);

        _ = Task.WhenAll(
            _lightController.RiseAllLightsAsync(_riseDuration), 
            _skyboxController.RiseSkyboxAsync(_riseDuration),
            _planetController.FadeOrRisePlanetsColour(fade: false, duration: _riseDuration));

        await _cameraMovementController.ProcessMovementThroughPoints(_cameraSecondWay, _cameraNavigationIntro.secondWay);

        _ = Task.WhenAll(
            _lightController.FadeAllLightsAsync(_fadeDuration, _darkAmbientIntensity),
            _skyboxController.FadeSkyboxAsync(_fadeDuration, _darkSkyboxExposure),
            _planetController.FadeOrRisePlanetsColour(fade: true, duration: _fadeDuration));


        _ = RiseEndUI(_fadeDuration, _riseButtonQuitDuration);

        await _cameraMovementController.ProcessMovementThroughPoints(_cameraSecondWay, _cameraNavigationIntro.hidingEnvironmentWayEnd);

    }

    private async Task RiseEndUI(float risingTextDuration, float risingButtonDuration)
    {
        await _introUI.RisingTextUI(risingTextDuration);
        await Task.Delay(2000);
        await _introUI.RisingButtonUI(risingButtonDuration);
    }

    public void ApplyEnironmentSettings(EnvironmentState state)
    {
        _lightController.ApplyLightState(state);
        _planetController.SetLightPlanetColourInstantly(state.colorPlanetMaterial);
        _skyboxController.SetSkyBoxBrightness(state.darkSkyboxExposure);

    }

    private void OnDestroy()
    {
        _cleanupController.DisposeSceneDisposes();
    }
}
