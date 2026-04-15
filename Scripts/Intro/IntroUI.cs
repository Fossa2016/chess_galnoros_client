using Core;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using Zenject;

public class IntroUI : MonoBehaviour, ICleanUp
{    
    [SerializeField] private CanvasGroup _textGroup;
    [SerializeField] private CanvasGroup _buttonGroup;

    private CancellationTokenSource _cts;
    private CleanupController _cleanupController;

    [Inject]
    public void Construct(CleanupController cleanupController)
    {
        _cleanupController = cleanupController;

        _cleanupController.RegisterDisposeSceneChanged(this);
    }

    public async Task RisingTextUI(float duration)
    {
        await RisingtUI(duration, _textGroup);
    }

    public async Task RisingButtonUI(float duration)
    {
        await RisingtUI(duration, _buttonGroup);
    }

    public void OnEscapeButtonPressed()
    {
        Debug.Log("Закрыли приложение");
        Application.Quit();
    }
        private async Task RisingtUI(float duration, CanvasGroup canvas)
    {
        _cts?.Cancel();
        _cts?.Dispose();
        _cts = new CancellationTokenSource();

        CancellationToken token = _cts.Token;

        float targetAlpha = 1;
        float initialAlpha = canvas.alpha;

        float elapsed = 0f;

        try
        {
            while (elapsed < duration)
            {
                token.ThrowIfCancellationRequested();

                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);

                canvas.alpha = Mathf.Lerp(initialAlpha, targetAlpha, t);

                await Task.Yield();
            }
            canvas.alpha = targetAlpha;
        }
        catch (OperationCanceledException) { }
    }

    public void Dispose()
    {
        _cts?.Cancel();
        _cts?.Dispose();
    }
}
