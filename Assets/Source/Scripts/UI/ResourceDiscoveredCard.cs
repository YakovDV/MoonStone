using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class ResourceDiscoveredCard : UIPanel
{
    [Inject] private LocalizationService _localization;

    [SerializeField] private PanelAnimation _discoveryPanelAnimation;

    [SerializeField] private Image _resourceIcon;

    [SerializeField] private TextMeshProUGUI _resourceName;
    [SerializeField] private TextMeshProUGUI _resourceTier;
    [SerializeField] private TextMeshProUGUI _resourceMass;
    [SerializeField] private TextMeshProUGUI _resourceCost;

    [SerializeField] private Button _continue;

    public event Action ContinueRequested;

    private void OnEnable()
    {
        _continue.onClick?.AddListener(RequestContinue);
    }

    private void OnDisable()
    {
        _continue.onClick?.RemoveListener(RequestContinue);
    }

    public void ShowCard(ResourceConfig resourceConfig)
    {
        _resourceIcon.sprite = resourceConfig.Sprite;

        _resourceName.text = _localization.Get(resourceConfig.NameKey);
        _resourceTier.text = resourceConfig.Tier.ToString();
        _resourceMass.text = resourceConfig.Mass.ToString();
        _resourceCost.text = resourceConfig.Value.ToString();

        _discoveryPanelAnimation.Show();
    }

    private void RequestContinue()
    {
        Debug.Log("Continue from resourceCard requested");
        ContinueRequested?.Invoke();
    }
}