using UnityEngine;
using YG;
using Zenject;

public class GameBootstrap : MonoBehaviour
{
    [Inject] private SaveService _saveService;
    [Inject] private ISaveStorage _saveStorage;
    [Inject] private SettingsInitializer _settingsInitializer;
    [Inject] private SceneNavigator _sceneNavigator;
    [Inject] private YgSaveSynchronizer _saveSynchronizer;

    [SerializeField] private int _targetFramerate = -1;

    private void Awake()
    {
        Application.targetFrameRate = _targetFramerate;
    }

    private void Start()
    {
        YG2.onGetSDKData += InitializeSaveData;

        if (YG2.isSDKEnabled)
            InitializeSaveData();
    }

    private void InitializeSaveData()
    {
        YG2.onGetSDKData -= InitializeSaveData;

        _saveService.Initialize(_saveStorage);

        Debug.Log($"Loaded TotalProgress: {_saveService.GameData.TotalProgress}");

        _settingsInitializer.Initialize();
        _saveSynchronizer.Initialize();

        _sceneNavigator.LoadScene(SceneID.MainMenu, YG2.GameReadyAPI);
    }
}
