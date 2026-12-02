using TMPro;
using UnityEngine;
using Zenject;

public class WalletView : MonoBehaviour
{
    [Inject] private Wallet _wallet;
    [Inject] private LocalizationService _localization;
    [SerializeField] private TextMeshProUGUI _text;
    [SerializeField] private string _name = "";
    [SerializeField] private string _separator = " ";

    private string _cahchedText;

    private void Awake()
    {
        _cahchedText = _localization.Get(_name) + _separator + "{0}";
    }

    private void OnEnable()
    {
        _wallet.ValueChanged += OnValueChanged;
        OnValueChanged(_wallet.Value);
    }

    private void OnDisable()
    {
        _wallet.ValueChanged -= OnValueChanged;
    }

    private void OnValueChanged(int value)
    {
        _text.SetText(_cahchedText, value);
    }
}