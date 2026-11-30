using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class QuestUIScript : MonoBehaviour              //скрипт, описывающий работу UI текущего задания
{
    [SerializeField] TMP_Text questDescription;         //описание задания

    public void updateQuestDescription(string description)  //обновление информации о задании
    {
        questDescription.text = description;
    }
}