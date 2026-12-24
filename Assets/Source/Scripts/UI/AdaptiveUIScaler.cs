using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(RectTransform))]
public sealed class AdaptiveUIScaler : MonoBehaviour
{
    [SerializeField, Range(0.01f, 1f)] private float _maxWidthFraction = 0.8f;
    [SerializeField, Range(0.01f, 1f)] private float _maxHeightFraction = 0.6f;

    private void OnEnable()
    {
        Refresh();
    }

    private void OnRectTransformDimensionsChange()
    {
        Refresh();
    }

    private void OnTransformParentChanged()
    {
        Refresh();
    }

    [ContextMenu("Refresh Scale")]
    public void Refresh()
    {
        if (isActiveAndEnabled == false)
            return;

        RectTransform target = (RectTransform)transform;

        if ((target.parent is RectTransform parent) == false)
            return;

        Rect available = parent.rect;
        Rect original = target.rect;

        if (available.width <= 0f || available.height <= 0f || original.width <= 0f || original.height <= 0f)
            return;

        float widthScale = available.width * _maxWidthFraction / original.width;
        float heightScale = available.height * _maxHeightFraction / original.height;
        Vector3 scale = Vector3.one * Mathf.Min(widthScale, heightScale);

        if (target.localScale != scale)
            target.localScale = scale;
    }
}