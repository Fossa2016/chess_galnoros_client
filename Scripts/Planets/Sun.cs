using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

public class Sun : Planet
{
    [SerializeField] private LensFlare _lens;

    private float _initialBrightness;
    private float _initialIntensity;

    protected override void Awake()
    {
        base.Awake();

        _material = _mesh.material;

        // Сохраняем начальное HDR-свечение
        _initialBrightness = _lens.brightness;        
    }

    public override void SetVisiblePlanet(bool visible) // и сюда дополнить, свет отрубать.
    {
        base.SetVisiblePlanet(visible);

        _lens.enabled = visible;
    }


    public override async Task FadePlanetColour(float duration, CancellationToken token)
    {
        Color startColor = _material.GetColor("_EmissionColor");
        Color targetColor = Color.black;

        float startBrightness = _lens.brightness;
        float targetBrightness = 0f;

        float elapsed = 0f;

        try
        {
            while (elapsed < duration)
            {
                token.ThrowIfCancellationRequested();
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);

                _material.SetColor("_EmissionColor",
                    Color.Lerp(startColor, targetColor, t));
                _lens.brightness = Mathf.Lerp(startBrightness, targetBrightness, t);
                 
                await Task.Yield();
            }
            _material.SetColor("_EmissionColor", targetColor);
            _lens.brightness = targetBrightness;
        }
        catch (OperationCanceledException) { }
    }

    public override async Task RisePlanetColour(float duration, CancellationToken token)
    {
        Color startColor = _material.GetColor("_EmissionColor");
        Color targetColor = _initialEmission;

        float startBrightness = _lens.brightness;
        float targetBrightness = _initialBrightness;

        float elapsed = 0f;
        try
        {
            while (elapsed < duration)
            {
                token.ThrowIfCancellationRequested();

                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);

                _material.SetColor("_EmissionColor",
                    Color.Lerp(startColor, targetColor, t));

                _lens.brightness = Mathf.Lerp(startBrightness, targetBrightness, t);

                await Task.Yield();
            }
            _material.SetColor("_EmissionColor", targetColor);
            _lens.brightness = targetBrightness;
        }
        catch (OperationCanceledException) { }
    }


}





