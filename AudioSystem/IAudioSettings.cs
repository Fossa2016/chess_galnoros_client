using System;

namespace AudioSystem
{
    public interface IAudioSettings
    {
        public float VolumeMusic { get; set; }
        public float VolumeSounds { get; set; }

        public event Action<float> OnVolumeSoundsChanged;
        public event Action<float> OnVolumeMusicChanged;
    }
}