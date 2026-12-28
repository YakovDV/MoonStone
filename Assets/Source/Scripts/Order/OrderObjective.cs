using System;
using UnityEngine;

[Serializable]
public class OrderObjective
{
    [SerializeField] private OrderObjectiveType _type;

    [SerializeField, Min(1)] private int _requiredDeliveryValue = 1;

    [SerializeField] private ResourceConfig _requiredResource;
    [SerializeField, Min(1)] private int _requiredResourceCount = 1;

    public OrderObjectiveType Type => _type;
    public int RequiredDeliveryValue => _requiredDeliveryValue;
    public ResourceConfig RequiredResource => _requiredResource;
    public int RequiredResourceCount => _requiredResourceCount;

    public OrderObjectiveProgress Evaluate(DeliveryStatistics statistics)
    {
        switch (_type)
        {
            case OrderObjectiveType.DeliveryValue:
                return new OrderObjectiveProgress(_type, statistics.TotalDeliveredValue, _requiredDeliveryValue);
            case OrderObjectiveType.ResourceCount:
                return new OrderObjectiveProgress(_type, statistics.GetDeliveredCount(_requiredResource.Type), _requiredResourceCount);
            default:
                throw new ArgumentOutOfRangeException(nameof(_type));
        }
    }

    public bool IsValid()
    {
        switch (_type)
        {
            case OrderObjectiveType.DeliveryValue:
                return _requiredDeliveryValue > 0;
            case OrderObjectiveType.ResourceCount:
                return _requiredResource != null && _requiredResourceCount > 0;
            default:
                return false;
        }
    }
}
