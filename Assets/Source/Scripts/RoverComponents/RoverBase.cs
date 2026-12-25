using System;
using UnityEngine;

public class RoverBase : MonoBehaviour
{
    [SerializeField] private ResourceUnloadZone _resourceUnloadZone;
    [SerializeField] private BaseMoneySpawner _moneySpawner;

    public event Action<CargoData> ResourceDelivered;

    private void OnEnable()
    {
        _resourceUnloadZone.Unloaded += OnUnloaded;
    }

    private void OnDisable()
    {
        _resourceUnloadZone.Unloaded -= OnUnloaded;
    }

    public void Initialize()
    {
        
    }

    private void OnUnloaded(CargoData cargoData)
    {
        CargoData cargo = cargoData.CreateSnapshot();

        _moneySpawner.Spawn(cargo.TotalValue);
        ResourceDelivered?.Invoke(cargo);
    }
}