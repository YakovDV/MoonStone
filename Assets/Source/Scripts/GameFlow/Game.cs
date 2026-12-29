using System;
using UnityEngine;
using Zenject;
using YG;

public class Game : IInitializable, IDisposable
{
    private readonly ResourceDiscovery _resourceDiscovery;
    private readonly SceneNavigator _sceneNavigator;
    private readonly Wallet _wallet;
    private readonly SaveService _saveService;
    private readonly Rover _rover;
    private readonly RoverBase _roverBase;
    private readonly OrderConfig _config;
    private readonly Order _order;
    private readonly BaseMoneySpawner _baseMoneySpawner;
    private readonly MoneyCollector _moneyCollector;
    private readonly PlayerInputReader _playerInputReader;
    private readonly LevelPopulation _levelPopulation;
    private readonly TerrainTrackMask _terrainTrackMask;
    private readonly MusicPlayer _musicPlayer;
    private readonly SFXPlayer _sfxPlayer;

    public GameState State { get; private set; } = GameState.WaitingForStart;
    public bool ShouldShowTutorial => _config.ShowTutorial;
    public event Action<GameState> StateChanged;
    public event Action<int, int> LevelCompleted;

    private int _totalProgress;
    private int _remainingMoneyBonus;

    public Game(
    SceneNavigator sceneNavigator,
    Wallet wallet,
    SaveService saveService,
    Rover rover,
    RoverBase roverBase,
    OrderConfig config,
    Order order,
    BaseMoneySpawner baseMoneySpawner,
    MoneyCollector moneyCollector,
    PlayerInputReader playerInputReader,
    LevelPopulation levelPopulation,
    TerrainTrackMask terrainTrackMask,
    ResourceDiscovery resourceDiscovery,
    MusicPlayer musicPlayer,
    SFXPlayer sfxPlayer)
    {
        _sceneNavigator = sceneNavigator;
        _wallet = wallet;
        _saveService = saveService;
        _rover = rover;
        _roverBase = roverBase;
        _config = config;
        _order = order;
        _baseMoneySpawner = baseMoneySpawner;
        _moneyCollector = moneyCollector;
        _playerInputReader = playerInputReader;
        _levelPopulation = levelPopulation;
        _terrainTrackMask = terrainTrackMask;
        _resourceDiscovery = resourceDiscovery;
        _musicPlayer = musicPlayer;
        _sfxPlayer = sfxPlayer;
    }

    public void Initialize()
    {
        _playerInputReader.DisableGameplayInput();

        _levelPopulation.Initialize();

        _musicPlayer.Play(_config.Soundtrack);

        Debug.Log("Scene initialized");

        GameSaveData saveData = _saveService.GameData;

        _wallet.RestoreValue(saveData.WalletValue);
        _totalProgress = saveData.TotalProgress;
        _rover.InitializeUpgrades(saveData.UpgradeData);

        _resourceDiscovery.ResourceDiscovered += OnResourceDiscovered;

        _roverBase.ResourceDelivered += OnResourceDelivered;
        _moneyCollector.MoneyCollected += OnMoneyCollected;

        _order.Completed += OnOrderCompleted;
    }

    public void Dispose()
    {
        _resourceDiscovery.ResourceDiscovered -= OnResourceDiscovered;

        _roverBase.ResourceDelivered -= OnResourceDelivered;
        _moneyCollector.MoneyCollected -= OnMoneyCollected;

        _order.Completed -= OnOrderCompleted;
    }

    public void StartOrder()
    {
        if (State != GameState.WaitingForStart)
            return;

        BeginOrder();
    }

    public void Pause()
    {
        if (State != GameState.Running)
            return;

        SuspendGameplay();

        ChangeState(GameState.Paused);
    }

    public void Resume()
    {
        if (State != GameState.Paused && State != GameState.ResourceDiscovery)
            return;

        _rover.SetSoundsEnabled(true);

        Time.timeScale = 1f;
        _playerInputReader.EnableGameplayInput();

        ChangeState(GameState.Running);
    }

    public void Restart()
    {
        _levelPopulation.DespawnAll();
        _baseMoneySpawner.DespawnAll();

        _order.Reset();
        _rover.ResetState();

        BeginOrder();
    }

    public void Next()
    {
        if (State != GameState.Completed)
            return;

        YG2.InterstitialAdvShow();

        _sceneNavigator.LoadScene(_config.NextSceneID);
    }

    public void Exit()
    {
        _levelPopulation.DespawnAll();
        _baseMoneySpawner.DespawnAll();

        Time.timeScale = 1f;
        _playerInputReader.DisableGameplayInput();

        _sceneNavigator.LoadScene(SceneID.MainMenu);
    }

    private void BeginOrder()
    {
        _levelPopulation.SpawnInitial();
        _remainingMoneyBonus = 0;

        _terrainTrackMask.ClearMask();
        _playerInputReader.EnableGameplayInput();

        Time.timeScale = 1f;

        _rover.SetSoundsEnabled(true);

        ChangeState(GameState.Running);
    }

    private void OnResourceDiscovered()
    {
        if (State != GameState.Running)
            return;

        SuspendGameplay();

        _sfxPlayer.Play(SFXID.Succsess);

        ChangeState(GameState.ResourceDiscovery);
    }

    private void OnResourceDelivered(CargoData cargoData)
    {
        _order.ApplyDelivery(cargoData);
    }

    private void OnMoneyCollected(int value)
    {
        _wallet.Add(value);
    }

    private void OnOrderCompleted()
    {
        _remainingMoneyBonus = _baseMoneySpawner.GetRemainingWorth();
        _totalProgress += _order.TotalDeliveredValue;

        YG2.SetLeaderboard("TotalProgress", _totalProgress);

        _wallet.Add(_remainingMoneyBonus);

        _saveService.GameData.LevelCompletionData.MarkCompleted(_config.SceneID);
        _saveService.SaveGameData(_wallet.Value, _totalProgress, _rover.GetUpgradeData());

        _baseMoneySpawner.DespawnAll();

        SuspendGameplay();

        LevelCompleted?.Invoke(_remainingMoneyBonus, _totalProgress);

        _sfxPlayer.Play(SFXID.Win);

        ChangeState(GameState.Completed);
    }

    private void ChangeState(GameState state)
    {
        if (State == state)
            return;

        State = state;
        StateChanged?.Invoke(State);
    }

    private void SuspendGameplay()
    {
        _rover.SetSoundsEnabled(false);
        _playerInputReader.DisableGameplayInput();
        Time.timeScale = 0f;
    }
}
