using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{

    public AudioSource audioSource;
    public AudioClip sonidoGameOver;
    public AudioClip sonidoGol;
    public AudioClip silbatoInicial;

    public TextMeshProUGUI textoTiempoGameOver;
    public TextMeshProUGUI textoTiempoGanar;

    public static GameManager instancia;
    private bool juegoTerminado = false;
    private float tiempoSupervivencia = 0f;

    public TextMeshProUGUI timerText;
    public GameObject panelGameOver;

    void Awake()
    {
        instancia = this;
    }

    void Start()
    {
        audioSource.PlayOneShot(silbatoInicial);
    }

    void Update()
    {
        if (!juegoTerminado)
        {
            tiempoSupervivencia += Time.deltaTime;
            int segundos = (int)tiempoSupervivencia % 60;
            int minutos = (int)tiempoSupervivencia / 60;
            timerText.text = string.Format("{0:00}:{1:00}", minutos, segundos);
        }
    }

    public void GameOver()
    {
        if (juegoTerminado) return;
        juegoTerminado = true;
        audioSource.PlayOneShot(sonidoGameOver);
        panelGameOver.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        textoTiempoGameOver.text = "Tiempo: " + timerText.text;
    }

    public void Reiniciar()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    public GameObject panelGanar;

    public void Ganar()
    {
        if (juegoTerminado) return;
        juegoTerminado = true;
        audioSource.PlayOneShot(sonidoGol);
        panelGanar.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        textoTiempoGanar.text = "Tiempo: " + timerText.text;
    }

    public void Salir()
    {
        SceneManager.LoadScene("MainMenu");
    }
}