using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class CompletePanel : UIPanel
{
    private const char TextSeparator = ' ';

    [SerializeField] private Button _restartButton;
    [SerializeField] private Button _exitButton;
    [SerializeField] private Button _nextButton;
    [SerializeField] private TextMeshProUGUI _bonus;
    [SerializeField] private string _bonusPreText;
    [SerializeField] private TextMeshProUGUI _totalProgress;
    [SerializeField] private string _totalProgressText;

    [Inject] private LocalizationService _localization;

    public event Action RestartRequested;
    public event Action ExitRequested;
    public event Action NextRequested;

    private void OnEnable()
    {
        _restartButton.onClick?.AddListener(RequestRestart);
        _exitButton.onClick?.AddListener(RequestExit);
        _nextButton.onClick?.AddListener(RequestNext);
    }

    private void OnDisable()
    {
        _restartButton.onClick?.RemoveListener(RequestRestart);
        _exitButton.onClick?.RemoveListener(RequestExit);
        _nextButton.onClick?.RemoveListener(RequestNext);
    }

    public void ShowResult(int bonus, int totalProgress)
    {
        _bonus.text = _localization.Get(_bonusPreText) + TextSeparator + bonus.ToString();
        _totalProgress.text = _localization.Get(_totalProgressText) + TextSeparator + totalProgress.ToString();
    }

    private void RequestRestart()
    {
        RestartRequested?.Invoke();
    }

    private void RequestExit()
    {
        ExitRequested?.Invoke();
    }

    private void RequestNext()
    {
        NextRequested?.Invoke();
    }
}