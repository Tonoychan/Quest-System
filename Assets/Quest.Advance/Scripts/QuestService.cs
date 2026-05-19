using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class QuestService : MonoBehaviour
{
    QuestEntry[] _quests = Array.Empty<QuestEntry>();
    
    public IReadOnlyList<QuestEntry> AllQuests => _quests;

    private int numberOfQuestsCompleted=0;
    public QuestEntry currentQuest;

    public Action OnQuestChanged;

    public int xpValues, coinValue;
    
    public void Initialize(QuestEntry[] loaded)
    {
        _quests = loaded ?? Array.Empty<QuestEntry>();
        currentQuest = GetAt(numberOfQuestsCompleted);
        OnQuestChanged?.Invoke();
    }

    public void CompleteCurrentQuest()
    {
        numberOfQuestsCompleted += 1;
        coinValue += currentQuest.rewardCoins;
        xpValues += currentQuest.xpGained;
        currentQuest = GetAt(numberOfQuestsCompleted);
        OnQuestChanged?.Invoke();
    }

    public QuestEntry GetAt(int index) => _quests[index];
}