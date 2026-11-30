using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class InteractorScript : MonoBehaviour   //скрипт, отвечающий за взаимодейтвие игрока и окружения
{
    [SerializeField] PlayerScript player;       //ссылка на скрипт, описывающий игрока
    [SerializeField] TMP_Text messageText;      //ссылка на поле для отображения описания объекта

    IInteractable interactable = null;          //ссылка на интерфейс взаимодействия с объектом

    private void OnTriggerEnter(Collider other) //если триггер начал пересечение
    {
        if (other.CompareTag("Interactable"))   //триггер игрока контактирует с обектом, с которым возможно взаимодействие
        {
            interactable = other.GetComponent<IInteractable>();     //получить ссылку на интерфейс взаимодействия

            if (interactable != null) messageText.text = interactable.getDescription();   //получить описание объекта
        }
    }

    private void OnTriggerExit(Collider other)  //если триггер завершил пересечение с интерактивным объектом
    {
        if (other.CompareTag("Interactable"))
        {
            interactable = null;
            messageText.text = "";
        }
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.E))     //если нажата левая кнопка мыши или E
        {
            if (interactable != null)                                       //если есть ссылка на интерфейс взаимодействия
            {
                if ((interactable as UnityEngine.Object) == false)          //если объект уничтожен
                    interactable = null;
                else
                    interactable.interact(player);                          //взаимодействовать с обектом
            }
        }
    }
}