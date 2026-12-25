using System.Collections.Generic;
using UnityEngine;

public class RoverSpawnPoint : MonoBehaviour
{
    [SerializeField] private Rover _prefab;
    [SerializeField] private bool _showPreview = true;
    [SerializeField] private Color _gizmosColor = Color.white;

    public Rover Prefab => _prefab;

#if UNITY_EDITOR
    private readonly List<MeshFilter> _meshFilters = new();

    private void OnDrawGizmos()
    {
        if (_showPreview == false || _prefab == null || Application.isPlaying)
            return;

        _prefab.GetComponentsInChildren(true, _meshFilters);

        Matrix4x4 oldMatrix = Gizmos.matrix;
        Color oldColor = Gizmos.color;

        Gizmos.color = _gizmosColor;

        Matrix4x4 rootMatrix =
            transform.localToWorldMatrix *
            _prefab.transform.worldToLocalMatrix;

        foreach (MeshFilter meshFilter in _meshFilters)
        {
            if (meshFilter.sharedMesh == null)
                continue;

            Gizmos.matrix =
                rootMatrix * meshFilter.transform.localToWorldMatrix;

            Gizmos.DrawMesh(meshFilter.sharedMesh);
        }

        Gizmos.matrix = oldMatrix;
        Gizmos.color = oldColor;
    }
#endif
}