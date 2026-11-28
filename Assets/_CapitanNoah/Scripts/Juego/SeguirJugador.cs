using UnityEngine;

// La lluvia sigue al jugador

public class SeguirJugador : MonoBehaviour
{
   
    public Transform objetivo;
    
    public float altura = 6f;

    void Start()
    {
        if (objetivo == null)
        {
            GameObject jugador = GameObject.FindGameObjectWithTag("Player");
            if (jugador != null) objetivo = jugador.transform;
        }
    }

    void LateUpdate()
    {
        if (objetivo == null) return;
        transform.position = new Vector3(objetivo.position.x, objetivo.position.y + altura, objetivo.position.z);
    }
}