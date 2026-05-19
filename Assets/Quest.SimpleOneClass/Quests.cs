using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Quest.SimpleOneClass
{
    public class Quests : MonoBehaviour
    {
        [Header("UI")] public TextMeshProUGUI questName;
        public TextMeshProUGUI questXpRewardText;
        public TextMeshProUGUI questCoinRewardText;

        public TextMeshProUGUI totalXPText;
        public TextMeshProUGUI totalCoinText;

        [Header("UI/Buttons")] public Button completeButton;

        [Header("Debug Data/Current Quest")] public QuestData currentQuest;
        [Header("Debug Data/All Quest")] public QuestData[] allQuests;

        [Header("Debug/Variables")] public int numberOfQuestsCompleted;
        public int totalXP;
        public int totalCoin;



        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            LoadQuestData();
            SetQuest(numberOfQuestsCompleted);
            SetUI();
            completeButton.onClick.AddListener(CompleteQuestBtn);
        }

        private void SetQuest(int number)
        {
            currentQuest = number == 0 ? allQuests[0] : allQuests[number];
        }

        void SetUI()
        {
            questName.text = currentQuest.questName;
            questXpRewardText.text = currentQuest.rewardCoins.ToString();
            questCoinRewardText.text = currentQuest.rewardCoins.ToString();
            totalXPText.text = totalXP.ToString();
            totalCoinText.text = totalCoin.ToString();
        }

        void CompleteQuestBtn()
        {
            totalXP += currentQuest.xpGained;
            totalCoin += currentQuest.rewardCoins;
            numberOfQuestsCompleted += 1;
            SetQuest(numberOfQuestsCompleted);
            SetUI();
        }

        void LoadQuestData()
        {
            TextAsset questData = Resources.Load("quests") as TextAsset;

            QuestData root = JsonUtility.FromJson<QuestData>(questData.text);
            allQuests = root.questdata;

            foreach (var data in allQuests)
            {
                Debug.Log("Quest: " + data.questName);
            }
        }
    }

    [System.Serializable]
    public class QuestData
    {
        public string questName;
        public int xpGained;
        public int rewardCoins;

        [HideInInspector] public QuestData[] questdata;
    }
}
