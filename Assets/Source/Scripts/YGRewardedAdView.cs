using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class YGRewardedAdView : MonoBehaviour
{
    [SerializeField] private Button _rewardedAdButton;
    [SerializeField] private TextMeshProUGUI _amountText;
    [SerializeField] private string _additionalText;

    private string _cahchedText;

    public event Action RewardedAdRequested;


    private void Awake()
    {
        _cahchedText = _additionalText + "{0}";
    }

    private void OnEnable()
    {
        _rewardedAdButton.onClick.AddListener(RequestRewardedAd);
    }

    private void OnDisable()
    {
        _rewardedAdButton.onClick.RemoveListener(RequestRewardedAd);
    }

    public void SetAmount(int amount)
    {
        _amountText.SetText(_cahchedText, amount);
    }

    private void RequestRewardedAd()
    {
        RewardedAdRequested?.Invoke();
    }
}