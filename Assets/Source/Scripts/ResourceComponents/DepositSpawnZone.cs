using UnityEngine;
using Random = System.Random;

[RequireComponent(typeof(BoxCollider))]
public class DepositSpawnZone : MonoBehaviour
{
    [SerializeField] private Deposit _depositPrefab;
    [SerializeField] private DepositSpawnMode _spawnMode;
    [SerializeField, Min(0)] private int _depositCount = 1;
    [SerializeField] private bool _useSeed;
    [SerializeField] private int _seed;

#if UNITY_EDITOR
    [Header("Preview")]
    [SerializeField] private bool _showPreview = true;
    [SerializeField] private Color _gizmosColor;
#endif

    private BoxCollider _area;
    private DepositSpawnDispatcher _spawnDispatcher;

    private bool IsSingle => _spawnMode == DepositSpawnMode.Single;
    private int Count => IsSingle ? 1 : _depositCount;

    private void Awake()
    {
        _area = GetComponent<BoxCollider>();
    }

    public void Initialize(DepositSpawnDispatcher spawnerDispatcher)
    {
        _spawnDispatcher = spawnerDispatcher;
    }

    public void SpawnDeposits()
    {
        if (_depositPrefab == null || _depositPrefab.Config == null || _depositPrefab.TryGetComponent(out BoxCollider support) == false)
        {
            Debug.LogError($"{name}: assign a deposit prefab with Config and a root BoxCollider.", this);
            return;
        }

        if (_area == null)
            _area = GetComponent<BoxCollider>();

        Random random = CreateRandom();
        Bounds bounds = new Bounds(_area.center, _area.size);

        for (int i = 0; i < Count; i++)
        {
            if (TryGetPose(bounds, support, random, out Pose pose))
                _spawnDispatcher.Spawn(_depositPrefab.Config, pose);
            else
                Debug.LogError($"{name}: no Terrain below deposit {i + 1} at {pose.position}.", this);
        }
    }

    private Random CreateRandom()
    {
        if (IsSingle)
            return null;

        return new Random(_useSeed ? _seed : UnityEngine.Random.Range(0, int.MaxValue));
    }

    private bool TryGetPose(Bounds bounds, BoxCollider support, Random random, out Pose pose)
    {
        Vector3 candidate = IsSingle ? transform.position : SpawnPositionCalculator.GetRandomPoint(transform, bounds, random);
        Quaternion rotation = IsSingle ? transform.rotation : SpawnPositionCalculator.GetRandomRotation(random);

        pose = new Pose(candidate, rotation);

        if (SpawnPositionCalculator.TryProjectToGround(candidate, out Vector3 point) == false)
            return false;

        point.y += SpawnPositionCalculator.GetGroundOffset(support, rotation);
        pose.position = point;

        return true;
    }

#if UNITY_EDITOR
    [ContextMenu("Regenerate seed")]
    private void RegenerateSeed()
    {
        if (IsSingle || Application.isPlaying)
            return;

        UnityEditor.Undo.RecordObject(this, "Regenerate deposit seed");
        _seed = System.Guid.NewGuid().GetHashCode() & int.MaxValue;
        _useSeed = true;

        if (UnityEditor.PrefabUtility.IsPartOfPrefabInstance(this))
            UnityEditor.PrefabUtility.RecordPrefabInstancePropertyModifications(this);

        UnityEditor.SceneView.RepaintAll();
    }

    [ContextMenu("Check spawned poses")]
    private void CheckSpawnedPoses()
    {
        if (Application.isPlaying == false || (IsSingle == false && _useSeed == false) || _depositPrefab == null || _depositPrefab.TryGetComponent(out BoxCollider support) == false)
        {
            Debug.LogWarning("Start the order and choose a Single or seeded Multiple zone.", this);
            return;
        }

        var remaining = new System.Collections.Generic.List<Deposit>(FindObjectsOfType<Deposit>());

        Random random = CreateRandom();

        BoxCollider area = GetComponent<BoxCollider>();
        Bounds bounds = new(area.center, area.size);

        int matched = 0;

        for (int i = 0; i < Count; i++)
        {
            if (TryGetPose(bounds, support, random, out Pose pose) == false)
            {
                Debug.LogError($"{name}: expected pose {i + 1} misses Terrain at {pose.position}.", this);
                continue;
            }

            int index = remaining.FindIndex(d => d.gameObject.scene == gameObject.scene && d.Config == _depositPrefab.Config && (d.transform.position - pose.position).sqrMagnitude < 0.000001f && Quaternion.Angle(d.transform.rotation, pose.rotation) < 0.1f);

            if (index < 0)
            {
                Debug.LogError($"{name}: missing deposit {i + 1} at {pose.position}.", this);
                continue;
            }

            remaining.RemoveAt(index);
            matched++;
        }

        Debug.Log($"{name}: matched {matched}/{Count} predicted poses.", this);
    }

    private void OnDrawGizmos()
    {
        if (Application.isPlaying || TryGetComponent(out BoxCollider area) == false)
            return;

        Matrix4x4 oldMatrix = Gizmos.matrix;
        Color oldColor = Gizmos.color;

        try
        {
            Gizmos.color = Color.green;

            if (IsSingle)
            {
                Gizmos.matrix = Matrix4x4.identity;
                Gizmos.DrawWireSphere(transform.position, 0.15f);
            }
            else
            {
                Gizmos.matrix = transform.localToWorldMatrix;
                Gizmos.DrawWireCube(area.center, area.size);
            }

            if (_showPreview == false || (IsSingle == false && _useSeed == false) || _depositPrefab == null || _depositPrefab.TryGetComponent(out BoxCollider support) == false)
                return;

            Random random = CreateRandom();

            Bounds bounds = new(area.center, area.size);
            Transform root = _depositPrefab.transform;

            MeshFilter[] meshes = DepositPreview.GetVisibleMeshes(root);

            for (int i = 0; i < Count; i++)
            {
                if (TryGetPose(bounds, support, random, out Pose pose))
                {
                    Gizmos.color = _gizmosColor;
                    DepositPreview.Draw(root, meshes, pose);
                }
                else
                {
                    Gizmos.matrix = Matrix4x4.identity;
                    Gizmos.color = Color.red;
                    Gizmos.DrawWireSphere(pose.position, 0.5f);
                }
            }
        }
        finally
        {
            Gizmos.matrix = oldMatrix;
            Gizmos.color = oldColor;
        }
    }
#endif
}

public enum DepositSpawnMode
{
    Multiple = 0,
    Single = 1
}