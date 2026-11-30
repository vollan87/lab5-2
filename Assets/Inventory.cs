using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class Inventory : MonoBehaviour  //скрипт, отвечающий за манипуляции с ключами
{
    [SerializeField] List<Key> keys = new List<Key>();  //список ключей имеющихся у игрока

    public UnityEvent<int> onInventoryChange;           //событие, генерируемое когда количество ключей изменяется

    private void Start()
    {
        onInventoryChange?.Invoke(keys.Count);
    }

    public void addKey(Key key)                         //добавление ключа
    {
        keys.Add(key);
        onInventoryChange?.Invoke(keys.Count);
    }

        public bool hasKey(Key key)     //проверка наличия ключа (без удаления)
    {
        foreach (Key k in keys)
        {
            if (k.keyType == key.keyType)
                return true;
        }

        return false;
    }

    public bool removeKey(Key key)                      //удаление ключа
    {
        if (keys.Count <= 0) return false;

        for (int i = 0; i < keys.Count; i++)
        {
            if (keys[i].keyType == key.keyType)         //если в инвентаре есть ключ требуемого типа
            {
                keys.RemoveAt(i);
                onInventoryChange?.Invoke(keys.Count);

                return true;
            }
        }

        return false;
    }
}