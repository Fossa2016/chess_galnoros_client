namespace CameraMovementSystem
{
    using System.Collections;
    using System.Collections.Generic;
    using UnityEngine;
    using Zenject;
    using static CameraEventsManager;

    public class CameraEventArea : MonoBehaviour
    {
        [SerializeField] private EVENT_TYPE _event;

        private CameraEventsManager _cameraEventsManager;

        [Inject]
        public void Construct(CameraEventsManager cameraEventsManager)
        {
            _cameraEventsManager = cameraEventsManager;
        }

        private void OnTriggerEnter(Collider other)
        {
            _cameraEventsManager.ProcessEventFunction(_event);
        }
    }
}