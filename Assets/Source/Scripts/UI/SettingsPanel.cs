using System;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class SettingsPanel : UIPanel
{
    [SerializeField] private Button _returnButton;
    [SerializeField] private CanvasGroup _audioSettings;
    [SerializeField] private ResetProgress _resetProgress;

    [Inject] private SaveService _saveService;
    [Inject] private AudioVolumeSettings _volumeSettings;

    public event Action ReturnRequested;

    private void OnEnable()
    {
        _returnButton.onClick?.AddListener(RequestReturn);
        _resetProgress.ResetRequested += HideAudioSettings;
        _resetProgress.ConfirmationClosed += OnConfirmationClosed;
    }

    private void OnDisable()
    {
        _returnButton.onClick?.RemoveListener(RequestReturn);
        _resetProgress.ResetRequested -= HideAudioSettings;
        _resetProgress.ConfirmationClosed -= OnConfirmationClosed;
    }

    private void RequestReturn()
    {
        _saveService.SaveAudioSettings(_volumeSettings.GetSaveData());
        _resetProgress.CloseConfirmationPanel();

        ShowAudioSettings();

        ReturnRequested?.Invoke();
    }

    private void OnConfirmationClosed()
    {
        ShowAudioSettings();
    }

    private void ShowAudioSettings()
    {
        _audioSettings.alpha = 1f;
        _audioSettings.blocksRaycasts = true;
        _audioSettings.interactable = true;
    }

    private void HideAudioSettings()
    {
        _audioSettings.alpha = 0f;
        _audioSettings.blocksRaycasts = false;
        _audioSettings.interactable = false;
    }
}