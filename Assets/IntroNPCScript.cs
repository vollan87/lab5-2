using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class IntroNPCScript : MonoBehaviour, IInteractable  //скрипт NPC, выдающего информацию
{
    [TextArea]
    [SerializeField] string description;    //описание NPC
    [TextArea]
    [SerializeField] string message;        //сообщение, выдаваемое NPC

    [SerializeField] DialoguePanelScript dialogue;  //ссылка на диалоговое окно

    public string getDescription()
    {
        return description;
    }

    public void interact(PlayerScript player)   //при взаимодействии с NPC
    {
        dialogue.setText(message);                                                              //установка сообщения
        dialogue.getButton().onClick.RemoveAllListeners();                                      //очистка списка обработчиков нажатия на кнопку
        dialogue.getButton().onClick.AddListener(() => dialogue.gameObject.SetActive(false));   //добавление обработчика нажатия на кнопку
        dialogue.gameObject.SetActive(true);                                                    //включение диалогового окна
    }

    private void OnTriggerExit(Collider other)  //закрытие окна диалога, если игрок отходит от NPC
    {
        if (other.CompareTag("Player"))
            dialogue.gameObject.SetActive(false);
    }
}