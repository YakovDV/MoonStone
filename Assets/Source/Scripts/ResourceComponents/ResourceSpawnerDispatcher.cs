using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Zenject;

public sealed class ResourceSpawnerDispatcher : MonoBehaviour
{
    [Inject] private SpatialSFXPlayer _spatialSFXPlayer;
    [SerializeField] private ResourceSpawnerLink[] _resourceSpawnerLinks;

    [Header("Fragment Spawn")]
    [SerializeField, Min(0f)] private float _fragmentHeightOffset = 1.5f;
    [SerializeField] private float _explosionForce = 20f;
    [SerializeField] private float _explosionRadius = 10f;

    [Header("Spawn Area")]
    [SerializeField] private float _spawnZoneSizeModificator = 0.8f;

    [Header("Ground Detection")]
    [SerializeField] private LayerMask _groundMask;
    [SerializeField] private float _raycastHeight = 20f;
    [SerializeField, Min(0f)] private float _groundClearance = 0.2f;

    private Dictionary<ResourceConfig, UniversalSpawner<Resource>> _spawners;

    private void Awake()
    {
        _spawners = _resourceSpawnerLinks.ToDictionary(x => x.Config, x => x.Spawner);
    }

    public Resource Spawn(ResourceConfig config, Transform spawnZone, ResourceSpawnType spawnType)
    {
        var spawner = _spawners[config];

        Vector3 spawnPoint = CalculateSpawnPoint(spawnZone);

        Resource resource = spawner.Spawn(spawnPoint);

        float offset = resource.GroundOffset + _groundClearance;

        bool isScatter = spawnType == ResourceSpawnType.Scatter;

        if (isScatter == false)
            offset += _fragmentHeightOffset;

        resource.transform.position = spawnPoint + Vector3.up * offset;

        resource.Initialize(config, isScatter);

        if (resource.TryGetComponent(out ResourceEffector effector))
        {
            effector.Initialize(_spatialSFXPlayer);
        }

        resource.ResourceConsumed += ReturnResource;

        if (isScatter == false && resource.TryGetComponent(out Rigidbody rigidbody))
        {
            rigidbody.AddExplosionForce(_explosionForce, spawnZone.position, _explosionRadius);
        }

        return resource;
    }

    public void ReturnAllResources()
    {
        foreach (var link in _resourceSpawnerLinks)
        {
            var spawner = link.Spawner;
            spawner.ForEachActive(ReturnResource);
        }
    }

    private Vector3 CalculateSpawnPoint(Transform spawnZone)
    {
        Vector3 point = new(Random.Range(-_spawnZoneSizeModificator, _spawnZoneSizeModificator), 0f, Random.Range(-_spawnZoneSizeModificator, _spawnZoneSizeModificator));

        point = spawnZone.TransformPoint(point);

        Vector3 origin = point + Vector3.up * _raycastHeight;

        if (Physics.Raycast(origin, Vector3.down, out RaycastHit hit, _raycastHeight * 2f, _groundMask, QueryTriggerInteraction.Ignore))
        {
            point = hit.point;
        }

        return point;
    }

    private void ReturnResource(Resource resource)
    {
        resource.ResourceConsumed -= ReturnResource;

        ResourceConfig config = resource.Config;
        resource.ResetState();

        _spawners[config].Despawn(resource);
    }
}

public enum ResourceSpawnType
{
    Scatter,
    Fragment
}