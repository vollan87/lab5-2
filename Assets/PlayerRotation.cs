using UnityEngine;
using UnityEngine.AI;
public class PlayerRotation : MonoBehaviour
{
    public Camera mainCamera;   //ссылка на камеру

    void Update()
    {
        Vector2 positionOnScreen = mainCamera.WorldToViewportPoint(transform.position); //получение позиции игрока в экранных координатах
        Vector2 mouseOnScreen = (Vector2)mainCamera.ScreenToViewportPoint(Input.mousePosition); //получение координат курсора мыши

        float angle = AngleBetweenTwoPoints(positionOnScreen, mouseOnScreen);   //вычисление угла поворота

        transform.rotation = Quaternion.Euler(new Vector3(0f, -angle-90, 0f)); //поворот игрока по направлению курсора мыши
    }

    float AngleBetweenTwoPoints(Vector2 a, Vector2 b)   //функция вычисления угла между двумя точками
    {
        return Mathf.Atan2(a.y - b.y, a.x - b.x) * Mathf.Rad2Deg;
    }
}