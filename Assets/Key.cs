using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

[CreateAssetMenu(menuName = "SObjects/Key")]
public class Key : ScriptableObject     //скриптуемый объект, описывающий ключ
{
    public KeyType keyType;             //тип ключа
    [TextArea]
    public string description;          //описание ключа
}