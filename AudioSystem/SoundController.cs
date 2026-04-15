namespace AudioSystem
{
    using System.Collections.Generic;
    using UnityEngine;
    using Core;
    using Chess.Settings;

    public class SoundController : ICleanUp
    {
        private float _soundsVolume;
        private readonly AudioSource _source;
        private readonly Dictionary<string, AudioClip> _clips = new();
        private readonly IAudioSettings _audioSettings;
        private readonly CleanupController _cleanupController;

        public SoundController(AudioSource source, IAudioSettings audioSettings, CleanupController cleanupController, string resourcesPath = "Sounds")
        {
            _source = source;
            _audioSettings = audioSettings;
            _cleanupController = cleanupController;
             
            LoadAll(resourcesPath);

            _audioSettings.OnVolumeSoundsChanged += UpdateSoundsVolume;
            UpdateSoundsVolume(_audioSettings.VolumeSounds);

            _cleanupController.Register(this);
        }

        public void Play(string key, float volumeScale = 3f)
        {
            if (string.IsNullOrEmpty(key))
            {
                Logg.LogWarning("[SoundManager] Empty sound key");
                return;
            }

            if (_clips.TryGetValue(key, out var clip))
            {
                //_source.PlayOneShot(clip, Mathf.Clamp01(volumeScale));
                _source.PlayOneShot(clip, volumeScale);
            }
            else
            {
                Logg.LogWarning($"[SoundManager] Sound '{key}' not found");
            }
        }

        public bool Has(string key) => _clips.ContainsKey(key);

        private void LoadAll(string path)
        {
            var clips = Resources.LoadAll<AudioClip>(path);

            foreach (var clip in clips)
            {
                if (clip != null && !_clips.ContainsKey(clip.name))
                {
                    _clips[clip.name] = clip;
                }
            }

            Logg.Log($"[SoundManager] Loaded {_clips.Count} sounds from '{path}'");
        }

        private void UpdateSoundsVolume(float value)
        {
            _soundsVolume = value;
            _source.volume = value;
        }

        public void Dispose()
        {
            _audioSettings.OnVolumeSoundsChanged -= UpdateSoundsVolume;
        }
    }
}