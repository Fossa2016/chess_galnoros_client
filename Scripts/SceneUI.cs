using Chess.UI;
using Core;
using NotificationSystem;
using NotificationSystem.Chess;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using Zenject;

public class SceneUI : MonoBehaviour, ICleanUp
{
    [SerializeField] protected List<CanvasGroup> canvasGroups = new();
    [SerializeField] protected float riseUIDuration = 1f;
    [SerializeField] protected float fadeUIDuration = 1f;
    [SerializeField] protected Transform tNotifPlacement;
    [SerializeField] protected Transform tSettingsPlacement;

    [Inject] protected NotificationPlacementRegistryChess notifPlacementRegistryChess;
    [Inject] protected NotificationControllerChess notificationController;
    [Inject] protected SettingsPanel.FactorySettingsPanel _settingsPanelFactory;

    [Inject] private CleanupController _cleanupController;

    private CancellationTokenSource _ctsUI;
    private SettingsPanel _settingsPanel;

    public virtual bool UIPanelsActiveState { get; set; }

    protected virtual void Awake()
    {
        _cleanupController.RegisterDisposeSceneChanged(this);
        notifPlacementRegistryChess.Register(tNotifPlacement);
    }

    public void OpenSettingsPanel()
    {
        if (_settingsPanel == null)
        {
            _settingsPanel = _settingsPanelFactory.Create(tSettingsPlacement);
        }
    }

    public async Task RiseAllUI(float duration)
    {
        await FadeUI(canvasGroups[0].alpha, 1f, duration);
    }

    public async Task FadeAllUI(float duration)
    {
        await FadeUI(canvasGroups[0].alpha, 0f, duration);
    }

    private async Task FadeUI(float from, float to, float duration)
    {
        if (_ctsUI != null)
        {
            _ctsUI.Cancel();
            _ctsUI.Dispose();
            _ctsUI = null;
        }

        _ctsUI = new CancellationTokenSource();

        CancellationToken token = _ctsUI.Token;

        float elapsed = 0f;

        try
        {
            SetAllUITransparent(from);

            while (elapsed < duration)
            {
                token.ThrowIfCancellationRequested();

                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);

                float alpha = Mathf.Lerp(from, to, t);
                SetAllUITransparent(alpha);

                await Task.Yield();
            }
        }
        catch (OperationCanceledException)
        {
            return;
        }

        SetAllUITransparent(to);
    }

    public void SetAllUITransparent(float value)
    {
        foreach (var cGroup in canvasGroups)
        {
            cGroup.alpha = value;
        }
    }

    public virtual void Dispose()
    {
        if (_ctsUI == null) return;

        _ctsUI.Cancel();
        _ctsUI.Dispose();
        _ctsUI = null;
    }

    protected virtual void OnDestroy()
    {
        notifPlacementRegistryChess.Unregister(tNotifPlacement);
    }
}