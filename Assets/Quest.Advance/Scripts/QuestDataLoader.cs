using System;
using UnityEngine;

public static class QuestDataLoader
{
    public const string ResourceName = "quests";
    
    public static QuestEntry[] Load()
    {
        var asset = Resources.Load<TextAsset>(ResourceName);
        if (asset == null)
        {
            return Array.Empty<QuestEntry>();
        }

        if (string.IsNullOrWhiteSpace(asset.text))
        {
            return Array.Empty<QuestEntry>();
        }

        var db = JsonUtility.FromJson<QuestDatabase>(asset.text);
        if (db == null || db.questdata == null)
        {
            return Array.Empty<QuestEntry>();
        }

        return db.questdata;
    }
}

[Serializable]
public class QuestDatabase
{
    public QuestEntry[] questdata;
}

[Serializable]
public class QuestEntry
{
    public string questName;
    public int xpGained;
    public int rewardCoins;
}