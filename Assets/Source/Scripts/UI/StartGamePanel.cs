using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class StartGamePanel : UIPanel
{
    private const string OrderRequiredKey = "required";

    [SerializeField] private TextMeshProUGUI _orderNumber;
    [SerializeField] private RectTransform _thumbnailContainer;

    [SerializeField] private TextMeshProUGUI _orderGoal;
    [SerializeField] private string _goalSeparator = " ";

    [SerializeField] private TextMeshProUGUI _description;
    [SerializeField] private TextMeshProUGUI _objectiveDetail;

    [SerializeField] private GameObject _resourceSlot;
    [SerializeField] private Image _requiredResourceIcon;

    [SerializeField] private Button _startButton;

    [Inject] private LocalizationService _localization;

    private RectTransform _currentThumbnail;

    private OrderConfig _config;

    public event Action StartRequested;

    private void OnEnable()
    {
        _startButton?.onClick.AddListener(RequestStart);
    }

    private void Start()
    {
        Initialize();
    }

    private void OnDisable()
    {
        _startButton?.onClick.RemoveListener(RequestStart);
    }

    [Inject]
    private void Construct(OrderConfig config)
    {
        _config = config;
    }

    private void Initialize()
    {
        _orderNumber.SetText(_localization.Get(_config.Name));
        _description.SetText(_localization.Get(_config.DescriptionKey));
        _objectiveDetail.SetText(_localization.Get(_config.ObjectiveKey));

        SetThumbnail(_config.LevelThumbnailPrefab);
        SetOrderGoal();
    }

    private void SetOrderGoal()
    {
        OrderObjective objective = _config.Objective;
        bool requiresResource = objective.Type == OrderObjectiveType.ResourceCount;

        _resourceSlot.SetActive(requiresResource);

        if (requiresResource)
        {
            ResourceConfig resource = objective.RequiredResource;
            string resourceName = _localization.Get(resource.NameKey);

            _requiredResourceIcon.sprite = resource.Sprite;
            _orderGoal.SetText($"{resourceName}{_goalSeparator}×{objective.RequiredResourceCount}");
            return;
        }

        string required = _localization.Get(OrderRequiredKey);
        _orderGoal.SetText($"{required}{_goalSeparator}{objective.RequiredDeliveryValue}");
    }

    private void RequestStart()
    {
        StartRequested?.Invoke();
    }

    private void SetThumbnail(RectTransform prefab)
    {
        if (_currentThumbnail != null)
        {
            _currentThumbnail.gameObject.SetActive(false);
            Destroy(_currentThumbnail.gameObject);
        }

        _currentThumbnail = Instantiate(prefab, _thumbnailContainer, false);
    }
}