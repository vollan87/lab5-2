using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class QuestNPCScript : MonoBehaviour, IInteractable  //скрипт, описывающий работу NPC, выполняющего задание
{
    [SerializeField] int questID;                           //уникальный номер задания
    [TextArea]
    [SerializeField] string description;                    //описание NPC
    [TextArea]
    [SerializeField] string messageIfQuestNotTaken;         //сообщение, демонстрируемое если задание не взято
    [TextArea]
    [SerializeField] string messageIfQuestTaken;            //сообщение, демонстрируемое если задание взято

    [SerializeField] DialoguePanelScript dialogue;          //ссылка на панель диалога

    public UnityEvent onQuestComplete;                      //событие, генерируемое при выполнении задания

    public string getDescription()
    {
        return description;
    }

    public void interact(PlayerScript player)               //метод взаимодействия
    {
        if (player.questLog.getQuestID() == questID)        //если у игрока взято задание, и номер этого задания совпадает с требуемым
        {
            dialogue.setText(messageIfQuestTaken);
            dialogue.getButton().onClick.RemoveAllListeners();
            dialogue.getButton().onClick.AddListener(() => onDialogueEnd(player));
        } else
        {
            dialogue.setText(messageIfQuestNotTaken);
            dialogue.getButton().onClick.RemoveAllListeners();
            dialogue.getButton().onClick.AddListener(() => questComplete(player));
        }
        dialogue.gameObject.SetActive(true);
    }

    public void onDialogueEnd(PlayerScript player)          //действия, выполняемые при завершении диалога
    {
        player.questLog.completeQuest(questID);
        onQuestComplete?.Invoke();
        dialogue.gameObject.SetActive(false);
    }

    public void questComplete(PlayerScript player)          //действия, выполняемые при завершении задания
    {
        dialogue.gameObject.SetActive(false);
    }

    private void OnTriggerExit(Collider other)              //действия, выполняемые если игрок отошёл от NPC
    {
        if (other.CompareTag("Player"))
            dialogue.gameObject.SetActive(false);
    }
}