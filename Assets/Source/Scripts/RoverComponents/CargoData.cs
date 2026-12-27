using System.Collections.Generic;

public class CargoData
{
    private readonly Dictionary<ResourceType, int> _resourceCounts = new();

    public int TotalValue { get; private set; }
    public float TotalMass { get; private set; }

    public bool IsEmpty => _resourceCounts.Count == 0;

    public IReadOnlyDictionary<ResourceType, int> ResourceCounts => _resourceCounts;

    public CargoData CreateSnapshot()
    {
        CargoData snapshot = new()
        {
            TotalValue = TotalValue,
            TotalMass = TotalMass
        };

        foreach (var pair in _resourceCounts)
            snapshot._resourceCounts.Add(pair.Key, pair.Value);

        return snapshot;
    }

    public int GetResourceCount(ResourceType type)
    {
        return _resourceCounts.TryGetValue(type, out int count) ? count : 0;
    }

    public bool Contains(ResourceType type)
    {
        return _resourceCounts.ContainsKey(type);
    }

    public void Add(ResourceConfig config)
    {
        if (config.Value < 0 || config.Mass < 0)
            return;

        TotalValue += config.Value;
        TotalMass += config.Mass;

        _resourceCounts[config.Type] = GetResourceCount(config.Type) + 1;
    }

    public void Clear()
    {
        TotalValue = 0;
        TotalMass = 0;

        _resourceCounts.Clear();
    }
}
