using UnityEngine;

public class Balon : MonoBehaviour
{
    public float fuerzaChute = 12f;
    public float distanciaChute = 2f;
    private Rigidbody rb;
    private Transform jugador;

    public AudioSource audioSource;
    public AudioClip sonidoChute;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        jugador = GameObject.FindGameObjectWithTag("Player").transform;

        float x = Random.Range(-10f, 10f);
        float z = Random.Range(10f, 14f);
        transform.position = new Vector3(x, 0.5f, z);
    }

    void Update()
    {
        float distancia = Vector3.Distance(transform.position, jugador.position);

        if (distancia < distanciaChute && Input.GetKeyDown(KeyCode.E))
        {
            audioSource.PlayOneShot(sonidoChute);
            Vector3 direccion = (jugador.forward + Vector3.up * 0.3f).normalized;
            rb.linearVelocity = Vector3.zero;
            rb.AddForce(direccion * fuerzaChute, ForceMode.Impulse);
        }
    }
}