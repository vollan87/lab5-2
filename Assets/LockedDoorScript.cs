using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class LockedDoorScript : MonoBehaviour, IInteractable    //скрипт, описывающий взаимодействие с запертой дверью
{
    [SerializeField] Key requiredKey;       //описание ключа, необходимого для открытия двери
    [TextArea]
    [SerializeField] string description;    //описание двери

    [SerializeField] Animator animator;

    public string getDescription()
    {
        return description;
    }

    public void interact(PlayerScript player)
    {
        if (player.inventory.removeKey(requiredKey))    //если удалось удалить ключ нужного типа из инвентаря
            animator.SetBool("isOpen", true);
    }
}