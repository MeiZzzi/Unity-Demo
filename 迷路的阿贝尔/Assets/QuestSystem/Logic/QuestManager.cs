using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class QuestManager : Singleton<QuestManager>
{
    private List<QuestData_SO> questDataList;

    private QuestManager()
    {
        questDataList = new();
    }

    public void AddQuest(QuestData_SO questData)
    {
        if (questDataList.Contains(questData))
            return;
        questDataList.Add(questData);
    }

    public void CompleteQuest(QuestData_SO questData)
    {
        if (!questDataList.Contains(questData))
            return;
        questDataList[questDataList.IndexOf(questData)].onQuestCompleted?.Invoke();
        questDataList.Remove(questData);
    }
}