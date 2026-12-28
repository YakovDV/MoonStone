using TMPro;
using UnityEngine;
using Zenject;

public class ProgressView : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _text;
    [SerializeField] private char _separator = '/';
    [SerializeField] private string _name;
    [SerializeField] private ProgressBar _progressBar;

    private Order _order;

    [Inject]
    public void Construct(Order order)
    {
        _order = order;
    }

    private void OnEnable()
    {
        _order.ProgressChanged += OnProgressChanged;
        Render(_order.ObjectiveProgress, false);
    }

    private void OnDisable()
    {
        _order.ProgressChanged -= OnProgressChanged;
    }

    private void OnProgressChanged(OrderObjectiveProgress progress)
    {
        bool animate = progress.Current > 0 && !progress.IsSatisfied;
        Render(progress, animate);
    }

    private void Render(OrderObjectiveProgress progress, bool animate)
    {
        int current = Mathf.Clamp(progress.Current, 0, progress.Required);
        _text.SetText($"{_name}{current}{_separator}{progress.Required}");
        _progressBar.SetNormalizedValue((float)current / progress.Required, animate);
    }
}