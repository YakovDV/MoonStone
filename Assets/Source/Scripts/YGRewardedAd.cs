using UnityEngine;
using YG;
using Zenject;

public class YGRewardedAd : MonoBehaviour
{
    private const string RewardId = "Currency";

    [SerializeField] private YGRewardedAdView _ygRewardedAdView;
    [SerializeField] private int _rewardAmount = 500;
    [Inject] private Wallet _wallet;

    private bool _isRewardAvailable = true;

    private void Start()
    {
        _ygRewardedAdView.SetAmount(_rewardAmount);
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
        _wallet.Add(_rewardAmount);
    }

    private void OnRewardedAdFinished()
    {
        _isRewardAvailable = true;
    }
}
