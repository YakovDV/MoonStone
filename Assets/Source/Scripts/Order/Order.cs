using System;

public class Order
{
    private readonly OrderObjective _objective;
    private readonly DeliveryStatistics _statistics = new();

    public OrderObjectiveProgress ObjectiveProgress { get; private set; }

    public int TotalDeliveredValue => _statistics.TotalDeliveredValue;
    public bool IsCompleted => ObjectiveProgress.IsSatisfied;

    public event Action<OrderObjectiveProgress> ProgressChanged;
    public event Action Completed;

    public Order(OrderConfig config)
    {
        _objective = config.Objective;

        if (_objective == null || _objective.IsValid() == false)
            throw new ArgumentException("Invalid order objective.", nameof(config));

        ObjectiveProgress = _objective.Evaluate(_statistics);
    }

    public void ApplyDelivery(CargoData cargoData)
    {
        if (IsCompleted)
            return;

        _statistics.RegisterDelivery(cargoData);

        ObjectiveProgress = _objective.Evaluate(_statistics);

        ProgressChanged?.Invoke(ObjectiveProgress);

        if (IsCompleted)
            Completed?.Invoke();
    }

    public void Reset()
    {
        _statistics.Reset();

        ObjectiveProgress = _objective.Evaluate(_statistics);

        ProgressChanged?.Invoke(ObjectiveProgress);
    }
}
