namespace Chess.Settings
{
    using AudioSystem;
    using Core;
    using LocalizationSystem;
    using System;
    using Zenject;

    using static LocalizationSystem.LocalizationController;

    public class SettingsController : ICleanUp, IAudioSettings, ILocalizationSettings
    {
        private SaveLoadManager _saveLoadManager;
        private CleanupController _cleanupController;
        private GameSettings _settings = new();

        public event Action<float> OnVolumeSoundsChanged;
        public event Action<float> OnVolumeMusicChanged;
        public event Action<Language> OnLanguageChanged;

        public GameSettings Settings => _settings;

        public float VolumeSounds
        {
            get => _settings.VolumeSounds;
            set
            {
                _settings.VolumeSounds = value;
                OnVolumeSoundsChanged?.Invoke(value);
            }
        }

        public float VolumeMusic
        {
            get => _settings.VolumeMusic;
            set
            {
                _settings.VolumeMusic = value;
                OnVolumeMusicChanged?.Invoke(value);
            }
        }

        public Language Language
        {
            get => _settings.Language;
            set
            {
                _settings.Language = value;
                OnLanguageChanged?.Invoke(value);
            }
        }

        public void ApplyLoaded(GameSettings loaded)
        {
            _settings = loaded;
        }

        [Inject]
        public void Construct(CleanupController cleanupController, SaveLoadManager saveLoadManager)
        {
            _cleanupController = cleanupController;
            _saveLoadManager = saveLoadManager;

            GameSettings settings = _saveLoadManager.LoadSettings();

            if (settings != null)
                ApplyLoaded(settings);

            _cleanupController.RegisterDisposeSceneChanged(this);
        }

        public void SaveSettings()
        {
            _saveLoadManager.SaveSettings(Settings);
        }

        public void Dispose()
        {
            SaveSettings();
        }
    }
}