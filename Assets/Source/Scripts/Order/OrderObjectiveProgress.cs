public readonly struct OrderObjectiveProgress
{
    public OrderObjectiveType Type { get; }
    public int Current { get; }
    public int Required { get; }

    public bool IsSatisfied => Current >= Required;

    public OrderObjectiveProgress(OrderObjectiveType type, int current, int required)
    {
        Type = type;
        Current = current;
        Required = required;
    }
}