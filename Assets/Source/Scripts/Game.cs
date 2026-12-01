using System;
using UnityEngine;
using Zenject;
using YG;

public class Game : MonoBehaviour
{
    [Inject] private SceneNavigator _sceneNavigator;

    [Inject] private Wallet _wallet;
    [Inject] private SaveService _saveService;

    [Inject] private Rover _rover;
    [Inject] private RoverBase _roverBase;

    [Inject] private OrderConfig _config;

    [Inject] private PanelSwitcher _panelSwitcher;

    [Inject] private BaseMoneySpawner _baseMoneySpawner;
    [Inject] private MoneyCollector _moneyCollector;

    [Inject] private PlayerInputReader _playerInputReader;

    [Inject] private LevelPopulation _levelPopulation;

    [Inject] private TerrainTrackMask _terrainTrackMask;

    [SerializeField] private int _targetFramerate = -1;

    [SerializeField] private ProgressBar _progressBar;
    [SerializeField] private ProgressView _progressView;

    [SerializeField] private StartGamePanel _startGamePanel;
    [SerializeField] private HUDPanel _hudPanel;
    [SerializeField] private PausePanel _pausePanel;
    [SerializeField] private CompletePanel _completePanel;
    [SerializeField] private SettingsPanel _settingsPanel;

    [SerializeField] private SceneID _nextSceneID;

    private Order _order;
    private int _totalProgress;
    private int _remainingMoneyBonus;

    private Action<int> _onMoneyCollected;

    private void Awake()
    {
        Application.targetFrameRate = _targetFramerate;

        _order = new(_config.TargetValue);

        if (_progressBar != null)
            _progressBar.SetOrder(_order);

        if (_progressView != null)
            _progressView.SetOrder(_order);

        _levelPopulation.Initialize();

        Debug.Log("Scene initialized");

        GameSaveData saveData = _saveService.LoadGameData();

        _wallet.RestoreValue(saveData.WalletValue);
        _totalProgress = saveData.TotalProgress;
        _rover.InitializeUpgrades(saveData.UpgradeData);

        _onMoneyCollected = OnMoneyCollected;
    }

    private void Start()
    {
        _panelSwitcher.Show(ScreenID.LevelStartScreen);
    }

    private void OnEnable()
    {
        _startGamePanel.StartReqested += OnStartReqested;
        _hudPanel.PauseRequested += OnPauseRequested;

        _pausePanel.ResumeRequested += OnResumeRequested;
        _pausePanel.ExitRequested += OnExitRequested;
        _pausePanel.SettingsRequested += OnSettingsRequested;

        _completePanel.RestartRequested += OnRestartRequested;
        _completePanel.ExitRequested += OnExitRequested;
        _completePanel.NextRequested += OnNextRequested;

        _settingsPanel.ReturnRequested += OnReturnRequested;

        _roverBase.ResourceDelivered += OnResourceDelivered;
        _moneyCollector.MoneyCollected += _onMoneyCollected;

        _order.Completed += OnOrderComleted;
    }

    private void OnDisable()
    {
        _startGamePanel.StartReqested -= OnStartReqested;
        _hudPanel.PauseRequested -= OnPauseRequested;

        _pausePanel.ResumeRequested -= OnResumeRequested;
        _pausePanel.ExitRequested -= OnExitRequested;
        _pausePanel.SettingsRequested -= OnSettingsRequested;

        _completePanel.RestartRequested -= OnRestartRequested;
        _completePanel.ExitRequested -= OnExitRequested;
        _completePanel.NextRequested -= OnNextRequested;

        _settingsPanel.ReturnRequested += OnReturnRequested;

        _roverBase.ResourceDelivered -= OnResourceDelivered;
        _moneyCollector.MoneyCollected -= _onMoneyCollected;

        _order.Completed -= OnOrderComleted;
    }

    private void OnStartReqested()
    {
        StartOrder();
    }

    private void OnPauseRequested()
    {
        _panelSwitcher.Show(ScreenID.Pause);
        Time.timeScale = 0f;
    }

    private void OnResumeRequested()
    {
        _panelSwitcher.Show(ScreenID.HUD);
        Time.timeScale = 1f;
    }

    private void OnSettingsRequested()
    {
        _panelSwitcher.Show(ScreenID.Settings);
    }

    private void OnReturnRequested()
    {
        _panelSwitcher.Show(_panelSwitcher.PreviousScreen);
    }

    private void OnExitRequested()
    {
        _levelPopulation.DespawnAll();
        _baseMoneySpawner.DespawnAll();

        Time.timeScale = 1f;
        _playerInputReader.DisableGameplayInput();

        _sceneNavigator.LoadScene(SceneID.MainMenu);
    }

    private void OnRestartRequested()
    {
        _levelPopulation.DespawnAll();
        _baseMoneySpawner.DespawnAll();

        _order.Reset();
        _rover.ResetState();

        StartOrder();
    }

    private void OnNextRequested()
    {
        YG2.InterstitialAdvShow();

        _sceneNavigator.LoadScene(_nextSceneID);
    }

    private void StartOrder()
    {
        _levelPopulation.SpawnInitial();
        _remainingMoneyBonus = 0;

        _terrainTrackMask.ClearMask();

        _panelSwitcher.Show(ScreenID.HUD);
        _playerInputReader.EnableGameplayInput();

        Time.timeScale = 1;
    }

    private void OnResourceDelivered(int value)
    {
        _order.AddProgress(value);
    }

    private void OnMoneyCollected(int value)
    {
        _wallet.Add(value);
    }

    private void OnOrderComleted()
    {
        _playerInputReader.DisableGameplayInput();

        _remainingMoneyBonus = _baseMoneySpawner.GetRemainingWorth();
        _totalProgress += _order.Progress;

        YG2.SetLeaderboard("TotalProgress", _totalProgress);

        _completePanel.ShowResult(_remainingMoneyBonus, _totalProgress);
        _wallet.Add(_remainingMoneyBonus);

        _saveService.SaveGameData(new(_wallet.Value, _totalProgress, _rover.GetUpgradeData()));

        _baseMoneySpawner.DespawnAll();

        _panelSwitcher.Show(ScreenID.LevelComplete);

        Time.timeScale = 0;
    }
}
