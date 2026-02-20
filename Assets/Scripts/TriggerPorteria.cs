using UnityEngine;

public class TriggerPorteria : MonoBehaviour
{
    void OnTriggerEnter(Collider col)
    {
        if (col.gameObject.name == "Balon")
        {
            GameManager.instancia.Ganar();
        }
    }
}