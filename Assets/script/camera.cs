using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class camera : MonoBehaviour
{
    public float mouseSensitivity = 200f;  // Чувствительность мыши
    public Transform playerBody;  // Ссылка на тело игрока (или любой объект, к которому прикреплена камера
    private float xRotation = 0f;




    void Start()
    {
        // Скрываем и блокируем курсор
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        // Получаем движение мыши
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        // Регулируем вращение по оси X (вверх-вниз)
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -50f, 50f);  // Ограничиваем вращение камеры по вертикали

        // Вращаем камеру вверх-вниз
        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // Вращаем тело игрока влево-вправо
        playerBody.Rotate(Vector3.up * mouseX);



    }
}
