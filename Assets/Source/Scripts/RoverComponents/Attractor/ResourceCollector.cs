using System;
using UnityEngine;

public class ResourceCollector : MonoBehaviour
{
    [SerializeField] private int _maxResourceTier = 0;
    [SerializeField] private ResourceStorage _resourceStorage;

    public int MaxResourceTier => _maxResourceTier;

    public event Action<ResourceConfig, RejectionReason> CollectionRejected;
    public event Action<ResourceConfig> ResourceCollected;

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out Resource resource) == false)
            return;

        if (TryCollect(resource))
            return;

        if (other.TryGetComponent(out IAttractable attractable))
            attractable.ResetTarget();
    }

    public void SetMaxResourceTier(int tier)
    {
        _maxResourceTier = tier;
    }

    public bool CanCollect(ResourceConfig resourceConfig)
    {
        if (_resourceStorage.CanAccept(resourceConfig) == false)
        {
            CollectionRejected?.Invoke(resourceConfig, RejectionReason.NotEnoughContaner);
            return false;
        }

        if (resourceConfig.Tier > _maxResourceTier)
        {
            CollectionRejected?.Invoke(resourceConfig, RejectionReason.WeakAttractor);
            return false;
        }

        return true;
    }

    public bool TryCollect(Resource resource)
    {
        if (CanCollect(resource.Config) == false)
            return false;

        if (_resourceStorage.TryAdd(resource.Config) == false)
        {
            CollectionRejected?.Invoke(resource.Config, RejectionReason.NotEnoughContaner);
            return false;
        }

        ResourceCollected?.Invoke(resource.Config);

        resource.Consume();

        return true;
    }
}

public enum RejectionReason
{
    WeakAttractor = 0,
    NotEnoughContaner = 1,
}