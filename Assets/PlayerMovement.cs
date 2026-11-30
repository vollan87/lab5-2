using UnityEngine;
using UnityEngine.AI;
public class PlayerMovement : MonoBehaviour //скрипт, отвечающий за перемещение игрока
{
    NavMeshAgent agent;
    LineRenderer lr;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        lr = GetComponent<LineRenderer>();
    }

    void Update()
    {
        lr.SetPosition(0, transform.position);
        lr.SetPosition(1, transform.position + agent.velocity); //визуализация вектора скорости персонажа

        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");

        
        Vector3 dest = /*transform.TransformDirection*/(new Vector3(x, 0, z).normalized) + transform.position;

        agent.SetDestination(dest);
    }
}