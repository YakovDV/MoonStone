using UnityEngine;
using Zenject;

[RequireComponent(typeof(Collider))]
public class UpgradeZone : MonoBehaviour
{
    [Inject] private UpgradeShop _upgradeShop;

    [SerializeField] private float _minUnlockDistance = 4f;

    private Collider _collider;
    private Collider _roverCollider;

    private void Awake()
    {
        _collider = GetComponent<Collider>();
        _collider.isTrigger = true;
    }

    private void FixedUpdate()
    {
        if (_roverCollider == null)
            return;

        Vector3 roverCenter = _roverCollider.bounds.center;
        roverCenter.y = _collider.bounds.center.y;

        Vector3 shopPoint = _collider.ClosestPoint(roverCenter);
        Vector3 offset = roverCenter - shopPoint;

        if (offset.sqrMagnitude > _minUnlockDistance * _minUnlockDistance)
            _roverCollider = null;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (_roverCollider != null)
            return;

        if (other.TryGetComponent(out Rover rover))
        {
            _roverCollider = other;
            _upgradeShop.Open(rover);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other == _roverCollider)
            _upgradeShop.Close();
    }
}