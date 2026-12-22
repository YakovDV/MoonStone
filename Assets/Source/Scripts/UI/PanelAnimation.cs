using System.Collections;
using UnityEngine;

public class PanelAnimation : MonoBehaviour
{
    [SerializeField] private RectTransform _frame;
    [SerializeField] private CanvasGroup _content;
    [SerializeField] private float _initialHeight;
    [SerializeField] private float _expandDuration;
    [SerializeField] private float _fadeDuration;
    [SerializeField] private float _fadeDelay;

    private float _frameDesiredHeight;
    private Coroutine _showCoroutine;

    private void Awake()
    {
        _frameDesiredHeight = _frame.sizeDelta.y;
    }

    public void Show()
    {
        if (_showCoroutine != null)
        {
            StopCoroutine(_showCoroutine);
        }

        _showCoroutine = StartCoroutine(ShowRoutine());
    }

    private IEnumerator ShowRoutine()
    {
        _content.alpha = 0f;
        _content.blocksRaycasts = false;
        _content.interactable = false;

        _frame.sizeDelta = new(_frame.sizeDelta.x, _initialHeight);

        float totalDuration = Mathf.Max(_expandDuration, _fadeDuration + _fadeDelay);
        float elapsed = 0f;

        while (elapsed < totalDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float tFrame = Easing.OutCubic(elapsed / _expandDuration);

            float frameY = Mathf.Lerp(_initialHeight, _frameDesiredHeight, tFrame);
            _frame.sizeDelta = new(_frame.sizeDelta.x, frameY);

            _content.alpha = Easing.SmoothStep((elapsed - _fadeDelay) / _fadeDuration);

            yield return null;
        }

        _frame.sizeDelta = new(_frame.sizeDelta.x, _frameDesiredHeight);
        _content.alpha = 1f;
        _content.blocksRaycasts = true;
        _content.interactable = true;

        _showCoroutine = null;
    }
}
