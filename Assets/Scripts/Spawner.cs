using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject enemigoPrefab;
    public Transform jugador;
    public float tiempoEntreSpawns = 3f;

    // Límites del área de penalti (deben coincidir con ScenarioBuilder)
    private const float AREA_ANCHO = 40.32f;
    private const float AREA_LARGO = 16.5f;
    private const float MARGEN = 2f; // margen para no spawnear en los bordes exactos

    private float timer = 0f;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= tiempoEntreSpawns)
        {
            SpawnEnemigo();
            timer = 0f;
        }
    }

    void SpawnEnemigo()
    {
        // Spawnear en una posición aleatoria dentro del área de penalti
        float x = Random.Range(-AREA_ANCHO / 2f + MARGEN, AREA_ANCHO / 2f - MARGEN);
        float z = Random.Range(MARGEN, AREA_LARGO - MARGEN);

        // Evitar spawnear encima del jugador (mínimo 5 unidades de distancia)
        Vector3 posCandidata = new Vector3(x, 0, z);
        if (jugador != null && Vector3.Distance(posCandidata, jugador.position) < 5f)
        {
            // Intentar al lado opuesto del jugador en el área
            x = -x;
            posCandidata = new Vector3(x, 0, z);
        }

        Instantiate(enemigoPrefab, posCandidata, Quaternion.identity);
    }
}