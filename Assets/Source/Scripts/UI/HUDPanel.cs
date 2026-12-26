using System;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class HUDPanel : UIPanel
{
    [Inject] private OrderConfig _config;

    [SerializeField] private GameObject _valueObjective;
    [SerializeField] private GameObject _resourceObjective;

    [SerializeField] private Image _requiredResourceIcon;

    [SerializeField] private Button _pauseButton;

    public event Action PauseRequested;

    private void OnEnable()
    {
        _pauseButton.onClick?.AddListener(RequestPause);
    }

    private void OnDisable()
    {
        _pauseButton?.onClick?.RemoveListener(RequestPause);
    }

    private void Start()
    {
        InitializeObjective();
    }

    private void InitializeObjective()
    {
        bool isResourceRequired = _config.IsRequiredResource;

        _valueObjective.SetActive(!isResourceRequired);
        _resourceObjective.SetActive(isResourceRequired);

        if (isResourceRequired)
            _requiredResourceIcon.sprite = _config.RequiredResource.Sprite;
    }

    private void RequestPause()
    {
        PauseRequested?.Invoke();
    }
}