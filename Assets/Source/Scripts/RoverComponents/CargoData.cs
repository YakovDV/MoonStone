using System.Collections.Generic;

public class CargoData
{
    private readonly List<ResourceType> _resourceTypes = new();

    public int TotalValue { get; private set; }
    public float TotalMass { get; private set; }
    public bool IsEmpty => _resourceTypes.Count == 0;

    public CargoData CreateSnapshot()
    {
        var snapshot = new CargoData
        {
            TotalValue = TotalValue,
            TotalMass = TotalMass
        };
        snapshot._resourceTypes.AddRange(_resourceTypes);

        return snapshot;
    }

    public bool Contains(ResourceType type)
    {
        return _resourceTypes.Contains(type);
    }

    public void Add(ResourceConfig config)
    {
        int value = config.Value;
        float mass = config.Mass;
        ResourceType resourceType = config.Type;

        if (value < 0)
            return;

        if (mass < 0)
            return;

        TotalValue += value;
        TotalMass += mass;

        if (_resourceTypes.Contains(resourceType) == false)
            _resourceTypes.Add(resourceType);
    }

    public void Clear()
    {
        TotalValue = 0;
        TotalMass = 0;
        _resourceTypes.Clear();
    }
}