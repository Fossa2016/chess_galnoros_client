namespace AudioSystem
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;
    using Core;
    using UnityEngine;

    public class MusicController : ICleanUp
    {
        private readonly AudioSource _source;
        private readonly IAudioSettings _audioSettings;
        private readonly CleanupController _cleanupController;

        private readonly List<AudioClip> _allMusic = new();
        private readonly List<AudioClip> _playlist = new();

        private readonly System.Random _random = new();

        private CancellationTokenSource _cts;
        private int _currentIndex = -1;
        private bool _isPlaylistRunning;
        private float _fadeDuration;

        public bool IsPlaying => _source != null && _source.isPlaying;
        public bool IsPlaylistRunning => _isPlaylistRunning;

        public MusicController(
            AudioSource source,
            IAudioSettings audioSettings,
            CleanupController cleanupController,
            string resourcesPath = "Music",
            float fadeDuration = 2f)
        {
            _source = source;
            _audioSettings = audioSettings;
            _cleanupController = cleanupController;
            _fadeDuration = fadeDuration;

            LoadAll(resourcesPath);

            _audioSettings.OnVolumeMusicChanged += UpdateMusicVolume;
            UpdateMusicVolume(_audioSettings.VolumeMusic);

            _cleanupController.Register(this);
        }

        public void StartPlaylist(bool shuffle = false)
        {
            if (_playlist.Count == 0)
            {
                Logg.LogWarning("[MusicController] Playlist is empty");
                return;
            }

            if (shuffle)
                ShufflePlaylist();

            if (_isPlaylistRunning)
                return;

            _isPlaylistRunning = true;
            _ = RunPlaylistLoop();
        }

        public void StopMusic()
        {
            CancelCurrentFlow();
            _isPlaylistRunning = false;
            _source.Stop();
            _source.clip = null;
        }

        public void SetPlaylist(IEnumerable<string> clipNames, bool shuffle = false)
        {
            _playlist.Clear();
            _currentIndex = -1;

            foreach (var name in clipNames)
            {
                var clip = _allMusic.FirstOrDefault(c => c != null && c.name == name);
                if (clip != null)
                {
                    _playlist.Add(clip);
                }
                else
                {
                    Logg.LogWarning($"[MusicController] Music '{name}' not found");
                }
            }

            if (shuffle)
                ShufflePlaylist();
        }

        public void SetPlaylist(IEnumerable<AudioClip> clips, bool shuffle = false)
        {
            _playlist.Clear();
            _currentIndex = -1;

            foreach (var clip in clips)
            {
                if (clip != null)
                    _playlist.Add(clip);
            }

            if (shuffle)
                ShufflePlaylist();
        }

        public void UseAllAsPlaylist(bool shuffle = false)
        {
            _playlist.Clear();
            _playlist.AddRange(_allMusic.Where(c => c != null));
            _currentIndex = -1;

            if (shuffle)
                ShufflePlaylist();
        }

        public async Task PlayByName(string name)
        {
            var clip = _allMusic.FirstOrDefault(c => c != null && c.name == name);
            if (clip == null)
            {
                Logg.LogWarning($"[MusicController] Music '{name}' not found");
                return;
            }

            _isPlaylistRunning = false;
            await SafePlayAsync(clip);
        }

        public async Task PlayClip(AudioClip clip)
        {
            if (clip == null)
            {
                Logg.LogWarning("[MusicController] Clip is null");
                return;
            }

            _isPlaylistRunning = false;
            await SafePlayAsync(clip);
        }

        public void SetFadeDuration(float fadeDuration)
        {
            _fadeDuration = Mathf.Max(0f, fadeDuration);
        }

        public bool Has(string name)
        {
            return _allMusic.Any(c => c != null && c.name == name);
        }

        private void LoadAll(string path)
        {
            var clips = Resources.LoadAll<AudioClip>(path);

            foreach (var clip in clips)
            {
                if (clip != null && !_allMusic.Contains(clip))
                {
                    _allMusic.Add(clip);
                }
            }

            Logg.Log($"[MusicController] Loaded {_allMusic.Count} tracks from '{path}'");
        }

        private async Task RunPlaylistLoop()
        {
            while (_isPlaylistRunning)
            {
                AudioClip nextClip = GetNextClip();

                if (nextClip == null)
                {
                    Logg.LogWarning("[MusicController] Next clip is null, stopping playlist");
                    _isPlaylistRunning = false;
                    return;
                }

                await SafePlayAsync(nextClip);

                if (!_isPlaylistRunning)
                    return;
            }
        }

        private AudioClip GetNextClip()
        {
            if (_playlist == null || _playlist.Count == 0)
                return null;

            _currentIndex++;
            if (_currentIndex >= _playlist.Count)
                _currentIndex = 0;

            return _playlist[_currentIndex];
        }

        private async Task SafePlayAsync(AudioClip clip)
        {
            CancelCurrentFlow();
            _cts = new CancellationTokenSource();

            try
            {
                await PlayFlowAsync(clip, _cts.Token);
            }
            catch (OperationCanceledException)
            {
            }
            catch (Exception ex)
            {
                Logg.LogError("[MusicController] PlayFlow error: " + ex.Message);
            }
        }

        private async Task PlayFlowAsync(AudioClip clip, CancellationToken ct)
        {
            if (clip == null)
                return;

            if (!HasSource()) return;

            if (_source.clip != null && _source.isPlaying)
            {
                await FadeOutAsync(ct);
            }

            if (!HasSource()) return;
            _source.Stop();
            _source.clip = clip;
            _source.volume = 0f;
            _source.Play();

            await FadeInAsync(ct);

            await Task.Delay(TimeSpan.FromSeconds(clip.length), ct);
        }

        private async Task FadeOutAsync(CancellationToken ct)
        {
            if (!HasSource()) return;

            if (_fadeDuration <= 0f)
            {
                _source.volume = 0f;
                return;
            }

            float start = _source.volume;
            float time = 0f;

            while (time < _fadeDuration)
            {
                ct.ThrowIfCancellationRequested();

                if (!HasSource()) return;
                time += Time.deltaTime;
                _source.volume = Mathf.Lerp(start, 0f, time / _fadeDuration);

                await Task.Yield();
            }

            if (!HasSource()) return;
            _source.volume = 0f;
        }

        private async Task FadeInAsync(CancellationToken ct)
        {
            if (!HasSource()) return;

            if (_fadeDuration <= 0f)
            {
                _source.volume = _audioSettings.VolumeMusic;
                return;
            }

            float target = _audioSettings.VolumeMusic;
            float time = 0f;

            while (time < _fadeDuration)
            {
                ct.ThrowIfCancellationRequested();

                if (!HasSource()) return;
                time += Time.deltaTime;
                _source.volume = Mathf.Lerp(0f, target, time / _fadeDuration);

                await Task.Yield();
            }

            if (!HasSource()) return;
            _source.volume = target;
        }

        private void UpdateMusicVolume(float value)
        {
            if (_source == null)
                return;

            if (_source.isPlaying)
            {
                _source.volume = value;
            }
        }

        private void ShufflePlaylist()
        {
            if (_playlist.Count <= 1)
                return;

            var shuffled = _playlist.OrderBy(_ => _random.Next()).ToList();
            _playlist.Clear();
            _playlist.AddRange(shuffled);
            _currentIndex = -1;
        }

        private bool HasSource()
        {
            return _source != null;
        }

        private void CancelCurrentFlow()
        {
            _cts?.Cancel();
            _cts?.Dispose();
            _cts = null;
        }

        public void Dispose()
        {
            _audioSettings.OnVolumeMusicChanged -= UpdateMusicVolume;
            StopMusic();
        }
    }
}