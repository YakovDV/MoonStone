using UnityEngine;

public class VirtualStickInput
{
    public Vector2 Value { get; private set; }
    public bool IsActive { get; private set; }

    public void SetInput(Vector2 value, bool isActive)
    {
        Value = value;
        IsActive = isActive;
    }
}