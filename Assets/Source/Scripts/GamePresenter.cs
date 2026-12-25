using UnityEngine;
using Zenject;

public class GamePresenter : MonoBehaviour
{
    [Inject] private Game _game;
    [Inject] private ResourceDiscovery _resourceDiscovery;

    [SerializeField] private PanelSwitcher _panelSwitcher;

    [SerializeField] private StartGamePanel _startGamePanel;
    [SerializeField] private HUDPanel _hudPanel;
    [SerializeField] private PausePanel _pausePanel;
    [SerializeField] private CompletePanel _completePanel;
    [SerializeField] private SettingsPanel _settingsPanel;
    [SerializeField] private ResourceDiscoveredCard _resourceDiscoveredCard;
    [SerializeField] private TutorialPanel _tutorialPanel;

    private void OnEnable()
    {
        _game.StateChanged += OnGameStateChanged;
        _game.LevelCompleted += OnLevelCompleted;

        _startGamePanel.StartRequested += OnStartRequested;
        _tutorialPanel.ExitRequested += _game.StartOrder;

        _hudPanel.PauseRequested += _game.Pause;
        _pausePanel.ResumeRequested += _game.Resume;

        _pausePanel.ExitRequested += _game.Exit;
        _pausePanel.SettingsRequested += OnSettingsRequested;

        _completePanel.RestartRequested += _game.Restart;
        _completePanel.ExitRequested += _game.Exit;
        _completePanel.NextRequested += _game.Next;

        _settingsPanel.ReturnRequested += OnSettingsReturnRequested;

        _resourceDiscoveredCard.ContinueRequested += OnDiscoveryContinueRequested;
    }

    private void Start()
    {
        OnGameStateChanged(_game.State);
    }

    private void OnDisable()
    {
        _game.StateChanged -= OnGameStateChanged;
        _game.LevelCompleted -= OnLevelCompleted;

        _startGamePanel.StartRequested += OnStartRequested;
        _tutorialPanel.ExitRequested += _game.StartOrder;

        _hudPanel.PauseRequested -= _game.Pause;
        _pausePanel.ResumeRequested -= _game.Resume;

        _pausePanel.ExitRequested -= _game.Exit;
        _pausePanel.SettingsRequested -= OnSettingsRequested;

        _completePanel.RestartRequested -= _game.Restart;
        _completePanel.ExitRequested -= _game.Exit;
        _completePanel.NextRequested -= _game.Next;

        _settingsPanel.ReturnRequested -= OnSettingsReturnRequested;

        _resourceDiscoveredCard.ContinueRequested -= OnDiscoveryContinueRequested;
    }

    private void OnSettingsRequested()
    {
        _panelSwitcher.Show(ScreenID.Settings);
    }

    private void OnSettingsReturnRequested()
    {
        _panelSwitcher.Show(ScreenID.Pause);
    }

    private void OnLevelCompleted(int bonus, int progress)
    {
        _completePanel.ShowResult(bonus, progress);
    }

    private void OnDiscoveryContinueRequested()
    {
        _resourceDiscovery.ConfirmDiscovery();

        if (_resourceDiscovery.HasPendingDiscoveries == true)
        {
            ShowCurrentDiscovery();
        }
        else
            _game.Resume();
    }

    private void ShowCurrentDiscovery()
    {
        _resourceDiscoveredCard.ShowCard(_resourceDiscovery.CurrentResource);
    }

    private void OnStartRequested()
    {
        if (_game.ShouldShowTutorial)
            _panelSwitcher.Show(ScreenID.TutorialPanel);
        else
            _game.StartOrder();
    }

    private void OnGameStateChanged(GameState state)
    {
        switch (state)
        {
            case GameState.WaitingForStart:
                _panelSwitcher.Show(ScreenID.LevelStartScreen);
                break;
            case GameState.Running:
                _panelSwitcher.Show(ScreenID.HUD);
                break;
            case GameState.Paused:
                _panelSwitcher.Show(ScreenID.Pause);
                break;
            case GameState.Completed:
                _panelSwitcher.Show(ScreenID.LevelComplete);
                break;
            case GameState.ResourceDiscovery:
                _panelSwitcher.ShowModal(ScreenID.ResourceDiscovery);
                ShowCurrentDiscovery();
                break;
        }
    }
}
