using UnityEngine;
using Zenject;

public class DepositEffector : MonoBehaviour
{
    [Inject] private CameraMover _cameraMover;

    [SerializeField] private DepositSpawnDispatcher _dispatcher;
    [SerializeField] private ParticleEffectPlayer _particleEffectPlayer;

    [Header("Audio effect")]
    [SerializeField] private SpatialSFXPlayer _spatialSFXPlayer;
    [SerializeField] private SFXID sfxID;
    [SerializeField] private SFXSettings _sfxSettings;

    [Header("Camera Shake")]
    [SerializeField] private float _cameraShakeDuration = 0.15f;
    [SerializeField] private float _cameraShakeMagnitude = 0.15f;

    private void OnEnable()
    {
        _dispatcher.DepositDestroyedAtPoint += OnDepositDestroyedAtPoint;
    }

    private void OnDisable()
    {
        _dispatcher.DepositDestroyedAtPoint -= OnDepositDestroyedAtPoint;
    }

    private void OnDepositDestroyedAtPoint(Vector3 effectPosition)
    {
        _particleEffectPlayer.PlayEffectAtPoint(effectPosition);
        _spatialSFXPlayer.PlayEffectAtPoint(effectPosition, sfxID, _sfxSettings);

        _cameraMover.Shake(_cameraShakeDuration, _cameraShakeMagnitude);
    }
}