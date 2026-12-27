using System;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class HUDPanel : UIPanel
{
    [Inject] private OrderConfig _config;

    [SerializeField] private Image _objectiveIcon;
    [SerializeField] private Button _pauseButton;

    public event Action PauseRequested;

    private void OnEnable()
    {
        _pauseButton.onClick.AddListener(RequestPause);
    }

    private void OnDisable()
    {
        _pauseButton.onClick.RemoveListener(RequestPause);
    }

    private void Start()
    {
        OrderObjective objective = _config.Objective;

        _objectiveIcon.overrideSprite = objective.Type == OrderObjectiveType.ResourceCount ? objective.RequiredResource.Sprite : null;
    }

    private void RequestPause()
    {
        PauseRequested?.Invoke();
    }
}