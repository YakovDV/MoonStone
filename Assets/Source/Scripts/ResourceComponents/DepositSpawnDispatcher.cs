using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Zenject;

public class DepositSpawnDispatcher : MonoBehaviour
{
    [Inject] private List<DepositSpawnZone> _spawnZones;
    [SerializeField] private DepositSpawnerLink[] _depositSpawnerLinks;
    [SerializeField] private ResourceSpawnerDispatcher _resourceSpawnerDispatcher;
    [SerializeField] private float _spawnZoneSizeModificator = 0.8f;

    private Dictionary<DepositConfig, UniversalSpawner<Deposit>> _spawners;

    public event Action<Vector3> DepositDestroyedAtPoint;

    private void Awake()
    {
        _spawners = _depositSpawnerLinks.ToDictionary(x => x.Config, x => x.Spawner);
    }

    public Deposit Spawn(DepositConfig config, Transform spawnZone)
    {
        var spawner = _spawners[config];

        Vector3 spawnPoint = CalculateSpawnPoint(spawnZone);

        Deposit deposit = spawner.Spawn(spawnPoint);
        deposit.Initialize(config, _resourceSpawnerDispatcher);

        deposit.Destroyed += ReturnDeposit;

        return deposit;
    }

    public void DespawnAll()
    {
        foreach (var link in _depositSpawnerLinks)
        {
            var spawner = link.Spawner;
            spawner.ForEachActive(deposit => ReturnDeposit(deposit));
        }
    }

    private Vector3 CalculateSpawnPoint(Transform spawnZone)
    {
        Vector3 point = new(UnityEngine.Random.Range(-_spawnZoneSizeModificator, _spawnZoneSizeModificator), 0f, UnityEngine.Random.Range(-_spawnZoneSizeModificator, _spawnZoneSizeModificator));

        return spawnZone.TransformPoint(point);
    }

    public void OnDepositDestroyed(Deposit deposit)
    {
        DepositDestroyedAtPoint.Invoke(deposit.transform.position);
        ReturnDeposit(deposit);
    }

    private void ReturnDeposit(Deposit deposit)
    {
        deposit.Destroyed -= OnDepositDestroyed;

        DepositConfig config = deposit.Config;

        deposit.ResetState();

        _spawners[config].Despawn(deposit);
    }
}
