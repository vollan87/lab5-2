using UnityEngine;

[CreateAssetMenu(menuName = "SObjects/Quest")]
public class Quest : ScriptableObject   //скриптуемый объект, описывающий задание
{
    public int questID;                 //уникальный номер задания
    [TextArea]
    public string questDescription;     //описание задания
}