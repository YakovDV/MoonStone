using System.Collections.Generic;

public class DeliveryStatistics
{
    private readonly Dictionary<ResourceType, int> _deliveredResources = new();

    public int TotalDeliveredValue { get; private set; }

    public void RegisterDelivery(CargoData cargoData)
    {
        TotalDeliveredValue += cargoData.TotalValue;

        foreach (var pair in cargoData.ResourceCounts)
        {
            _deliveredResources[pair.Key] = GetDeliveredCount(pair.Key) + pair.Value;
        }
    }

    public int GetDeliveredCount(ResourceType type)
    {
        return _deliveredResources.TryGetValue(type, out int count) ? count : 0;
    }

    public void Reset()
    {
        TotalDeliveredValue = 0;
        _deliveredResources.Clear();
    }
}