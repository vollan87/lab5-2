using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class SimpleDoorScript : MonoBehaviour, IInteractable    //скрипт, описывающий взаимодействие с обычной дверью
{
    [TextArea]
    [SerializeField] string description;    //описание двери
    [SerializeField] bool isOpen = false;   //состояние двери (открыта/закрыта)
    [SerializeField] Animator animator;     //ссылка на аниматор

    private void Start()
    {
        animator.SetBool("isOpen", isOpen);
    }

    public void interact(PlayerScript player)   //при взаимодействии с дверью
    {
        isOpen = !isOpen;
        animator.SetBool("isOpen", isOpen);
    }

    public string getDescription()
    {
        return description;
    }
}