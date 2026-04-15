using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using Zenject;
using LightSystem;
using SkyboxSystem;

public class SceneEnvironmentController : MonoBehaviour
{
    [Header("Scene bindings")]
    [SerializeField] private Light _globalLight;
    [SerializeField] private Transform _planetIlluminationTarget;

    [Header("Optional scene setup")]
    [SerializeField] private bool _initializeOnAwake = true;
    [SerializeField] private EnvironmentState _initialState;

    private LightController _lightController;
    private SkyboxController _skyboxController;
    private PlanetController _planetController;

    public bool HasPlanets => _planetController != null;
    public bool HasGlobalLight => _globalLight != null;

    [Inject]
    public void Construct(
        LightController lightController,
        SkyboxController skyboxController,
        [InjectOptional] PlanetController planetController = null)
    {
        _lightController = lightController;
        _skyboxController = skyboxController;
        _planetController = planetController;
    }

    private void Awake()
    {
        if (_initializeOnAwake)
            Initialize();

        if (_initialState != null)
            ApplyInstant(_initialState);
    }

    public void Initialize()
    {
        if (_globalLight != null)
            _lightController.SetGlobalLight(_globalLight);

        if (_planetController != null && _planetIlluminationTarget != null)
            _planetController.SetTargetForMainIllumination(_planetIlluminationTarget);
    }

    public void SetPlanetIlluminationTarget(Transform target)
    {
        _planetIlluminationTarget = target;

        if (_planetController != null && _planetIlluminationTarget != null)
            _planetController.SetTargetForMainIllumination(_planetIlluminationTarget);
    }

    public void ApplyInstant(EnvironmentState state)
    {
        if (state == null)
            return;

        _lightController.ApplyLightState(state);
        _skyboxController.SetSkyBoxBrightness(state.darkSkyboxExposure);

        if (_planetController != null)
            _planetController.SetLightPlanetColourInstantly(state.colorPlanetMaterial);
    }

    public Task FadeToAsync(EnvironmentState state, float duration)
    {
        if (state == null)
            return Task.CompletedTask;

        List<Task> tasks = new()
        {
            _lightController.FadeAllLightsAsync(duration, state.darkAmbientIntensity),
            _skyboxController.FadeSkyboxAsync(duration, state.darkSkyboxExposure)
        };

        if (_planetController != null)
            tasks.Add(_planetController.FadeOrRisePlanetsColour(true, duration));

        return Task.WhenAll(tasks);
    }

    public Task RiseAsync(float duration)
    {
        List<Task> tasks = new()
        {
            _lightController.RiseAllLightsAsync(duration),
            _skyboxController.RiseSkyboxAsync(duration)
        };

        if (_planetController != null)
            tasks.Add(_planetController.FadeOrRisePlanetsColour(false, duration));

        return Task.WhenAll(tasks);
    }

    public Task FadeLightsAndSkyboxAsync(float duration, EnvironmentState state)
    {
        if (state == null)
            return Task.CompletedTask;

        return Task.WhenAll(
            _lightController.FadeAllLightsAsync(duration, state.darkAmbientIntensity),
            _skyboxController.FadeSkyboxAsync(duration, state.darkSkyboxExposure)
        );
    }

    public Task FadePlanetsAsync(float duration)
    {
        if (_planetController == null)
            return Task.CompletedTask;

        return _planetController.FadeOrRisePlanetsColour(true, duration);
    }

    public Task RisePlanetsAsync(float duration)
    {
        if (_planetController == null)
            return Task.CompletedTask;

        return _planetController.FadeOrRisePlanetsColour(false, duration);
    }

    public void SetSkybox(SkyboxController.Skyboxed type)
    {
        _skyboxController.SetSkybox(type);
    }

    public void SetGlobalLightDirection(Transform luminary, Transform target)
    {
        if (luminary == null || target == null)
            return;

        _lightController.SetGlobalLightDirection(luminary, target);
    }
}