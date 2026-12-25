using UnityEngine;

[CreateAssetMenu]
public class OrderConfig : ScriptableObject
{
    [SerializeField] private bool _showTutorial = false;
    public bool ShowTutorial => _showTutorial;

    [Header("Order goals")]
    public int RequiredProgress;
    public bool IsRequiredResource;
    public ResourceType RequiredResourceType;
    public int TargetValue;

    [Header("Info")]
    public string Name;
    public RectTransform LevelThumbnailPrefab;
    public string DescriptionKey;
    public string ObjectiveKey;
    public int RewardedAdValue;
    public SceneID SceneID;
    public SceneID NextSceneID;
}