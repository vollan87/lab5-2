using System;

public enum KeyType { GoldenKey, Artifact }           //типы ключей

public enum StatType { Strength }           //типы параметров персонажа

[Serializable]
public class Stat                           //структура, описывающая параметр персонажа
{
    public string statName;                 //название параметра
    public StatType statType;               //тип параметра
   [UnityEngine.Range(1, 100)]
public int statValue;                   //значение параметра

}