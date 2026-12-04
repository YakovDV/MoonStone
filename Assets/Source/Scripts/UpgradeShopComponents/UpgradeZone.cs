using UnityEngine;
using Zenject;

[RequireComponent(typeof(Collider))]
public class UpgradeZone : MonoBehaviour
{
    [Inject] private UpgradeShop _upgradeShop;

    private Collider _collider;

    private void Awake()
    {
        _collider = GetComponent<Collider>();
        _collider.isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out Rover rover))
            _upgradeShop.Open(rover);
    }

    private void OnTriggerExit(Collider other)
    {
        Rover rover = other.GetComponentInParent<Rover>();

        if (rover == null)
        {
            return;
        }

        _upgradeShop.Close();
    }
}
