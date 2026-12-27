using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class DepositSpawnDispatcher : MonoBehaviour
{
    [SerializeField] private DepositSpawnerLink[] _depositSpawnerLinks;
    [SerializeField] private ResourceSpawnerDispatcher _resourceSpawnerDispatcher;

    private Dictionary<DepositConfig, UniversalSpawner<Deposit>> _spawners;

    public event Action<Vector3> DepositDestroyedAtPoint;

    private void Awake()
    {
        _spawners = _depositSpawnerLinks.ToDictionary(x => x.Config, x => x.Spawner);
    }

    public Deposit Spawn(DepositConfig config, Pose pose)
    {
        Deposit deposit = _spawners[config].Spawn(pose.position);

        deposit.transform.rotation = pose.rotation;
        deposit.Initialize(config, _resourceSpawnerDispatcher);
        deposit.Destroyed += OnDepositDestroyed;

        return deposit;
    }

    public void DespawnAll()
    {
        foreach (var link in _depositSpawnerLinks)
        {
            var spawner = link.Spawner;
            spawner.ForEachActive(ReturnDeposit);
        }
    }

    private void OnDepositDestroyed(Deposit deposit)
    {
        DepositDestroyedAtPoint?.Invoke(deposit.transform.position);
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
