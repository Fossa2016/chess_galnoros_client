namespace Chess.Audio
{
    using AudioSystem;
    using Fossium.Audio;
    using ClassicChess.ChessLogic;
    using Core;
    using Zenject;
    using static ClassicChess.ChessLogic.ChessArbitrator;

    public class GameSounds : ICleanUp, IDoorSounder, IButtonClickSounder, IRoomSounder, ITestSoundVolumeSounder, IPressCustomToggleSounder, IPressNavigationToggleSounder
    {
        private EventBus.InputEvents _inputEvents;
        private EventBus.MatchEvents _matchEvents;
        private SoundController _soundController;
        private CleanupController _cleanupController;

        [Inject]
        public GameSounds(CleanupController cleanupController, SoundController soundController, EventBus.InputEvents inputEvents, EventBus.MatchEvents matchEvents)
        {
            _soundController = soundController;
            _inputEvents = inputEvents;
            _matchEvents = matchEvents;
            _cleanupController = cleanupController;

            _inputEvents.OnMoveWasMade += PlaySoundMoveWasMade;
            _matchEvents.OnEnemyMoveWasMade += PlaySoundMoveWasMade;
            _inputEvents.OnPiecePickedUp += PlaySoundPiecePickedUp;
            _matchEvents.OnMatchFinished += PlaySoundMatchFinished;
            _matchEvents.OnCheck += PlaySoundCheck;

            _cleanupController.Register(this);
        }

        public void PlaySoundPiecePickedUp()
        {
            _soundController.Play(C.Sounds.PiecePickedUp);
        }   

        public void PlayButtonClick()
        {
            _soundController.Play(C.Sounds.ButtonClick, 1f);
        }

        public void PlayDoorOpened()
        {
            _soundController.Play(C.Sounds.DoorOpened);
        }        
        
        public void PlaySoundMoveWasMade()
        {
            _soundController.Play(C.Sounds.PieceMoved);
        }       
        
        public void PlaySoundCheck(PieceColor colour)
        {
            _soundController.Play(C.Sounds.Check);
        }

        public void PlaySoundTestSoundVolume()
        {
            _soundController.Play(C.Sounds.TestSoundVolume);
        }

        public void PlaySoundJoinRoom()
        {
            _soundController.Play(C.Sounds.JoinRoom);
        }  

        public void PlaySoundPressCustomToggle()
        {
            _soundController.Play(C.Sounds.PressToggleCustom);
        }  

        public void PlaySoundPressNavigationToggle()
        {
            _soundController.Play(C.Sounds.PressNavigationToggle, 1f);
        }     
        
        public void PlaySoundMatchFinished(MatchResult result)
        {
            switch (result)
            {
                case MatchResult.Victory:
                    _soundController.Play(C.Sounds.VictoryTheme);
                    break;

                case MatchResult.Defeat:
                    _soundController.Play(C.Sounds.DefeatTheme);
                    break;

                case MatchResult.Draw:
                    _soundController.Play(C.Sounds.DrawTheme);
                    break;

                case MatchResult.UserResigned:
                    _soundController.Play(C.Sounds.DefeatTheme);
                    break;

                case MatchResult.UserRunAway:
                    _soundController.Play(C.Sounds.DefeatTheme);
                    break;

                case MatchResult.EnemyResigned:
                    _soundController.Play(C.Sounds.VictoryTheme);
                    break;

                case MatchResult.EnemyRunAway:
                    _soundController.Play(C.Sounds.VictoryTheme);
                    break;

                case MatchResult.Disconnect:
                    _soundController.Play(C.Sounds.VictoryTheme);
                    break;

                default:
                    Logg.LogWarning("Необработанное окончание матча со стороны Audio");
                    break;
            }
        }     

        public void Dispose()
        {
            _inputEvents.OnMoveWasMade -= PlaySoundMoveWasMade;
            _matchEvents.OnEnemyMoveWasMade -= PlaySoundMoveWasMade;
            _inputEvents.OnPiecePickedUp -= PlaySoundPiecePickedUp;
            _matchEvents.OnMatchFinished -= PlaySoundMatchFinished;
            _matchEvents.OnCheck -= PlaySoundCheck;
        }
    }
}