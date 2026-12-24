using System;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class SettingsPanel : UIPanel
{
    [SerializeField] private Button _returnButton;
    [SerializeField] private CanvasGroup _audioSettings;

    [Inject] private SaveService _saveService;
    [Inject] private AudioVolumeSettings _volumeSettings;

    public event Action ReturnRequested;

    private void OnEnable()
    {
        _returnButton.onClick?.AddListener(RequestReturn);
    }

    private void OnDisable()
    {
        _returnButton.onClick?.RemoveListener(RequestReturn);
    }

    public void ShowAudioSettings()
    {
        _audioSettings.alpha = 1f;
        _audioSettings.blocksRaycasts = true;
        _audioSettings.interactable = true;
    }

    public void HideAudioSettings()
    {
        _audioSettings.alpha = 0f;
        _audioSettings.blocksRaycasts = false;
        _audioSettings.interactable = false;
    }

    private void RequestReturn()
    {
        _saveService.SaveAudioSettings(_volumeSettings.GetSaveData());

        ShowAudioSettings();

        ReturnRequested?.Invoke();
    }
}