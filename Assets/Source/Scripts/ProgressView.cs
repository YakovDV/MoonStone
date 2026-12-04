using TMPro;
using UnityEngine;
using Zenject;

public class ProgressView : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _text;
    [SerializeField] private char _separator = '/';
    [SerializeField] private string _name;

    private Order _order;
    private float _goal;

    [Inject]
    public void Construct(Order order)
    {
        _order = order;
    }

    private void OnEnable()
    {
        _order.ProgressChanged += OnProgressChanged;

        _goal = _order.RequiredValue;

        OnProgressChanged(_order.Progress);
    }

    private void OnDisable()
    {
        _order.ProgressChanged -= OnProgressChanged;
    }

    private void OnProgressChanged(float value)
    {
        _text.text = $"{_name}{value.ToString()}{_separator}{_goal}";
    }
}