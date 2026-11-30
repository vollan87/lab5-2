using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class QuestLogScript : MonoBehaviour //скрипт, отвечающий за задания полученные игроком
{
    [SerializeField] Quest activeQuest = null;  //активное задание

    public UnityEvent<string> onQuestChange;    //событие, генерируемое при изменении задания

    private void Start()
    {
        if (activeQuest == null)
            onQuestChange?.Invoke("");
        else
            onQuestChange?.Invoke(activeQuest.questDescription);
    }

    public bool setActiveQuest(Quest quest) //установка задания в качестве активного
    {
        if (activeQuest == null)
        {
            activeQuest = quest;
            onQuestChange?.Invoke(activeQuest.questDescription);

            return true;
        }

        return false;
    }

    public bool completeQuest(int questID)  //завершение задания
    {
        if (activeQuest != null)
            if (activeQuest.questID == questID)
            {
                activeQuest = null;
                onQuestChange?.Invoke("");
                return true;
            }

        return false;
    }

    public int getQuestID() //получение уникального номера задания
    {
        if (activeQuest == null) return -1;

        return activeQuest.questID;
    }
}