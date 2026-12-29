using UnityEngine;
using Zenject;

public class MainMenu : MonoBehaviour
{
    [Inject] private SceneNavigator _sceneNavigator;
    [Inject] private MusicPlayer _musicPlayer;

    [SerializeField] private PanelSwitcher _panelSwitcher;

    [SerializeField] private MainMenuPanel _mainMenuPanel;
    [SerializeField] private LevelSelectPanel _levelSelectPanel;
    [SerializeField] private LevelSelector _levelSelector;
    [SerializeField] private SettingsPanel _settingPanel;
    [SerializeField] private LeaderboardPanel _leaderboardPanel;

    private void Start()
    {
        _musicPlayer.Play(MusicID.AmbientVersion);
        _panelSwitcher.Show(ScreenID.MainMenu);
    }

    private void OnEnable()
    {
        _mainMenuPanel.StartRequested += OnStartRequested;
        _mainMenuPanel.LeaderboardRequested += OnLeaderboardRequested;
        _mainMenuPanel.SettingsRequested += OnSettingsRequested;

        _levelSelectPanel.ReturnRequested += OnReturnRequested;
        _settingPanel.ReturnRequested += OnReturnRequested;
        _leaderboardPanel.ReturnRequested += OnReturnRequested;
    }

    private void OnDisable()
    {
        _mainMenuPanel.StartRequested -= OnStartRequested;
        _mainMenuPanel.LeaderboardRequested -= OnLeaderboardRequested;
        _mainMenuPanel.SettingsRequested -= OnSettingsRequested;

        _levelSelectPanel.ReturnRequested -= OnReturnRequested;
        _settingPanel.ReturnRequested -= OnReturnRequested;
        _leaderboardPanel.ReturnRequested -= OnReturnRequested;
    }

    private void OnStartRequested()
    {
        _levelSelector.RefreshCards();
        _panelSwitcher.Show(ScreenID.LevelSelection);
    }

    private void OnLeaderboardRequested()
    {
        _panelSwitcher.Show(ScreenID.Leaderboard);
    }

    private void OnSettingsRequested()
    {
        _panelSwitcher.Show(ScreenID.Settings);
    }

    private void OnReturnRequested()
    {
        _panelSwitcher.Show(ScreenID.MainMenu);
    }
}
