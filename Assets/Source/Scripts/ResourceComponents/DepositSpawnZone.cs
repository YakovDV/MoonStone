using UnityEngine;

public class DepositSpawnZone : MonoBehaviour
{
    [SerializeField] private int _depositCount;
    [SerializeField] private DepositConfig _depositConfig;

    private DepositSpawnDispatcher _spawnDispatcher;

    public void Initialize(DepositSpawnDispatcher spawnerDispatcher)
    {
        _spawnDispatcher = spawnerDispatcher;
    }

    public void SpawnDeposits()
    {
        for (int i = 0; i < _depositCount; i++)
            _spawnDispatcher.Spawn(_depositConfig, transform);
    }
}