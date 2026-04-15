
namespace LocalizationSystem
{
    using System;
    using static LocalizationController;

    public interface ILocalizationSettings
    {
        Language Language { get; set; }

        public event Action<Language> OnLanguageChanged;
    }
}