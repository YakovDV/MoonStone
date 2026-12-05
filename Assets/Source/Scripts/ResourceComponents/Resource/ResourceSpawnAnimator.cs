using UnityEngine;

public class ResourceSpawnAnimator : MonoBehaviour
{
    [SerializeField, Min(0.01f)] private float _duration = 0.8f;

    private Transform _visual;
    private Vector3 _originalScale;
    private float _elapsed;

    private void Awake()
    {
        enabled = false;
    }

    private void Update()
    {
        _elapsed += Time.deltaTime;

        float t = Mathf.Clamp01(_elapsed / _duration);
        float scale = Mathf.SmoothStep(0f, 1f, t);

        _visual.localScale = _originalScale * scale;

        if (t >= 1f)
            ResetState();
    }

    public void Play(Transform visual)
    {
        ResetState();

        _visual = visual;
        _originalScale = visual.localScale;
        _elapsed = 0f;

        _visual.localScale = Vector3.zero;

        enabled = true;
    }

    public void ResetState()
    {
        if (_visual != null)
            _visual.localScale = _originalScale;

        _visual = null;
        _elapsed = 0f;

        enabled = false;
    }
}