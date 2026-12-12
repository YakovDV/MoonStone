using UnityEngine;

public sealed class PlayerGroundDetector : MonoBehaviour
{
    private const int RaysCount = 4;
    private const float MinimumMagnitude = 0.000001f;

    [SerializeField] private Vector3[] _rayOrigins;
    [SerializeField] private float _rayStartHeight = 4f;
    [SerializeField] private float _rayDistance = 8f;
    [SerializeField] private LayerMask _groundMask;
    [SerializeField] private bool _drawDebug = false;

    [Header("Gizmos")]
    [SerializeField] private bool _drawGizmos = false;
    [SerializeField] private float _probesGizmosRadius = 0.5f;
    [SerializeField] private Color _probesGizmosColor = Color.yellow;

    private readonly Vector3[] _hitPoints = new Vector3[RaysCount];

    private void OnDrawGizmosSelected()
    {
        if (_drawGizmos == false)
            return;

        Matrix4x4 pervMatrix = Gizmos.matrix;

        Gizmos.matrix = Matrix4x4.TRS(transform.position, transform.rotation, Vector3.one);
        Gizmos.color = _probesGizmosColor;

        for (int i = 0; i < _rayOrigins.Length; i++)
            Gizmos.DrawSphere(_rayOrigins[i], _probesGizmosRadius);

        Gizmos.matrix = pervMatrix;
    }

    public GroundInfo Detect(Vector3 position, Quaternion rotation, Vector3 direction)
    {
        if (_rayOrigins == null || _rayOrigins.Length != RaysCount)
            return default;

        if (direction.sqrMagnitude < MinimumMagnitude)
            return default;

        direction.Normalize();

        Vector3 up = -direction;

        float offset = 0f;

        for (int i = 0; i < _rayOrigins.Length; i++)
        {
            Vector3 probePoint = position + rotation * _rayOrigins[i];
            Vector3 rayOrigin = probePoint + up * _rayStartHeight;

            if (_drawDebug == true)
            {
                Debug.DrawRay(rayOrigin, direction * _rayDistance, Color.red);
            }

            if (Physics.Raycast(rayOrigin, direction, out RaycastHit hit, _rayDistance, _groundMask, QueryTriggerInteraction.Ignore) == false)
            {
                return default;
            }

            _hitPoints[i] = hit.point;

            offset += Vector3.Dot(hit.point - probePoint, direction);
        }

        Vector3 front = (_hitPoints[0] + _hitPoints[1]) * 0.5f;
        Vector3 rear = (_hitPoints[2] + _hitPoints[3]) * 0.5f;
        Vector3 left = (_hitPoints[0] + _hitPoints[2]) * 0.5f;
        Vector3 right = (_hitPoints[1] + _hitPoints[3]) * 0.5f;

        Vector3 surfaceForward = front - rear;
        Vector3 surfaceRight = right - left;

        Vector3 normal = Vector3.Cross(surfaceForward, surfaceRight);

        if (normal.sqrMagnitude < MinimumMagnitude)
            return default;

        normal.Normalize();

        if (Vector3.Dot(normal, up) < 0f)
            normal = -normal;

        Vector3 point = (_hitPoints[0] + _hitPoints[1] + _hitPoints[2] + _hitPoints[3]) / RaysCount;

        return new GroundInfo(true, normal, point, offset / RaysCount);
    }
}

public readonly struct GroundInfo
{
    public bool IsGrounded { get; }
    public Vector3 Normal { get; }
    public Vector3 Point { get; }
    public float Offset { get; }

    public GroundInfo(bool isGrounded, Vector3 normal, Vector3 point, float offset)
    {
        IsGrounded = isGrounded;
        Normal = normal;
        Point = point;
        Offset = offset;
    }
}