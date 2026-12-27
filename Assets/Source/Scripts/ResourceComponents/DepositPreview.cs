#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEngine;

internal static class DepositPreview
{
    private static readonly Dictionary<Transform, MeshFilter[]> Meshes = new();

    static DepositPreview()
    {
        UnityEditor.EditorApplication.projectChanged += Meshes.Clear;
    }

    public static MeshFilter[] GetVisibleMeshes(Transform root)
    {
        if (Meshes.TryGetValue(root, out MeshFilter[] cached))
            return cached;

        var excluded = new HashSet<Renderer>();

        foreach (LODGroup group in root.GetComponentsInChildren<LODGroup>())
        {
            if (group.enabled == false)
                continue;

            LOD[] lods = group.GetLODs();

            for (int i = 1; i < lods.Length; i++)
                excluded.UnionWith(lods[i].renderers);

            if (lods.Length > 0)
                excluded.ExceptWith(lods[0].renderers);
        }

        var meshes = new List<MeshFilter>();

        foreach (MeshFilter filter in root.GetComponentsInChildren<MeshFilter>())
        {
            if (filter.sharedMesh != null && filter.TryGetComponent(out MeshRenderer renderer) && renderer.enabled && excluded.Contains(renderer) == false)
                meshes.Add(filter);
        }

        Meshes[root] = meshes.ToArray();
        return Meshes[root];
    }

    public static void Draw(Transform root, MeshFilter[] meshes, Pose pose)
    {
        Matrix4x4 placement = Matrix4x4.TRS(pose.position, pose.rotation, root.localScale);
        Matrix4x4 toRoot = root.worldToLocalMatrix;

        foreach (MeshFilter filter in meshes)
        {
            if (filter == null || filter.sharedMesh == null)
                continue;

            Gizmos.matrix = placement * toRoot * filter.transform.localToWorldMatrix;
            Gizmos.DrawMesh(filter.sharedMesh);
        }
    }
}
#endif
