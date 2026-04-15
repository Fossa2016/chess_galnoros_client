namespace LocalizationSystem
{
    using Core;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using UnityEngine;

    public class LocalizationController : ICleanUp
    {

        public enum Language { Russian, English, German, Polish, French }

        public event Action<Language> OnLanguageWasChanged;

        public Language CurrentLanguage { get; private set; } = Language.English;
                

        private Dictionary<string, string> localization = new Dictionary<string, string>();

        private readonly HashSet<TextEdit> registeredTexts = new HashSet<TextEdit>();
        private readonly ILocalizationSettings _localizationSettings;
        private readonly CleanupController _cleanupController;

        public LocalizationController(ILocalizationSettings localizationSettings, CleanupController cleanupController)
        {
            LoadLanguage(CurrentLanguage);
            _localizationSettings = localizationSettings;
            _cleanupController = cleanupController;

            _localizationSettings.OnLanguageChanged += SetLanguage;
            SetLanguage(_localizationSettings.Language);

            _cleanupController.Register(this);
        }

        public void Register(TextEdit text)
        {
            if (registeredTexts.Add(text))
            {
                text.UpdateText();
            }
        }

        public void Unregister(TextEdit text)
        {
            registeredTexts.Remove(text);
        }

        public string GetText(string key)
        {
            if (string.IsNullOrEmpty(key))
                return "";

            if (localization.TryGetValue(key, out string value))
                return value;

            Logg.Log($"Localization key not found: '{key}'");
            return key;
        }

        public void SetLanguage(Language newLanguage)
        {
            if (CurrentLanguage == newLanguage)
                return;

            CurrentLanguage = newLanguage;

            LoadLanguage(CurrentLanguage);

            OnLanguageWasChanged?.Invoke(CurrentLanguage);

            UpdateAllText();
        }

        private void UpdateAllText()
        {
            foreach (var text in registeredTexts)
            {
                text.UpdateText();
            }
        }

        private void LoadLanguage(Language language)
        {
            string path = $"Localization/{language}";

            TextAsset file = Resources.Load<TextAsset>(path);

            if (file == null)
            {
                Debug.LogError($"Localization file not found: {path}");
                return;
            }

            localization = JsonConvert.DeserializeObject<Dictionary<string, string>>(file.text);
        }

        public void Dispose()
        {
            _localizationSettings.OnLanguageChanged -= SetLanguage;
        }
    }
}