using UnityEngine;
using TMPro;

public class InfoPanelScript : MonoBehaviour    //скрипт, описывающий работу информационной панели
{
    [SerializeField] TMP_Text keys;             //текстовое поле для отображения количества ключей

    public void updateKeys(int keys)
    {
        this.keys.text = keys.ToString();
    }
}
 