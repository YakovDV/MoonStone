using Unity.VisualScripting.FullSerializer;
using UnityEngine;

public class ResourceCollector : MonoBehaviour
{
    [SerializeField] private int _maxResourceTier = 0;
    [SerializeField] private ResourceStorage _resourceStorage;

    public int MaxResourceTier => _maxResourceTier;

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
            return false;

        if (resourceConfig.Tier > _maxResourceTier)
            return false;

        return true;
    }

    public bool TryCollect(Resource resource)
    {
        if (CanCollect(resource.Config) == false)
            return false;

        if (_resourceStorage.TryAdd(resource.Config) == false)
            return false;

        resource.Consume();

        return true;
    }
}