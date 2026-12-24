using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class GameSaveData
{
    [SerializeField] private int _walletValue;
    [SerializeField] private int _totalProgress;
    [SerializeField] private UpgradeData _upgradeData;
    [SerializeField] private ResourceDiscoveryData _resourceDiscoveryData;
    [SerializeField] private LevelCompletionData _levelCompletionData;

    public int WalletValue => _walletValue;
    public int TotalProgress => _totalProgress;
    public UpgradeData UpgradeData => _upgradeData;
    public ResourceDiscoveryData ResourceDiscoveryData => _resourceDiscoveryData;
    public LevelCompletionData LevelCompletionData => _levelCompletionData;

    public GameSaveData(int walletValue, int totalProgress, UpgradeData upgradeData, ResourceDiscoveryData resourceDiscoveryData, LevelCompletionData levelCompletionData)
    {
        _walletValue = walletValue;
        _totalProgress = totalProgress;
        _upgradeData = upgradeData;
        _resourceDiscoveryData = resourceDiscoveryData;
        _levelCompletionData = levelCompletionData;
    }

    public void UpdateProgress(int walletValue, int totalProgress, UpgradeData upgradeData)
    {
        _walletValue = walletValue;
        _totalProgress = totalProgress;
        _upgradeData = upgradeData;
    }
}

[Serializable]
public class LevelCompletionData
{
    [SerializeField] private List<SceneID> _levels = new();

    public void MarkCompleted(SceneID id)
    {
        if (_levels.Contains(id) == false)
            _levels.Add(id);
    }

    public bool IsCompleted(SceneID id)
    {
        return _levels.Contains(id);
    }
}