namespace NotificationSystem.Chess
{
    using UnityEngine;

    public class NotificationPlacementRegistryChess : NotificationPlacementRegistry
    {
        private Transform _currentGameResultPlace;

        public void RegisterGameResultNotificationPlace(Transform placement)
        {
            _currentGameResultPlace = placement;
        }

        public void UnregisterGameResultNotificationPlace(Transform placement)
        {
            if (_currentGameResultPlace == placement)
                _currentGameResultPlace = null;
        }

        public Transform GetPlacementGameResultNotification()
        {
            return _currentGameResultPlace;
        }
    }
}