namespace CameraMovementSystem
{
    using LightSystem;
    using System.Collections;
    using System.Collections.Generic;
    using System.Threading;
    using UnityEngine;
    using Zenject;

    public class CameraEventsManagerMainMenu : CameraEventsManager
    {
        [SerializeField] private DoubleDoor _classicDoor;
        [SerializeField] private LightEmitter _doorLight;
        [SerializeField] private float _timeDoorLightRising = 0.5f;
        [SerializeField] private float _timeFadingEnv = 0.5f;
        [SerializeField] private EnvironmentState _fullOffEnv;

        [Inject] SceneEnvironmentController _envController;

        private CancellationTokenSource _cts = new(); 

        public override void ProcessEventFunction(EVENT_TYPE type)
        {
            switch (type)
            {
                case EVENT_TYPE.ClassicChessDoorOpen:
                    OpenClassicChessDoor();
                    break;

                case EVENT_TYPE.FadeAllEnvironmentBeforeRoomScene:
                    FadeAllEnvironment();
                    break;
            }
        }

        private void OpenClassicChessDoor()
        {
            _classicDoor.Open();

            CancellationToken token = _cts.Token;

            _ = _doorLight.RiseAsync(_timeDoorLightRising, token);
        }

        private void FadeAllEnvironment()
        {
            _ = _envController.FadeLightsAndSkyboxAsync(_timeFadingEnv, _fullOffEnv);
        }

        private void OnDestroy()
        {
            _cts.Cancel();
            _cts.Dispose();
        }
    }
}