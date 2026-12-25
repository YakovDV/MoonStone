using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class UIPanel : MonoBehaviour
{
    [SerializeField] private ScreenID _id;

    private CanvasGroup _canvasGroup;

    public ScreenID ID => _id;
    public bool IsActive { get; private set; }

    private void Awake()
    {
        _canvasGroup = GetComponent<CanvasGroup>();
    }

    public void Open()
    {
        _canvasGroup = GetComponent<CanvasGroup>();

        _canvasGroup.alpha = 1.0f;
        SetInteractable(true);

        OnOpened();
    }

    public void Close()
    {
        _canvasGroup = GetComponent<CanvasGroup>();

        _canvasGroup.alpha = 0f;
        SetInteractable(false);

        OnClosed();
    }

    public void SetInteractable(bool isInteractable)
    {
        _canvasGroup.interactable = isInteractable;
        _canvasGroup.blocksRaycasts = isInteractable;
    }

    protected virtual void OnOpened() { }
    protected virtual void OnClosed() { }
}
