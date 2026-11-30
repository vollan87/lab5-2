using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class QuestDoorScript : MonoBehaviour, IInteractable //скрипт, описывающий взаимодействие с дверью, открываемой по заданию
{
    [SerializeField] Quest quest;           //задание, выдаваемое дверью
    [TextArea]
    [SerializeField] string description;    //описание двери
    [SerializeField] Animator animator;

    bool questGiven = false;                //выдано ли задание

    public string getDescription()
    {
        return description;
    }

    public void interact(PlayerScript player)
    {
        if (questGiven == false)                                        //если задание не выдано
            if (player.questLog.setActiveQuest(quest))                  //если удалось выдать задание
                questGiven = true;
    }

    public void doorOpen()
    {
        animator.SetBool("isOpen", true);
    }
}