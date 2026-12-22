using System;
using UnityEngine;

[Serializable]
public struct UpgradeData
{
    [SerializeField] private UpgradeEntry[] _upgrades;

    public UpgradeData(UpgradeEntry[] upgrades)
    {
        if (upgrades == null)
        {
            _upgrades = Array.Empty<UpgradeEntry>();
            return;
        }

        _upgrades = new UpgradeEntry[upgrades.Length];
        Array.Copy(upgrades, _upgrades, upgrades.Length);
    }

    public UpgradeData Copy()
    {
        return new UpgradeData(_upgrades);
    }

    public bool TryGetLevel(UpgradeType type, out int level)
    {
        level = 0;

        if (_upgrades == null)
            return false;

        foreach (UpgradeEntry entry in _upgrades)
        {
            if (entry.Type != type)
                continue;

            level = entry.Level;
            return true;
        }

        return false;
    }
}

[Serializable]
public struct UpgradeEntry
{
    [SerializeField] private UpgradeType _type;
    [SerializeField] private int _level;

    public UpgradeType Type => _type;
    public int Level => _level;

    public UpgradeEntry(UpgradeType type, int level)
    {
        _type = type;
        _level = level;
    }
}