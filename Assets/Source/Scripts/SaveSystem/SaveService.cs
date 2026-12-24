public class SaveService
{
    private GameSaveData _gameSaveData;
    private SettingsSaveData _settingsSaveData;
    private ISaveStorage _saveStorage;
    private readonly UpgradeData _initialUpgradeData;

    public GameSaveData GameData => _gameSaveData;

    public SaveService(GameSaveData initialData, SettingsSaveData settingsSaveData)
    {
        _gameSaveData = initialData;
        _settingsSaveData = settingsSaveData;

        _initialUpgradeData = initialData.UpgradeData.Copy();
    }

    public void Initialize(ISaveStorage saveStorage)
    {
        _saveStorage = saveStorage;

        if (saveStorage.TryLoad(out GameSaveData gameData, out SettingsSaveData settingsSaveData))
        {
            _gameSaveData = gameData;
            _settingsSaveData = settingsSaveData;
        }
    }

    public void SaveGameData(int walletValue, int totalProgress, UpgradeData upgradeData)
    {
        _gameSaveData.UpdateProgress(walletValue, totalProgress, upgradeData);

        Save();
    }

    public void SaveAudioSettings(AudioSettingsSaveData data)
    {
        _settingsSaveData.SetAudioSettings(data);

        Save();
    }

    public void Save()
    {
        _saveStorage.Save(_gameSaveData, _settingsSaveData);
    }

    public void ResetProgress()
    {
        _gameSaveData = new GameSaveData(0, 0, _initialUpgradeData.Copy(), new ResourceDiscoveryData(), new());

        Save();
    }

    public AudioSettingsSaveData LoadAudioSettingsData()
    {
        return _settingsSaveData.AudioSettingsSaveData;
    }
}