namespace Chess.UI
{
    using Chess.Settings;
    using Fossium.UI;
    using LocalizationSystem;
    using UnityEngine;
    using Zenject;

    public class SettingsPanel : BaseCreatingPanel
    {
        public class FactorySettingsPanel : PlaceholderFactory<Transform, SettingsPanel> { }

        public class SettingsPanelFactory : IFactory<Transform, SettingsPanel>
        {
            private readonly DiContainer _container;
            private readonly GameObject _prefab;

            public SettingsPanelFactory(DiContainer container, SettingsPanel prefab)
            {
                _container = container;
                _prefab = prefab.gameObject;
            }

            public SettingsPanel Create(Transform parent)
            {
                return _container.InstantiatePrefabForComponent<SettingsPanel>(_prefab, parent);
            }
        }

        public enum SettingsPanels { Sound, Localization }

        [SerializeField] private ParameterSlider _soundVolumeParameter;
        [SerializeField] private ParameterSlider _musicVolumeParameter;
        [SerializeField] private LanguageToggleGroup _languageToggleGroup;
        [SerializeField] private float TEST_SOUND_COOLDOWN = 0.3f;
        [SerializeField] private NavigationToggleGroup _navigationToggleGroup;
        
        [Inject] private SettingsController _settingsController;
        [Inject] private ITestSoundVolumeSounder _testSoundVolumeSounder;

        private static int _currentIndexOpenNaviagationTab = 0;

        private float _lastTestSoundTime;

        protected override void Awake()
        {
            base.Awake();

            SynchronizeUISettings();

            _navigationToggleGroup.SyncNavigationVision(_currentIndexOpenNaviagationTab);

            _soundVolumeParameter.OnValueChanged += SoundVolumeChanged;
            _musicVolumeParameter.OnValueChanged += MusicVolumeChanged;
            _languageToggleGroup.OnToggleSelected += LanguageChanged;
            _navigationToggleGroup.OnNavigationStateChanged += SettingsPanelChanged;
        }

        public void SynchronizeUISettings()
        {
            _soundVolumeParameter.SetValueWithoutNotify(_settingsController.Settings.VolumeSounds);
            _musicVolumeParameter.SetValueWithoutNotify(_settingsController.Settings.VolumeMusic);
            _languageToggleGroup.SyncVisualize(_settingsController.Settings.Language);
        }

        public void ClosePanel()
        {
            Destroy(gameObject);
        }

        #region Implementation settings

        private void SoundVolumeChanged(float v)
        {
            _settingsController.VolumeSounds = v;

            if (Time.time - _lastTestSoundTime >= TEST_SOUND_COOLDOWN)
            {
                _lastTestSoundTime = Time.time;
                _testSoundVolumeSounder.PlaySoundTestSoundVolume();
            }
        }
        private void MusicVolumeChanged(float v) => _settingsController.VolumeMusic = v;
        private void SettingsPanelChanged(int index) => _currentIndexOpenNaviagationTab = index;
        private void LanguageChanged(LocalizationController.Language l) => _settingsController.Language = l;

        #endregion

        protected override void OnDestroy()
        {
            base.OnDestroy();

            _settingsController.SaveSettings();

            _soundVolumeParameter.OnValueChanged -= SoundVolumeChanged;
            _musicVolumeParameter.OnValueChanged -= MusicVolumeChanged;
            _languageToggleGroup.OnToggleSelected -= LanguageChanged;
            _navigationToggleGroup.OnNavigationStateChanged -= SettingsPanelChanged;
        }
    }
}