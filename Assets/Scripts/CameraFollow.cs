using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform objetivo;
    public float distancia = 4f;
    public float altura = 2f;
    public float sensibilidad = 3f;
    public float suavidad = 10f;

    private float rotacionX = 0f;
    private float rotacionY = 20f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void LateUpdate()
    {
        if (Cursor.lockState != CursorLockMode.Locked) return;
        rotacionX += Input.GetAxis("Mouse X") * sensibilidad;
        rotacionY -= Input.GetAxis("Mouse Y") * sensibilidad;
        rotacionY = Mathf.Clamp(rotacionY, 5f, 50f);

        Quaternion rotacion = Quaternion.Euler(rotacionY, rotacionX, 0);
        Vector3 posicionObjetivo = objetivo.position + Vector3.up * altura - rotacion * Vector3.forward * distancia;

        transform.position = Vector3.Lerp(transform.position, posicionObjetivo, suavidad * Time.fixedDeltaTime);
        transform.LookAt(objetivo.position + Vector3.up * altura);
    }
}