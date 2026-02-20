using UnityEngine;

public class SuperPlayerController : MonoBehaviour
{
    public float velocidad = 5f;
    public float fuerzaSalto = 7f;
    public Transform camara;
    private bool enSuelo = true;
    private Rigidbody rb;
    private Animator anim;
    private CapsuleCollider col;
    private float tiempoIgnorarSuelo = 0f;

    void Start()
    {
        rb   = GetComponent<Rigidbody>();
        anim = GetComponent<Animator>();
        col  = GetComponent<CapsuleCollider>();
    }

    private float h, v;

    void Update()
    {
        h = Input.GetAxis("Horizontal");
        v = Input.GetAxis("Vertical");

        anim.SetFloat("velocidadZ", new Vector2(h, v).magnitude);

        if (Input.GetKeyDown(KeyCode.Space) && enSuelo)
        {
            rb.AddForce(Vector3.up * fuerzaSalto, ForceMode.Impulse);
            enSuelo = false;
            tiempoIgnorarSuelo = 0.15f; // ignorar ground check 0.15s tras el salto
            anim.SetTrigger("saltar");
            anim.SetBool("enSuelo", false);
        }

        if (tiempoIgnorarSuelo > 0f)
            tiempoIgnorarSuelo -= Time.deltaTime;
    }

    void FixedUpdate()
    {
        // Ground check: solo activo cuando no estamos en el lapso post-salto
        if (tiempoIgnorarSuelo <= 0f)
        {
            float radio = col != null ? col.radius * 0.9f : 0.27f;
            float baseY = col != null ? col.center.y - col.height * 0.5f + radio : radio;
            Vector3 origen = transform.position + Vector3.up * baseY;

            Collider[] hits = Physics.OverlapSphere(origen, radio);
            bool tocaSuelo = false;
            foreach (var hit in hits)
            {
                if (hit != col) { tocaSuelo = true; break; }
            }

            if (tocaSuelo != enSuelo)
            {
                enSuelo = tocaSuelo;
                anim.SetBool("enSuelo", enSuelo);
            }
        }

        // Movimiento
        Vector3 direccionCamara = camara.forward * v + camara.right * h;
        direccionCamara.y = 0;
        direccionCamara.Normalize();

        Vector3 movimiento = direccionCamara * velocidad;
        rb.linearVelocity = new Vector3(movimiento.x, rb.linearVelocity.y, movimiento.z);

        if (direccionCamara != Vector3.zero)
        {
            Quaternion rotacionObjetivo = Quaternion.LookRotation(direccionCamara);
            transform.rotation = Quaternion.Slerp(transform.rotation, rotacionObjetivo, 10f * Time.deltaTime);
        }
    }
}