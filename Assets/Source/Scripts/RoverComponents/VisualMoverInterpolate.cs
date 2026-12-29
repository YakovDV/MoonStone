using UnityEngine;

public class VisualMoverInterpolate : MonoBehaviour
{
    [SerializeField] private Transform _target;

    private Vector3 _previousFixedPosition;
    private Vector3 _currentFixedPosition;
    private bool _hasFixedPosition;

    private void FixedUpdate()
    {
        Vector3 position = _target.position;
        _previousFixedPosition = _hasFixedPosition ? _currentFixedPosition : position;
        _currentFixedPosition = position;
        _hasFixedPosition = true;
    }

    private void Update()
    {
        transform.position = GetFollowPosition();
    }

    private Vector3 GetFollowPosition()
    {
        Vector3 position = _target.position;

        if (_hasFixedPosition == false || position != _currentFixedPosition)
        {
            _previousFixedPosition = position;
            _currentFixedPosition = position;
            _hasFixedPosition = true;
            return position;
        }

        float t = (float)(Time.timeAsDouble - Time.fixedTimeAsDouble) / Time.fixedDeltaTime;

        return Vector3.Lerp(_previousFixedPosition, _currentFixedPosition, t);
    }
}