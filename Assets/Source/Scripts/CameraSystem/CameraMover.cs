using System.Collections;
using UnityEngine;
using Zenject;

public class CameraMover : MonoBehaviour
{
    [Inject] private Rover _rover;
    [SerializeField] private Camera _camera;
    [SerializeField] private bool _interpolateFollow = true;

    [SerializeField] private Vector3 _cameraOffset;
    [SerializeField] private Vector3 _cameraAngle;

    [SerializeField] private Vector3 _alternativeOffset;
    [SerializeField] private Vector3 _alternativeAngle;

    [SerializeField] private float _changePositionDiration = 2;

    [SerializeField] private float _shakeFrequency = 25f;

    private Vector3 _currentOffset;

    private Vector3 _previousFixedPosition;
    private Vector3 _currentFixedPosition;
    private bool _hasFixedPosition;

    private float _shakeTimer;
    private float _shakeDuration;
    private float _shakeMagnitude;
    private float _noiseSeed;

    private Coroutine _changePositionCoroutine;

    private void OnEnable()
    {
        ResetCamera();
    }

    private void FixedUpdate()
    {
        Vector3 position = _rover.transform.position;
        _previousFixedPosition = _hasFixedPosition ? _currentFixedPosition : position;
        _currentFixedPosition = position;
        _hasFixedPosition = true;
    }

    private void LateUpdate()
    {
        Vector3 shakeOffset = CalculateShakeOffset();

        _camera.transform.position = GetFollowPosition() + _currentOffset + shakeOffset;
    }

    public void Shake(float duration, float magnitude)
    {
        if (_shakeTimer > 0f && magnitude < GetCurrentMagnitude())
            return;

        _shakeDuration = duration;
        _shakeTimer = duration;
        _shakeMagnitude = magnitude;
        _noiseSeed = Random.Range(0f, 100f);
    }

    public void StopShake()
    {
        _shakeTimer = 0f;
        _shakeMagnitude = 0f;
    }

    public void ChangePositionSmooth(CameraPositionType cameraPositionType)
    {
        if (_changePositionCoroutine != null)
        {
            StopCoroutine(_changePositionCoroutine);
            _changePositionCoroutine = null;
        }

        switch (cameraPositionType)
        {
            case CameraPositionType.NormalPosition:
                _changePositionCoroutine = StartCoroutine(MoveCamera(_cameraOffset, _cameraAngle));
                break;
            case CameraPositionType.AlternativePosition:
                _changePositionCoroutine = StartCoroutine(MoveCamera(_alternativeOffset, _alternativeAngle));
                break;
        }
    }

    public void ResetCamera()
    {
        StopShake();

        if (_changePositionCoroutine != null)
        {
            StopCoroutine(_changePositionCoroutine);
            _changePositionCoroutine = null;
        }

        _currentOffset = _cameraOffset;
        _camera.transform.rotation = Quaternion.Euler(_cameraAngle);
    }

    private Vector3 GetFollowPosition()
    {
        Vector3 position = _rover.transform.position;

        if (_hasFixedPosition == false || position != _currentFixedPosition)
        {
            _previousFixedPosition = position;
            _currentFixedPosition = position;
            _hasFixedPosition = true;
            return position;
        }

        if (_interpolateFollow == false)
            return position;

        float t = (float)(Time.timeAsDouble - Time.fixedTimeAsDouble) / Time.fixedDeltaTime;

        return Vector3.Lerp(_previousFixedPosition, _currentFixedPosition, t);
    }

    private IEnumerator MoveCamera(Vector3 targetPositionOffset, Vector3 targetRotation)
    {
        float elapsed = 0f;

        Vector3 startOffset = _currentOffset;
        Vector3 startRotation = _camera.transform.rotation.eulerAngles;

        while (elapsed < _changePositionDiration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / _changePositionDiration);
            t = Mathf.SmoothStep(0f, 1f, t);

            _currentOffset = Vector3.Lerp(startOffset, targetPositionOffset, t);
            Vector3 rotation = Vector3.Lerp(startRotation, targetRotation, t);

            _camera.transform.rotation = Quaternion.Euler(rotation);

            yield return null;
        }

        _currentOffset = targetPositionOffset;
        _camera.transform.rotation = Quaternion.Euler(targetRotation);
    }

    private Vector3 CalculateShakeOffset()
    {
        if (_shakeTimer <= 0f)
            return Vector3.zero;

        float currentMagnitude = GetCurrentMagnitude();
        float time = Time.time * _shakeFrequency;

        float x = Mathf.PerlinNoise(_noiseSeed, time) * 2f - 1f;
        float y = Mathf.PerlinNoise(_noiseSeed + 1f, time) * 2f - 1f;

        _shakeTimer -= Time.deltaTime;

        return (_camera.transform.right * x +
                _camera.transform.up * y) * currentMagnitude;
    }

    private float GetCurrentMagnitude()
    {
        if (_shakeDuration <= 0f)
            return 0f;

        float progress = Mathf.Clamp01(_shakeTimer / _shakeDuration);

        return _shakeMagnitude * (progress * progress);
    }
}

public enum CameraPositionType
{
    NormalPosition,
    AlternativePosition
}