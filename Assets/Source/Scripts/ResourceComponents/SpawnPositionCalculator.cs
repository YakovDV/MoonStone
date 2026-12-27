using UnityEngine;
using Random = System.Random;

public static class SpawnPositionCalculator
{
    private const float RaycastHeight = 20f;
    private static readonly int TerrainMask = LayerMask.GetMask("Terrain");

    public static Vector3 GetRandomPoint(Transform zone, Bounds localBounds, Random random = null)
    {
        Vector3 min = localBounds.min;
        Vector3 max = localBounds.max;

        float x = Range(min.x, max.x, random);
        float z = Range(min.z, max.z, random);

        return zone.TransformPoint(new Vector3(x, localBounds.center.y, z));
    }

    private static float Range(float min, float max, Random random)
    {
        return random == null ? UnityEngine.Random.Range(min, max) : Mathf.Lerp(min, max, (float)random.NextDouble());
    }

    public static Quaternion GetRandomRotation(Random random)
    {
        return Quaternion.Euler(0f, (float)random.NextDouble() * 360f, 0f);
    }

    public static bool TryProjectToGround(Vector3 candidate, out Vector3 point)
    {
        return TryProjectToGround(candidate, TerrainMask, RaycastHeight, out point);
    }

    public static bool TryProjectToGround(Vector3 candidate, int mask, float height, out Vector3 point)
    {
        Vector3 origin = candidate + Vector3.up * height;

        if (Physics.Raycast(origin, Vector3.down, out RaycastHit hit, height * 2f, mask, QueryTriggerInteraction.Ignore))
        {
            point = hit.point;
            return true;
        }

        point = default;
        return false;
    }

    public static float GetGroundOffset(BoxCollider box, Quaternion rotation)
    {
        Vector3 scale = box.transform.localScale;
        Vector3 up = Quaternion.Inverse(rotation) * Vector3.up;
        Vector3 half = Vector3.Scale(box.size, scale) * 0.5f;
        Vector3 center = Vector3.Scale(box.center, scale);

        float halfHeight = Mathf.Abs(up.x * half.x) + Mathf.Abs(up.y * half.y)
                         + Mathf.Abs(up.z * half.z);
        return halfHeight - Vector3.Dot(up, center);
    }
}
