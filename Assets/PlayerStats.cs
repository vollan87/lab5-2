using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class PlayerStats : MonoBehaviour    //скрипт, описывающий параметры игрока
{
    [SerializeField] List<Stat> stats = new List<Stat>();   //список параметров

    public UnityEvent<int> onStatsChange;                   //событие, генерируемое при изменении параметра

    private void Start()
    {
        onStatsChange?.Invoke(findStatByType(StatType.Strength).statValue);
    }

    public void addStat(Stat stat)  //добавление числового значения параметра
    {
        findStatByType(stat.statType).statValue += stat.statValue;
        onStatsChange?.Invoke(findStatByType(StatType.Strength).statValue);
    }

    public bool checkStat(Stat stat)    //проверка параметра
    {
        if (findStatByType(stat.statType).statValue >= stat.statValue)
            return true;

        return false;
    }

    Stat findStatByType(StatType statType)  //поиск параметра по его типу
    {
        foreach (Stat stat in stats)
        {
            if (stat.statType == statType)
                return stat;
        }

        return null;
    }
}