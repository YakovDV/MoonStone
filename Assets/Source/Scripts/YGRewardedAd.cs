using UnityEngine;
using YG;
using Zenject;

public class YGRewardedAd : MonoBehaviour
{
    private const string RewardId = "Currency";

    [SerializeField] private YGRewardedAdView _ygRewardedAdView;
    [Inject] private Wallet _wallet;
    [Inject] private OrderConfig _orderConfig;

    private bool _isRewardAvailable = true;

    private void Start()
    {
        _ygRewardedAdView.SetAmount(_orderConfig.RewardedAdValue);
    }

    private void OnEnable()
    {
        _ygRewardedAdView.RewardedAdRequested += OnRewardedAdRequested;
        YG2.onCloseRewardedAdv += OnRewardedAdFinished;
        YG2.onErrorRewardedAdv += OnRewardedAdFinished;
    }

    private void OnDisable()
    {
        _ygRewardedAdView.RewardedAdRequested -= OnRewardedAdRequested;
        YG2.onCloseRewardedAdv -= OnRewardedAdFinished;
        YG2.onErrorRewardedAdv -= OnRewardedAdFinished;
    }

    private void OnRewardedAdRequested()
    {
        if (!_isRewardAvailable || YG2.nowAdsShow)
            return;

        _isRewardAvailable = false;
        YG2.RewardedAdvShow(RewardId, GiveReward);
    }

    private void GiveReward()
    {
        _wallet.Add(_orderConfig.RewardedAdValue);
    }

    private void OnRewardedAdFinished()
    {
        _isRewardAvailable = true;
    }
}
