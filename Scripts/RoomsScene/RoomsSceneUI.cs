using Chess.UI;
using System.Threading.Tasks;
using UnityEngine;
using Zenject;
using static Chess.UI.SettingsPanel;

public class RoomsSceneUI : SceneUI
{
    public Timeline TimelineTransitionIntoMatch { get; set; }

    [SerializeField] private RectTransform _tSceneUI;
    [SerializeField] private EnvironmentState _fullOffEnv;

    [Header("Rise")]
    [SerializeField] private float _riseSkyboxDuration = 1f;
    [SerializeField] private int _delayBeforeTransition = 2000;

    [Header("Transition Timeline")]
    [SerializeField] private float _bloomStart = 0.0f;
    [SerializeField] private float _bloomDuration = 0.5f;
    [SerializeField] private float _bloomTarget = 45f;

    [SerializeField] private float _ppStart = 0.4f;
    [SerializeField] private float _ppDuration = 2f;
    [SerializeField] private float _chromaticTarget = 1f;
    [SerializeField] private float _lensDistortionTarget = -100f;
    [SerializeField] private float _lensCenterXTarget = 1f;

    [SerializeField] private float _fadeUIStart = 1.2f;
    [SerializeField] private float _fadeSkyboxStart = 1.4f;
    [SerializeField] private float _fadeUIDuration = 0.5f;
    [SerializeField] private float _fadeSkyboxDuration = 1f;

    [Inject] private SceneEnvironmentController _environmentController;
    [Inject] private MenuPanel.FactoryMainMenu _menuPanelFactory;
    [Inject] private PostProcessController _ppController;
    [Inject] private FactorySettingsPanel _factorySettingsPanel;

    private MenuPanel _menuPanel;
    private SettingsPanel _settingsPanel;

    private async void Start()
    {
        SetAllUITransparent(0f);

        await Task.Delay(200);
        await RiseAllView(riseUIDuration, _riseSkyboxDuration);
    }

    public async Task StartTransitionIntoMatch()
    {
        TimelineTransitionIntoMatch = new Timeline()
            .At(_bloomStart, () => _ppController.SetBloomIntensity(_bloomTarget, _bloomDuration))
            .At(_ppStart, () => _ppController.SetChromaticIntensity(_chromaticTarget, _ppDuration))
            .At(_ppStart, () => _ppController.SetLensDistortionIntensity(_lensDistortionTarget, _ppDuration))
            .At(_ppStart, () => _ppController.SetLensCenterXMultiplier(_lensCenterXTarget, _ppDuration))
            .At(_fadeUIStart, () => FadeAllUI(_fadeUIDuration))
            .At(_fadeSkyboxStart, () => _environmentController.FadeLightsAndSkyboxAsync(_fadeSkyboxDuration, _fullOffEnv));

        await TimelineTransitionIntoMatch.Play();
    }

    public void ShowMenuPanelClick()
    {
        if (_menuPanel != null)
        {
            Destroy(_menuPanel.gameObject);
            _menuPanel = null;
        }
        else
        {
            _menuPanel = _menuPanelFactory.Create(_tSceneUI);
            _menuPanel.OnSettingsRequested = ShowSettings;
        }
    }

    public void ShowSettings()
    {
        if (_menuPanel != null)
        {
            Destroy(_menuPanel.gameObject);
            _menuPanel = null;
        }

        if (_settingsPanel != null)
        {
            Destroy(_settingsPanel.gameObject);
            _settingsPanel = null;
        }

        _settingsPanel = _factorySettingsPanel.Create(tSettingsPlacement);
    }

    private async Task RiseAllView(float riseUIDuration, float riseSkyboxDuration)
    {
        Task taskUI = RiseAllUI(riseUIDuration);
        Task taskSkybox = _environmentController.RiseAsync(riseSkyboxDuration);
        await Task.WhenAll(taskUI, taskSkybox);
    }
}