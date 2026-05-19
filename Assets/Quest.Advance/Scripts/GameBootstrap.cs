using UnityEngine;

public sealed class GameBootstrap : MonoBehaviour
{
    [SerializeField] QuestService questService;

    void Start()
    {
        var quests = QuestDataLoader.Load();
        questService.Initialize(quests);
    }
}