using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class DoorWithoutHandleScript : MonoBehaviour    //скрипт, описывающий работу двери открываемой рычагом
{
    Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    public void doorOpen()
    {
        animator.SetBool("isOpen", true);
    }

    public void doorClose()
    {
        animator.SetBool("isOpen", false);
    }
}