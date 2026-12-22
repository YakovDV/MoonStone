using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class SpriteRoundAnimation : MonoBehaviour
{
    [SerializeField] private float _riattionSpeed = 90f;

    [SerializeField] private bool _unscaledTime = true;

    private RectTransform _rectTransform;

    private void Awake()
    {
        _rectTransform = GetComponent<RectTransform>();
    }

    private void Update()
    {
        float delta = _unscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
        _rectTransform.Rotate(0f, 0f, _riattionSpeed * delta);
    }
}