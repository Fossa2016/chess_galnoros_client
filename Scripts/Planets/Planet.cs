using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using Zenject;

public class Planet : MonoBehaviour
{
    public bool mainLuminary = false;

    [SerializeField] protected MeshRenderer _mesh;

    protected Material _material;
    protected Color _initialEmission;
    protected PlanetController _planetController;

    [Inject]
    public void Construct(PlanetController planetController)
    {
        _planetController = planetController;

        _planetController.RegisterPlanet(this);
    }

    protected virtual void Awake()
    {
        _material = _mesh.material;

        // Сохраняем начальное HDR-свечение
        _initialEmission = _material.GetColor("_EmissionColor");
    }

    public virtual async Task FadePlanetColour(float duration, CancellationToken token)
    {
        Color startColor = _material.GetColor("_EmissionColor");
        Color targetColor = Color.black;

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

                await Task.Yield();
            }
            _material.SetColor("_EmissionColor", targetColor);
        }
        catch (OperationCanceledException) { }
    }

    public virtual async Task RisePlanetColour(float duration, CancellationToken token)
    {
        Color startColor = _material.GetColor("_EmissionColor");
        Color targetColor = _initialEmission;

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

                await Task.Yield();
            } 
            _material.SetColor("_EmissionColor", targetColor);
        }
        catch (OperationCanceledException) { }
    }

    public void SetLightStateInstantly(Color color) // по идее надо модернизировать функцию, чтоб она в целом планету гасила. Вместе со всем её светом (можно вынести его в отдельный объект)
    {
        _material.SetColor("_EmissionColor", color);
    }

    public virtual void SetVisiblePlanet(bool visible) // и сюда дополнить, свет отрубать.
    {
        _mesh.enabled = visible;
    }

    public void SetAsMainLuminary()
    {
        _planetController.SetMainLuminary(this);
    }

    public void OnDestroy()
    {
        _planetController.RemovePlanet(this);
    }
}
