using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class HeavyDoorScript : MonoBehaviour, IInteractable //скрипт, опичывающий работу двери, проверяющей параметр игрока
{
    [SerializeField] Stat requiredStat;     //параметр, необходимый для открытия двери

    [TextArea]
    [SerializeField] string description;    //описание двери

    [SerializeField] Animator animator;

    public string getDescription()
    {
        return description + " Необходимо " + requiredStat.statValue + " " + requiredStat.statName + ".";
    }

    public void interact(PlayerScript player)       //метод, описывающий взаимодействие
    {
        if (player.stats.checkStat(requiredStat))   //если параметр прошёл проверку
            animator.SetBool("isOpen", true);
    }
}