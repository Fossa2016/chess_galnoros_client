using Core;
using LightSystem;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

public class PlanetController : ICleanUp
{
    public Action<Planet> OnNewMainLuminaryWasInserted;

    private List<Planet> _planets = new();
    private CancellationTokenSource _cts;
    private CleanupController _cleanupController;
    private Planet _mainLuminary;
    private Transform _targetTransformForIllumination;
    private LightController _lightController;

    public PlanetController(CleanupController cleanupController, LightController lightController)
    {
        _cleanupController = cleanupController;

        _cleanupController.RegisterDisposeSceneChanged(this);

        _lightController = lightController;
        OnNewMainLuminaryWasInserted += SetMainLuminary;
    }

    public void SetTargetForMainIllumination(Transform target)
    {
        _targetTransformForIllumination = target;
    }

    public void RegisterPlanet(Planet planet)
    {
        _planets.Add(planet);
    }
    public void RemovePlanet(Planet planet)
    {
        _planets.Remove(planet);
    }

    public async Task FadeOrRisePlanetsColour(bool fade, float duration)
    {
        if (_planets.Count == 0)
            return;

        _cts?.Cancel();
        _cts?.Dispose();
        _cts = new CancellationTokenSource();

        CancellationToken token = _cts.Token;

        List<Task> tasks = new List<Task>();

        foreach (var planet in _planets)
        {
            if (planet != null)
            {
                Task safeTask = AdditionalFuncties.SafeIgnoreCancelations(fade? 
                    planet.FadePlanetColour(duration, token) : 
                    planet.RisePlanetColour(duration, token));
                tasks.Add(safeTask);
            }
        }

        await Task.WhenAll(tasks); // ждём, пока все погаснут
    }

    public void SetLightPlanetColourInstantly(Color color) // потом можно будет и всё состояние передать
    {
        foreach (Planet planet in _planets)
        {
            planet.SetLightStateInstantly(color);
        }
    }

    public Task SetLightPlanetStateAsync(Color color)
    {
        return Task.Delay(10);
    }

    public void SetMainLuminary(Planet planet)
    {
        if (_mainLuminary != null)
            _mainLuminary.mainLuminary = false;

        _mainLuminary = planet;
        _mainLuminary.mainLuminary = true;

        _lightController.SetGlobalLightDirection(
            _mainLuminary.transform,
            _targetTransformForIllumination);
    }

    public void Dispose()
    {
        _cts?.Cancel();
        _cts?.Dispose();
    }
}
