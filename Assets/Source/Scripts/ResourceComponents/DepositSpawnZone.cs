using UnityEngine;

public class DepositSpawnZone : MonoBehaviour
{
    [SerializeField] private Transform _zone;
    [SerializeField] private int _depositCount;
    [SerializeField] private DepositConfig _depositConfig;

    private DepositSpawnDispatcher _spawnDispatcher;

    public Transform Zone => _zone;
    public int DepositCount => _depositCount;
    public DepositConfig DepositConfig => _depositConfig;

    public void Initialize(DepositSpawnDispatcher spawnerDispatcher)
    {
        _spawnDispatcher = spawnerDispatcher;
    }

    public void SpawnDeposits()
    {
        for (int i = 0; i < _depositCount; i++)
            SpawnDeposit(_depositConfig);
    }

    private void SpawnDeposit(DepositConfig config)
    {
        _spawnDispatcher.Spawn(config, transform);
    }
}