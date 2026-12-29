using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu]
public class OrderConfig : ScriptableObject
{
    [SerializeField] private bool _showTutorial = false;

    [Header("Order")]
    [FormerlySerializedAs("RequiredProgress")]
    [SerializeField] private int _unlockProgressThreshold;

    [SerializeField] private OrderObjective _objective = new();

    [Header("Info")]
    public string Name;
    public RectTransform LevelThumbnailPrefab;
    public string DescriptionKey;
    public string ObjectiveKey;
    public int RewardedAdValue;
    public SceneID SceneID;
    public SceneID NextSceneID;
    public bool IsFinalOrder;
    public MusicID Soundtrack;

    public bool ShowTutorial => _showTutorial;
    public int UnlockProgressThreshold => _unlockProgressThreshold;
    public OrderObjective Objective => _objective;

    private void OnValidate()
    {
        if (_objective == null || _objective.IsValid() == false)
            Debug.LogError($"Invalid order objective in {name}", this);
    }
}
