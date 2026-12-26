using UnityEngine;

[CreateAssetMenu(fileName = "ResourceData", menuName = "Moon Stone/Resource data", order = 51)]
public class ResourceConfig : ScriptableObject
{
    [SerializeField] private ResourceType _resourceType;

    [SerializeField] private int _value;
    [SerializeField] private float _mass;
    [SerializeField] private int _tier;

    [SerializeField] private Sprite _sprite;

    [SerializeField] private string _nameKey;

    public ResourceType Type => _resourceType;

    public int Value => _value;
    public float Mass => _mass;
    public int Tier => _tier;

    public Sprite Sprite => _sprite;

    public string NameKey => _nameKey;
}

public enum ResourceType
{
    Common = 0,
    Heavy = 1,
    Superdense = 2,
    Anomalous = 3,
    Moonstone = 4,
}