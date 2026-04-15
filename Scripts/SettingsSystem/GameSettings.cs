
namespace Chess.Settings
{
    using static LocalizationSystem.LocalizationController;

    public class GameSettings
    {
        public float VolumeSounds { get; set; } = 0.5f;
        public float VolumeMusic { get; set; } = 0f;
        public Language Language { get; set; } = Language.Russian;
    }
}