using System;
using UnityEngine;

[Serializable]
public class GameSaveData
{
    [SerializeField] private int _walletValue;
    [SerializeField] private int _totalProgress;
    [SerializeField] private UpgradeData _upgradeData;
    [SerializeField] private ResourceDiscoveryData _resourceDiscoveryData;

    public int WalletValue => _walletValue;
    public int TotalProgress => _totalProgress;
    public UpgradeData UpgradeData => _upgradeData;
    public ResourceDiscoveryData ResourceDiscoveryData => _resourceDiscoveryData;

    public GameSaveData(int walletValue, int totalProgress, UpgradeData upgradeData, ResourceDiscoveryData resourceDiscoveryData)
    {
        _walletValue = walletValue;
        _totalProgress = totalProgress;
        _upgradeData = upgradeData;
        _resourceDiscoveryData = resourceDiscoveryData;
    }

    public void UpdateProgress(int walletValue, int totalProgress, UpgradeData upgradeData)
    {
        _walletValue = walletValue;
        _totalProgress = totalProgress;
        _upgradeData = upgradeData;
    }
}