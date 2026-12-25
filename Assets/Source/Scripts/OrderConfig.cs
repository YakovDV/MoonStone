using UnityEngine;

[CreateAssetMenu]
public class OrderConfig : ScriptableObject
{
    [SerializeField] private bool _showTutorial = false;
    public bool ShowTutorial => _showTutorial;

    public int RequiredProgress;
    public int TargetValue;
    public string Name;
    public RectTransform LevelThumbnailPrefab;
    public string DescriptionKey;
    public string ObjectiveKey;
    public int RewardedAdValue;
    public SceneID SceneID;
    public SceneID NextSceneID;
}