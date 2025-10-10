using UnityEditor.Timeline;
using UnityEngine;
public class CameraMovement : MonoBehaviour
{
    public float sensibilidadMouse = 100f;
    public Transform cuerpoJugador;
    public float limiteRotacionX;
    public float limiteRotacionZ;
    float rotacionX = 0f;
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }
    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X") * sensibilidadMouse * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * sensibilidadMouse * Time.deltaTime;
        rotacionX -= mouseY;

        rotacionX = Mathf.Clamp(rotacionX, -limiteRotacionX, limiteRotacionZ);
        transform.localRotation = Quaternion.Euler(rotacionX, 0f, 0f);
        cuerpoJugador.Rotate(Vector3.up * mouseX);
    }
}
