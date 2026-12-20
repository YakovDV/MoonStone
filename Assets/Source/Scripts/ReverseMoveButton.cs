using UnityEngine;
using UnityEngine.EventSystems;
using Zenject;

public class ReverseMoveButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [Inject] private VirtualInput _virtualStickInput;
    [Inject] private PlayerInputReader _playerInputReader;

    [SerializeField] private CanvasGroup _canvasGroup;

    private void OnEnable()
    {
        _playerInputReader.InputTypeChanged += OnInputTypeChanged;
    }

    private void OnDisable()
    {
        _playerInputReader.InputTypeChanged -= OnInputTypeChanged;
        _virtualStickInput.SetReverseHeld(false);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        _virtualStickInput.SetReverseHeld(true);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        _virtualStickInput.SetReverseHeld(false);
    }

    private void OnInputTypeChanged(InputType inputType)
    {
        if (inputType == InputType.Virtual)
        {
            _canvasGroup.alpha = 1f;
            _canvasGroup.interactable = true;
            _canvasGroup.blocksRaycasts = true;
        }
        else
        {
            _canvasGroup.alpha = 0f;
            _canvasGroup.interactable = false;
            _canvasGroup.blocksRaycasts = false;
        }
    }
}