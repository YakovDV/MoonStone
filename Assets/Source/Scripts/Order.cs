using System;

public class Order
{
    private readonly bool _isRequiredResource;

    public int Progress { get; private set; }
    public int RequiredValue { get; }
    public ResourceType RequiredResource { get; }

    public bool IsCompleted { get; private set; }

    public event Action<float> ProgressChanged;
    public event Action Completed;

    public Order(OrderConfig config)
    {
        _isRequiredResource = config.IsRequiredResource;

        if (_isRequiredResource)
            RequiredResource = config.RequiredResource.Type;

        RequiredValue = config.TargetValue;
    }

    public void ApplyDelivery(CargoData cargoData)
    {
        if (IsCompleted)
            return;

        Progress += cargoData.TotalValue;

        IsCompleted = _isRequiredResource ? cargoData.Contains(RequiredResource) : Progress >= RequiredValue;

        ProgressChanged?.Invoke(Progress);

        if (IsCompleted)
            Completed?.Invoke();
    }

    public void Reset()
    {
        Progress = 0;
        IsCompleted = false;

        ProgressChanged?.Invoke(Progress);
    }
}