namespace Chess.Audio
{
    using AudioSystem;
    using Core;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using UnityEngine;
    using Zenject;

    public class GameMusic : ICleanUp
    {
        private CleanupController _cleanupController;
        private IAudioSettings _audioSettings;
        private MusicController _musicController;

        public GameMusic(CleanupController cleanupController, IAudioSettings audioSettings, MusicController musicController)
        {
            _cleanupController = cleanupController;
            _audioSettings = audioSettings;
            _musicController = musicController;

            _cleanupController.Register(this);

            List<string> playlist = new()
            {
                //C.Music.ShieldGenerator,
                C.Music.StellarisEndOfGalaxy,
                C.Music.StellarisInSearchOfLife,
                C.Music.StellarisFasterThanLight,
                C.Music.InitialMusic,
            };

            _musicController.SetPlaylist(playlist);

            if (_audioSettings.VolumeMusic == 0)
            {
                _audioSettings.OnVolumeMusicChanged += HandleVolumeMusicChanged;
            }
            else
            {
                _ = StartMusicFlow();
            }
        }

        private void HandleVolumeMusicChanged(float volume)
        {
            _ = StartMusicFlow();
        }

        private async Task StartMusicFlow()
        {
            _audioSettings.OnVolumeMusicChanged -= HandleVolumeMusicChanged;
            
            await _musicController.PlayByName(C.Music.InitialMusic);

            _musicController.StartPlaylist();
        }


        public void Dispose()
        {
            _audioSettings.OnVolumeMusicChanged -= HandleVolumeMusicChanged;
        }

	}
}