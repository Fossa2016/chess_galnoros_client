namespace NotificationSystem
{

    using UnityEngine;

    public class NotificationPlacementRegistry
    {
        private Transform _current;

        public void Register(Transform placement)
        {
            _current = placement;
        }

        public void Unregister(Transform placement)
        {
            if (_current == placement)
                _current = null;
        }

        public Transform GetPlacement()
        {
            return _current;
        }
    }
}