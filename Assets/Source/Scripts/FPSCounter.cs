using UnityEngine;
using TMPro;

public sealed class FPSCounter : MonoBehaviour
{
    [SerializeField] private TMP_Text _text;
    [SerializeField, Min(0.1f)] private float _updateInterval = 0.5f;

    private float _elapsedTime;
    private int _frameCount;

    public float FPS { get; private set; }

    private void Update()
    {
        _elapsedTime += Time.unscaledDeltaTime;
        _frameCount++;

        if (_elapsedTime < _updateInterval)
            return;

        FPS = _frameCount / _elapsedTime;

        _text.SetText("FPS: {0:0}", FPS);

        _elapsedTime = 0f;
        _frameCount = 0;
    }

    private void OnEnable()
    {
        _elapsedTime = 0f;
        _frameCount = 0;
    }
}