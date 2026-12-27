using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class CompletePanel : UIPanel
{
    [Inject] private LocalizationService _localization;

    [SerializeField] private Button _restartButton;
    [SerializeField] private Button _nextButton;
    [SerializeField] private Button _exitButton;
    [SerializeField] private Button _mainMenuButton;
    [SerializeField] private GameObject _card;

    [SerializeField] private GameObject _regularView;
    [SerializeField] private GameObject _finalView;

    [SerializeField] private RectTransform _thumbnailContainer;

    [SerializeField] private PanelAnimation _animation;

    [SerializeField] private TextMeshProUGUI _bonus;
    [SerializeField] private TextMeshProUGUI _totalProgress;
    [SerializeField] private TextMeshProUGUI _orderName;

    private OrderConfig _config;
    private RectTransform _currentThumbnail;

    public event Action RestartRequested;
    public event Action ExitRequested;
    public event Action NextRequested;

    private void OnEnable()
    {
        _restartButton.onClick.AddListener(RequestRestart);
        _nextButton.onClick.AddListener(RequestNext);
        _exitButton.onClick.AddListener(RequestExit);
        _mainMenuButton.onClick.AddListener(RequestExit);
    }

    private void OnDisable()
    {
        _restartButton.onClick.RemoveListener(RequestRestart);
        _nextButton.onClick.RemoveListener(RequestNext);
        _exitButton.onClick.RemoveListener(RequestExit);
        _mainMenuButton.onClick.RemoveListener(RequestExit);
    }

    [Inject]
    private void Construct(OrderConfig config)
    {
        _config = config;
    }

    protected override void OnOpened()
    {
        SetView(_config.IsFinalOrder);

        _card.SetActive(true);

        if (_animation != null)
            _animation.Show();
    }

    protected override void OnClosed()
    {
        _card.SetActive(false);
    }

    private void SetView(bool isFinalOrder)
    {
        _regularView.SetActive(!isFinalOrder);
        _finalView.SetActive(isFinalOrder);

        if (isFinalOrder)
            return;

        SetThumbnail(_config.LevelThumbnailPrefab);
        _orderName.SetText(_localization.Get(_config.Name));
    }

    private void SetThumbnail(RectTransform prefab)
    {
        if (_currentThumbnail != null)
            return;

        _currentThumbnail = Instantiate(prefab, _thumbnailContainer, false);
    }

    public void ShowResult(int bonus, int totalProgress)
    {
        _bonus.text = bonus.ToString();
        _totalProgress.text = totalProgress.ToString();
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