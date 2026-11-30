using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class DialoguePanelScript : MonoBehaviour    //скрипт диалоговой панели
{
    [SerializeField] TMP_Text text;                 //ссылка на текст сообщения
    [SerializeField] Button button;                 //ссылка на кнопку завершения диалога

    public void setText(string message) //установка текста
    {
        text.text = message;
    }

    public Button getButton()   //получение ссылки на кнопку
    {
        return button;
    }
}