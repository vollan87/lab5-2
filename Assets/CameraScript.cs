using UnityEngine;
using UnityEngine.AI;
public class CameraScript : MonoBehaviour   //камера, следующая за персонажем
{
    [SerializeField] Transform player;      //ссылка на персонажа за которым нужно следовать

   
    [SerializeField] Vector3 offset = new Vector3(0, 1, 0);

void LateUpdate()
{
    transform.position = player.position + offset;
}
}