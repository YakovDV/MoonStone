using System.Collections.Generic;
using UnityEngine;

public class ResourceScatterZone : MonoBehaviour
{
    [SerializeField] private ResourceDrop[] _resourceDrops;
    [SerializeField] private bool _renewable = false;
    [SerializeField, Min(0.1f)] private float _respawnInterval = 3f;
    [SerializeField] private Color _gizmosColor = Color.gray;

    private ResourceSpawnerDispatcher _resourceSpawnerDispatcher;

    private Dictionary<Resource, ResourceConfig> _activeResources;
    private Queue<ResourceConfig> _pendingResources;
    private System.Action<Resource> _consumedHandler;

    private float _respawnTimer;

    private void Update()
    {
        _respawnTimer += Time.deltaTime;

        if (_respawnTimer < _respawnInterval)
            return;

        _respawnTimer = 0f;

        SpawnResource(_pendingResources.Dequeue());

        if (_pendingResources.Count == 0)
            enabled = false;
    }

    private void OnDestroy()
    {
        Clear();
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = _gizmosColor;

        if (TryGetComponent(out BoxCollider collider))
        {
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.DrawWireCube(collider.center, collider.size);
        }

        Gizmos.matrix = Matrix4x4.identity;
    }

    public void Initialize(ResourceSpawnerDispatcher spawnerDispatcher)
    {
        _resourceSpawnerDispatcher = spawnerDispatcher;

        enabled = false;

        if (_renewable == false)
            return;

        int maxCapacity = 0;

        foreach (ResourceDrop drop in _resourceDrops)
            maxCapacity += drop.MaxAmount;

        _activeResources = new(maxCapacity);
        _pendingResources = new(maxCapacity);
        _consumedHandler = OnResourceConsumed;
    }

    public void SpawnResources()
    {
        foreach (ResourceDrop drop in _resourceDrops)
        {
            if (Random.value > drop.Chance)
                continue;

            int amount = Random.Range(drop.MinAmount, drop.MaxAmount + 1);

            for (int i = 0; i < amount; i++)
            {
                SpawnResource(drop.Resource);
            }
        }
    }

    public void Clear()
    {
        enabled = false;
        _respawnTimer = 0f;

        if (_activeResources == null)
            return;

        foreach (var pair in _activeResources)
            pair.Key.ResourceConsumed -= _consumedHandler;

        _activeResources.Clear();
        _pendingResources.Clear();
    }

    private void SpawnResource(ResourceConfig config)
    {
        Resource resource = _resourceSpawnerDispatcher.Spawn(config, transform, ResourceSpawnType.Scatter);

        if (_renewable == false)
            return;

        _activeResources.Add(resource, config);
        resource.ResourceConsumed += _consumedHandler;
    }

    private void OnResourceConsumed(Resource resource)
    {
        if (_activeResources.TryGetValue(resource, out ResourceConfig config) == false)
            return;

        resource.ResourceConsumed -= _consumedHandler;

        _activeResources.Remove(resource);
        _pendingResources.Enqueue(config);

        if (enabled == false)
            enabled = true;
    }
}
