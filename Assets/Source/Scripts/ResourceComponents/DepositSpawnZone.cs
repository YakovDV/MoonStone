using UnityEngine;

public class DepositSpawnZone : MonoBehaviour
{
    [SerializeField] private int _depositCount;
    [SerializeField] private DepositConfig _depositConfig;

    private DepositSpawnDispatcher _spawnDispatcher;

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;

        if (TryGetComponent(out BoxCollider collider))
        {
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.DrawWireCube(collider.center, collider.size);
        }

        Gizmos.matrix = Matrix4x4.identity;
    }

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