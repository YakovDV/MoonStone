using System;
using UnityEngine;
using YG;

public class YgSaveSynchronizer : IDisposable
{
    private readonly SaveService _saveService;
    private readonly ISaveStorage _saveStorage;
    private readonly SettingsInitializer _settingsInitializer;

    private SavesYG _previousSaves;
    private bool _isInitialized;

    public YgSaveSynchronizer(SaveService saveService, ISaveStorage saveStorage, SettingsInitializer settingsInitializer)
    {
        _saveService = saveService;
        _saveStorage = saveStorage;
        _settingsInitializer = settingsInitializer;
    }

    public void Initialize()
    {
        if (_isInitialized)
            return;

        _previousSaves = YG2.saves;
        YG2.onGetSDKData += Synchronize;

        _isInitialized = true;
    }

    private void Synchronize()
    {
        if (ReferenceEquals(_previousSaves, YG2.saves))
            return;

        _previousSaves = YG2.saves;

        if (_saveStorage.TryLoad(out _, out _) == false)
        {
            Debug.LogWarning("YG saves synchronization failed");
            return;
        }

        _saveService.Initialize(_saveStorage);
        _settingsInitializer.Initialize();

        Debug.Log("YG saves synchronized");
    }

    public void Dispose()
    {
        YG2.onGetSDKData -= Synchronize;
    }
}
