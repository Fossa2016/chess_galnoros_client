namespace Chess
{
    using UnityEngine;

    public class RemoteDragFollower : MonoBehaviour
    {
        private Vector3 _targetPosition;
        private float _speed = 15f;

        public void StartDrag(Vector3 startPos)
        {
            _targetPosition = startPos;
        }

        public void UpdateTarget(Vector3 newTarget)
        {
            _targetPosition = newTarget;
        }

        public void StopDrag(Vector3 returnPos)
        {
            _targetPosition = returnPos;
        }

        private void Update()
        {
            transform.position = Vector3.Lerp(
                transform.position,
                _targetPosition,
                Time.deltaTime * _speed
            );
        }
    }
}