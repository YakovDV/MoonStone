using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class LevelPopulation : MonoBehaviour
{
    [SerializeField] private ResourceSpawnerDispatcher _resourceSpawnerDispatcher;
    [SerializeField] private DepositSpawnDispatcher _depositSpawnDispatcher;

    [Inject] List<ResourceScatterZone> _resourceScatterZones;

    public void Initialize()
    {
        foreach (ResourceScatterZone zone in _resourceScatterZones)
            zone.Initialize(_resourceSpawnerDispatcher);
    }

    public void SpawnInitial()
    {
        foreach(ResourceScatterZone zone in _resourceScatterZones)
            zone.SpawnResources();

        _depositSpawnDispatcher.SpawnInitial();
    }

    public void DespawnAll()
    {
        foreach (ResourceScatterZone zone in _resourceScatterZones)
            zone.Clear();

        _depositSpawnDispatcher.DespawnAll();
        _resourceSpawnerDispatcher.ReturnAllResources();
    }
}