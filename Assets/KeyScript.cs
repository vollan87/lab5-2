using UnityEngine;

public class KeyScript : MonoBehaviour, IInteractable   //скрипт, описывающий взаимодействие с ключём
{
    [SerializeField] Key key;   //описание ключа

    public string getDescription()
    {
        return key.description;
    }

    public void interact(PlayerScript player)
    {
        player.inventory.addKey(key);
        Destroy(gameObject);
    }
}
