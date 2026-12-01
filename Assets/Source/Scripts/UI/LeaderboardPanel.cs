using System;
using UnityEngine;
using UnityEngine.UI;
using YG;

public class LeaderboardPanel : UIPanel
{
    [SerializeField] private Button _returnButton;
    [SerializeField] private Button _authButton;

    [SerializeField] private Vector2 _returnPositionWithAuth;
    [SerializeField] private Vector2 _returnPositionWithoutAuth;

    public event Action ReturnRequested;

    private void OnEnable()
    {
        _returnButton.onClick?.AddListener(RequestReturn);
        _authButton.onClick?.AddListener(RequestAuthorization);

        YG2.onGetSDKData += UpdateButtons;
        UpdateButtons();
    }

    private void OnDisable()
    {
        _returnButton.onClick?.RemoveListener(RequestReturn);
        _authButton.onClick?.RemoveListener(RequestAuthorization);

        YG2.onGetSDKData -= UpdateButtons;
    }

    private void RequestReturn()
    {
        ReturnRequested?.Invoke();
    }

    private void RequestAuthorization()
    {
        YG2.OpenAuthDialog();
    }

    private void UpdateButtons()
    {
        bool isAuthorized = YG2.player.auth;

        _authButton.gameObject.SetActive(!isAuthorized);

        _returnButton.GetComponent<RectTransform>().anchoredPosition = isAuthorized ? _returnPositionWithAuth : _returnPositionWithoutAuth;
    }
}