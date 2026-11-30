using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class LeverScript : MonoBehaviour, IInteractable //скрипт, описывающий работу рычага
{
    [TextArea]
    [SerializeField] string description;    //описание рычага

    public UnityEvent onPool;               //событие, генерируемое при первом взаимодействии с рычагом

    bool used = false;                      //состояние рычага (использован/не использован)

    Animator animator;

    private void Start() => animator = GetComponent<Animator>();

    public string getDescription()
    {
        return description;
    }

    public void interact(PlayerScript player)   //при взаимодействии с рычагом
    {
        if (!used)
        {
            animator.SetBool("pulled", true);
            used = true;
        }
    }

    public void onAnimationEnd()    //при завершении анимации поворота рычага (вызывается событием анимации)
    {
        onPool?.Invoke();
    }
}