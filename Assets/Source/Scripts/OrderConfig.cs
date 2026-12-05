using UnityEngine;

[CreateAssetMenu]
public class OrderConfig : ScriptableObject
{
    public int RequiredProgress;
    public int TargetValue;
    public string Name;
    public string DescriptionKey;
    public string ObjectiveKey;
    public int RewardedAdValue;
    public SceneID NextSceneID;
}
