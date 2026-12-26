using UnityEngine;

[CreateAssetMenu]
public class OrderConfig : ScriptableObject
{
    [SerializeField] private bool _showTutorial = false;

    public bool IsRequiredResource => _requiredResource != null;

    public bool ShowTutorial => _showTutorial;

    [Header("Order goals")]
    public int RequiredProgress;
    public int TargetValue;
    [SerializeField] private ResourceConfig _requiredResource;
    public ResourceConfig RequiredResource => _requiredResource;

    [Header("Info")]
    public string Name;
    public RectTransform LevelThumbnailPrefab;
    public string DescriptionKey;
    public string ObjectiveKey;
    public int RewardedAdValue;
    public SceneID SceneID;
    public SceneID NextSceneID;
}