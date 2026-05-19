using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class QuestUIHandler : MonoBehaviour
{
    public QuestService _questsService;
    
    [Header("Quest row")]
    [SerializeField] TextMeshProUGUI questNameText;
    [SerializeField] TextMeshProUGUI questXpRewardText;
    [SerializeField] TextMeshProUGUI questCoinRewardText;
    [Header("Totals")]
    [SerializeField] TextMeshProUGUI totalXpText;
    [SerializeField] TextMeshProUGUI totalCoinText;
    [Header("Actions")]
    [SerializeField] Button completeButton;

    private void Start()
    {
        completeButton.onClick.AddListener(_questsService.CompleteCurrentQuest);
        _questsService.OnQuestChanged += UpdateUI;
    }

    void UpdateUI()
    {
        questNameText.text = _questsService.currentQuest.questName;
        questXpRewardText.text = _questsService.currentQuest.xpGained.ToString();
        questCoinRewardText.text = _questsService.currentQuest.rewardCoins.ToString();
        
        totalCoinText.text = $"Coin : {_questsService.coinValue.ToString()}";
        totalXpText.text = $"XP : {_questsService.xpValues.ToString()}";
    }
}
