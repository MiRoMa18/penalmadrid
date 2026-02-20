using UnityEngine;

public class Enemy : MonoBehaviour
{
    private Transform jugador;
    public float velocidad = 3f;
    private Animator anim;
    private Rigidbody rb;

    void Start()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();
        jugador = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        Vector3 direccion = (jugador.position - transform.position).normalized;
        direccion.y = 0;

        transform.position += direccion * velocidad * Time.deltaTime;
        transform.LookAt(new Vector3(jugador.position.x, transform.position.y, jugador.position.z));

        anim.SetFloat("velocidadZ", 1f);
    }
    void OnCollisionEnter(Collision col)
        {
            if (col.gameObject.CompareTag("Player"))
            {
                GameManager.instancia.GameOver();
            }
        }
}