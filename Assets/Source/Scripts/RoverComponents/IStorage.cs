public interface IStorage
{
    float MaxCapacity { get; }
    float CurrentResourcesMass { get; }
    int CurrentResourcesValue { get; }

    public CargoData GetCargoSnapshot();
    bool TryAdd(ResourceConfig config);
    void Clear();
}
