using UnityEngine;
using UnityEngine.Playables;
using Zenject;

public class LevelSelector : MonoBehaviour
{
    [SerializeField] private LevelCard[] _levelCards;

    [Inject] private SceneNavigator _sceneNavigator;
    [Inject] private SaveService _saveService;

    private void OnEnable()
    {
        for (int i = 0; i < _levelCards.Length; i++)
        {
            _levelCards[i].StartLevelRequested += OnStartLevelRequested;
        }

        RefreshCards();
    }

    private void OnDisable()
    {
        for (int i = 0; i < _levelCards.Length; i++)
        {
            _levelCards[i].StartLevelRequested -= OnStartLevelRequested;
        }
    }

    public void RefreshCards()
    {
        int progress = _saveService.GameData.TotalProgress;

        for (int i = 0; i < _levelCards.Length; i++)
        {
            bool available = progress >= _levelCards[i].RequiredProgress;
            bool completed = _saveService.GameData.LevelCompletionData.IsCompleted(_levelCards[i].SceneID);

            _levelCards[i].RefreshInfo(available, progress, completed);
        }
    }

    private void OnStartLevelRequested(SceneID sceneID)
    {
        _sceneNavigator.LoadScene(sceneID);
    }
}