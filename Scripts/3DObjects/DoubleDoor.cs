using UnityEngine;
using Zenject;

public class DoubleDoor : MonoBehaviour
{
    [SerializeField] private HingeJoint _jointLeftSash;
    [SerializeField] private HingeJoint _jointRightSash;
    [SerializeField] private float _soundAtAngle = 45f;

    [Inject] private IDoorSounder _doorSounder;

    private bool _played;
    private float _startAngle;

    public void Open()
    {
        _played = false;
        _startAngle = _jointLeftSash.angle;

        var spring = _jointLeftSash.spring;
        spring.targetPosition = 90f;
        _jointLeftSash.spring = spring;

        spring = _jointRightSash.spring;
        spring.targetPosition = -90f;
        _jointRightSash.spring = spring;
    }

    public void Close()
    {
        var spring = _jointLeftSash.spring;
        spring.targetPosition = 0f;
        _jointLeftSash.spring = spring;

        spring = _jointRightSash.spring;
        spring.targetPosition = 0f;
        _jointRightSash.spring = spring;
    }

    private void Update()
    {
        if (_played) return;

        float traveled = Mathf.Abs(_jointLeftSash.angle - _startAngle);

        if (traveled >= _soundAtAngle)
        {
            _played = true;
            //_doorSounder.PlayDoorOpened();
        }
    }
}