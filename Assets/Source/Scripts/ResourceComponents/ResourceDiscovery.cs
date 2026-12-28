using System;
using Zenject;
using System.Collections.Generic;
using UnityEngine;

public class ResourceDiscovery : IInitializable, IDisposable
{
    [Inject] private ResourceCollector _collector;
    [Inject] private SaveService _saveService;
    private readonly Queue<ResourceConfig> _discoveredResources = new();

    public ResourceConfig CurrentResource => _discoveredResources.Peek();
    public bool HasPendingDiscoveries => _discoveredResources.Count > 0;

    public event Action ResourceDiscovered;

    public void Initialize()
    {
        _collector.ResourceCollected += OnResourceCollected;
    }

    public void Dispose()
    {
        _collector.ResourceCollected -= OnResourceCollected;
    }

    public void ConfirmDiscovery()
    {
        _discoveredResources.Dequeue();
    }

    private void OnResourceCollected(ResourceConfig config)
    {
        if (_saveService.GameData.ResourceDiscoveryData.TryDiscover(config.Type))
        {
            _saveService.Save();
            _discoveredResources.Enqueue(config);
            ResourceDiscovered?.Invoke();
        }
    }
}

[Serializable]
public class ResourceDiscoveryData
{
    [SerializeField] private List<ResourceType> _resourceTypes = new();

    public bool TryDiscover(ResourceType resourceType)
    {
        if (_resourceTypes.Contains(resourceType))
            return false;

        _resourceTypes.Add(resourceType);
        return true;
    }
}