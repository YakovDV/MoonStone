using System;
using UnityEngine;

public class ResourceStorage : MonoBehaviour, IStorage
{
    [SerializeField] private float _baseCapacity = 100f;
    private float _maxCapacity = 100f;

    private CargoData _cargoData = new();

    public float BaseCapacity => _baseCapacity;
    public float MaxCapacity => _maxCapacity;
    public float CurrentResourcesMass => _cargoData.TotalMass;
    public int CurrentResourcesValue => _cargoData.TotalValue;

    public event Action<float> MassChanged;
    public event Action<int> ValueChanged;

    private void Awake()
    {
        _maxCapacity = _baseCapacity;
    }

    public CargoData GetCargoSnapshot()
    {
        return _cargoData.CreateSnapshot();
    }

    public bool CanAccept(ResourceConfig config)
    {
        if (config.Value < 0 || config.Mass < 0)
            return false;

        return _cargoData.TotalMass + config.Mass <= _maxCapacity;
    }

    public bool TryAdd(ResourceConfig config)
    {
        if (CanAccept(config) == false)
        {
            return false;
        }

        AddResource(config);

        return true;
    }

    public void Clear()
    {
        _cargoData.Clear();

        MassChanged?.Invoke(_cargoData.TotalMass);
        ValueChanged?.Invoke(_cargoData.TotalValue);
    }

    public void SetMaxCapacity(float capacity)
    {
        _maxCapacity = capacity;

        MassChanged?.Invoke(_cargoData.TotalMass);
    }

    private void AddResource(ResourceConfig config)
    {
        _cargoData.Add(config);

        MassChanged?.Invoke(_cargoData.TotalMass);
        ValueChanged?.Invoke(_cargoData.TotalValue);
    }
}
