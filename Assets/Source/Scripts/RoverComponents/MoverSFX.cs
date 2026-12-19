using System;
using System.Collections;
using UnityEngine;

public class MoverSFX : MonoBehaviour
{
    [SerializeField] private PlayerMover _playerMover;
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioSource _startMoving;
    [SerializeField] private float _fadeTime = 0.5f;
    [SerializeField] private float _maxVolume = 0.8f;

    private bool _wasMoving;

    private Coroutine VolumeCoroutine;
    private Action _stopSFX;

    private void Awake()
    {
        _stopSFX = _audioSource.Stop;
        _startMoving.volume = _maxVolume;
    }

    private void Update()
    {
        bool isMoving = _playerMover.Speed > 0f;

        if (isMoving == _wasMoving)
            return;

        _wasMoving = isMoving;

        if (VolumeCoroutine != null)
        {
            StopCoroutine(VolumeCoroutine);
            VolumeCoroutine = null;
        }

        if (isMoving)
        {
            _startMoving.Play();
            PlayMovementLoop();
        }
        else
        {
            VolumeCoroutine = StartCoroutine(FadeVolume(_audioSource.volume, 0f, _stopSFX));
        }
    }

    private void OnEnable()
    {
        _wasMoving = _playerMover.Speed > 0f;

        if (_wasMoving)
            PlayMovementLoop();
    }

    private void OnDisable()
    {
        if (VolumeCoroutine != null)
        {
            StopCoroutine(VolumeCoroutine);
            VolumeCoroutine = null;
        }

        _audioSource.Stop();
        _startMoving.Stop();
    }

    private void PlayMovementLoop()
    {
        if (_audioSource.isPlaying == false)
        {
            _audioSource.volume = 0f;
            _audioSource.Play();
        }

        VolumeCoroutine = StartCoroutine(
            FadeVolume(_audioSource.volume, _maxVolume, null));
    }

    private IEnumerator FadeVolume(float startVolume, float targetVolume, Action action)
    {
        _audioSource.volume = startVolume;

        float elapsed = 0f;

        while (elapsed < _fadeTime)
        {
            elapsed += Time.unscaledDeltaTime;

            _audioSource.volume = Mathf.Lerp(startVolume, targetVolume, elapsed / _fadeTime);

            yield return null;
        }

        action?.Invoke();

        _audioSource.volume = targetVolume;
    }
}