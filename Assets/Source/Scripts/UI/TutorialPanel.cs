using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class TutorialPanel : UIPanel
{
    [Inject] private LocalizationService _localization;

    [SerializeField] private TutorialPage _keyboardPage;
    [SerializeField] private TutorialPage _touchPage;
    [SerializeField] private TutorialPage[] _commonPages;

    [SerializeField] private TutorialVideoPlayer _videoPlayer;

    [SerializeField] private Button _leftButton;
    [SerializeField] private Button _rightButton;

    [SerializeField] private TextMeshProUGUI _description;
    [SerializeField] private TextMeshProUGUI _leftButtonLabel;
    [SerializeField] private TextMeshProUGUI _rightButtonLabel;

    private int _currentPageIndex;
    private TutorialPage[] _pages;

    private bool IsFirstPage => _currentPageIndex == 0;
    private bool IsLastPage => _currentPageIndex == _pages.Length - 1;

    public event Action ExitRequested;

    private void Awake()
    {
        _pages = new TutorialPage[_commonPages.Length + 1];

        _pages[0] = Application.isMobilePlatform ? _touchPage : _keyboardPage;
        _commonPages.CopyTo(_pages, 1);
    }

    private void OnEnable()
    {
        _leftButton.onClick.AddListener(OnLeftButtonClicked);
        _rightButton.onClick.AddListener(OnRightButtonClicked);
    }

    private void OnDisable()
    {
        _leftButton.onClick.RemoveListener(OnLeftButtonClicked);
        _rightButton.onClick.RemoveListener(OnRightButtonClicked);
    }

    protected override void OnOpened()
    {
        ShowPage(0);
    }

    protected override void OnClosed()
    {
        _videoPlayer.Stop();
    }

    private void OpenNextPage()
    {
        ShowPage(_currentPageIndex + 1);
    }

    private void OpenPreviousPage()
    {
        ShowPage(_currentPageIndex - 1);
    }

    private void ShowPage(int index)
    {
        if (index < 0 || index >= _pages.Length)
            return;

        _currentPageIndex = index;

        TutorialPage page = _pages[index];

        _description.text = _localization.Get(page.DescriptionKey);
        _videoPlayer.Play(page.VideoFileName);

        UpdateNavigation();
    }

    private void UpdateNavigation()
    {
        _leftButtonLabel.text = _localization.Get(IsFirstPage ? "Skip" : "Previous");
        _rightButtonLabel.text = _localization.Get(IsLastPage ? "Continue" : "Next");
    }

    private void OnLeftButtonClicked()
    {
        if (IsFirstPage)
            RequestExit();
        else
            OpenPreviousPage();
    }

    private void OnRightButtonClicked()
    {
        if (IsLastPage)
            RequestExit();
        else
            OpenNextPage();
    }

    private void RequestExit()
    {
        _videoPlayer.Stop();
        ExitRequested?.Invoke();
    }
}

[Serializable]
public class TutorialPage
{
    [SerializeField] private string _descriptionKey;
    [SerializeField] private string _videoFileName;

    public string DescriptionKey => _descriptionKey;
    public string VideoFileName => _videoFileName;
}
