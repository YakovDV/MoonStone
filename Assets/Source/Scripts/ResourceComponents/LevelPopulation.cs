using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class LevelPopulation : MonoBehaviour
{
    [SerializeField] private ResourceSpawnerDispatcher _resourceSpawnerDispatcher;
    [SerializeField] private DepositSpawnDispatcher _depositSpawnDispatcher;

    [Inject] List<ResourceScatterZone> _resourceScatterZones;
    [Inject] List<DepositSpawnZone> _depositSpawnZones;

    public void Initialize()
    {
        foreach (ResourceScatterZone zone in _resourceScatterZones)
            zone.Initialize(_resourceSpawnerDispatcher);

        foreach(DepositSpawnZone zone in _depositSpawnZones)
            zone.Initialize(_depositSpawnDispatcher);
    }

    public void SpawnInitial()
    {
        foreach(ResourceScatterZone zone in _resourceScatterZones)
            zone.SpawnResources();

        foreach (DepositSpawnZone zone in _depositSpawnZones)
            zone.SpawnDeposits();
    }

    public void DespawnAll()
    {
        foreach (ResourceScatterZone zone in _resourceScatterZones)
            zone.Clear();

        _depositSpawnDispatcher.DespawnAll();
        _resourceSpawnerDispatcher.ReturnAllResources();
    }
}