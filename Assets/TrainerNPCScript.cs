using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class TrainerNPCScript : MonoBehaviour, IInteractable    //скрипт, описывающий поведение NPC тренера
{
    [SerializeField] Stat statAdded;        //параметр, который добавляет тренер
    [TextArea]
    [SerializeField] string description;    //описание NPC
    [TextArea]
    [SerializeField] string message;        //сообщение, произносимое NPC

    [SerializeField] DialoguePanelScript dialogue;  //ссылка на окно диалога

    public string getDescription()
    {
        return description;
    }

    public void interact(PlayerScript player)   //демонстрация диалога при взаимодействии
    {
        dialogue.setText(message);
        dialogue.getButton().onClick.RemoveAllListeners();
        dialogue.getButton().onClick.AddListener(() => onDialogueEnd(player));
        dialogue.gameObject.SetActive(true);
    }

    public void onDialogueEnd(PlayerScript player)  //при нажатии кнопки завершения диалога
    {
        player.stats.addStat(statAdded);            //увеличение параметра игрока
        dialogue.gameObject.SetActive(false);       //выключение диалогового окна
    }

    private void OnTriggerExit(Collider other)      //если игрок отошёл от NPC
    {
        if (other.CompareTag("Player"))
            dialogue.gameObject.SetActive(false);
    }
}