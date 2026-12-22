using System;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class ResetProgress : MonoBehaviour
{
    [Inject] private SaveService _saveService;

    [SerializeField] private Button _resetSaveButton;
    [SerializeField] private Button _confirmButton;
    [SerializeField] private Button _cancelButton;

    [SerializeField] private CanvasGroup _confirmationPanel;
    [SerializeField] private PanelAnimation _confirmationPanelAnimation;

    public event Action ResetRequested;
    public event Action ConfirmationClosed;

    private void Awake()
    {
        CloseConfirmationPanel();
    }

    private void OnEnable()
    {
        _resetSaveButton.onClick.AddListener(OpenConfirmationPanel);
        _confirmButton.onClick.AddListener(ResetSaveData);
        _cancelButton.onClick.AddListener(CloseConfirmationPanel);
    }

    private void OnDisable()
    {
        _resetSaveButton.onClick.RemoveListener(OpenConfirmationPanel);
        _confirmButton.onClick.RemoveListener(ResetSaveData);
        _cancelButton.onClick.RemoveListener(CloseConfirmationPanel);
    }

    public void CloseConfirmationPanel()
    {
        _confirmationPanel.alpha = 0f;
        _confirmationPanel.blocksRaycasts = false;
        _confirmationPanel.interactable = false;

        _resetSaveButton.gameObject.SetActive(true);
        ConfirmationClosed?.Invoke();
    }

    private void OpenConfirmationPanel()
    {
        ResetRequested?.Invoke();

        _resetSaveButton.gameObject.SetActive(false);

        _confirmationPanelAnimation.Show();

        _confirmationPanel.alpha = 1f;
        _confirmationPanel.blocksRaycasts = true;
        _confirmationPanel.interactable = true;
    }

    private void ResetSaveData()
    {
        _saveService.ResetProgress();
        CloseConfirmationPanel();
    }
}