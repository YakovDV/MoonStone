using System.Collections;
using TMPro;
using UnityEngine;

public class ResourcePickupHint : MonoBehaviour
{
    [SerializeField] private ResourceCollector _resourceCollector;

    [SerializeField] private CanvasGroup _attractorRejection;
    [SerializeField] private TextMeshProUGUI _necessaryAttractorTier;
    [SerializeField] private CanvasGroup _containerRejection;

    [SerializeField] private float _disappearDelay = 2f;
    [SerializeField] private float _fadeDuration = 0.2f;

    private Coroutine _changeVisibilitySmooth;
    private WaitForSeconds _disappearWait;

    private void Awake()
    {
        _disappearWait = new(_disappearDelay);

        _attractorRejection.alpha = 0;
        _attractorRejection.blocksRaycasts = false;

        _containerRejection.alpha = 0;
        _containerRejection.blocksRaycasts = false;
    }

    private void OnEnable()
    {
        _resourceCollector.CollectionRejected += OnCollectionRejected;
    }

    private void OnDisable()
    {
        _resourceCollector.CollectionRejected -= OnCollectionRejected;
    }

    private void OnCollectionRejected(ResourceConfig config, RejectionReason rejectionReason)
    {
        switch (rejectionReason)
        {
            case RejectionReason.WeakAttractor:
                if (_changeVisibilitySmooth != null)
                    return;

                _changeVisibilitySmooth = StartCoroutine(ShowAndHide(_attractorRejection));
                _necessaryAttractorTier.text = config.Tier.ToString();
                break;
            case RejectionReason.NotEnoughContaner:
                if (_changeVisibilitySmooth != null)
                    return;

                _changeVisibilitySmooth = StartCoroutine(ShowAndHide(_containerRejection));
                break;
        }
    }

    private IEnumerator ShowAndHide(CanvasGroup hint)
    {
        yield return ChangeVisibilitySmooth(hint, _fadeDuration, hint.alpha, 1f);

        yield return _disappearWait;

        yield return ChangeVisibilitySmooth(hint, _fadeDuration, hint.alpha, 0f);

        _changeVisibilitySmooth = null;
    }

    private IEnumerator ChangeVisibilitySmooth(CanvasGroup hint, float duration, float startAlphaValue, float targetAlphaValue)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / duration);
            t = Mathf.SmoothStep(0f, 1f, t);

            hint.alpha = Mathf.Lerp(startAlphaValue, targetAlphaValue, t);

            yield return null;
        }

        hint.alpha = targetAlphaValue;
    }
}