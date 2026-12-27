using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Slider))]
public class ProgressBar : MonoBehaviour
{
    [SerializeField, Min(0.01f)] private float _fillDuration = 0.6f;

    private Slider _slider;
    private Coroutine _fillCoroutine;
    private float _target;

    public void SetNormalizedValue(float value, bool animate)
    {
        if (_slider == null)
        {
            _slider = GetComponent<Slider>();
            _slider.wholeNumbers = false;
            _slider.minValue = 0f;
            _slider.maxValue = 1f;
        }

        value = Mathf.Clamp01(value);

        if (animate && _fillCoroutine != null && _target == value)
            return;

        StopFill();
        _target = value;

        if (animate == false || isActiveAndEnabled == false || _fillDuration <= 0f || _slider.value == value)
        {
            _slider.SetValueWithoutNotify(value);
            return;
        }

        _fillCoroutine = StartCoroutine(Fill());
    }

    private IEnumerator Fill()
    {
        while (_slider.value != _target)
        {
            float step = Time.unscaledDeltaTime / _fillDuration;
            _slider.SetValueWithoutNotify(Mathf.MoveTowards(_slider.value, _target, step));
            yield return null;
        }

        _fillCoroutine = null;
    }

    private void OnDisable()
    {
        StopFill();
    }

    private void StopFill()
    {
        if (_fillCoroutine == null)
            return;

        StopCoroutine(_fillCoroutine);
        _fillCoroutine = null;
    }
}
