using UnityEngine;
public interface IInteractable  //интерфейс взаимодействия с обьектами
{
    public void interact(PlayerScript player);  //метод взаимодействия
    public string getDescription();             //метод получения описание объекта
}