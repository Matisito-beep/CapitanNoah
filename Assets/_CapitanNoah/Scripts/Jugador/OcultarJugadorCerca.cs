using System.Collections.Generic;
using UnityEngine;

// Oculta al Capitan cuando la camara queda demasiado cerca de el

public class OcultarJugadorCerca : MonoBehaviour
{
    public Transform jugador;
    public float alturaCentro = 0.4f;
    public float distanciaMinima = 0.6f;

    private readonly List<Renderer> renderers = new List<Renderer>();
    private bool oculto = false;

    void Start()
    {
        if (jugador == null)
        {
            GameObject obj = GameObject.FindGameObjectWithTag("Player");
            if (obj != null) jugador = obj.transform;
        }
        if (jugador == null) return;

        // Modelo, espada y escudo
        foreach (Renderer r in jugador.GetComponentsInChildren<Renderer>(true))
        {
            if (r is SkinnedMeshRenderer || r is MeshRenderer)
                if (r.GetComponentInParent<EstrellasMareo>() == null)
                    renderers.Add(r);
        }
    }

    void LateUpdate()
    {
        if (jugador == null) return;

        Vector3 centro = jugador.position + Vector3.up * alturaCentro;
        bool debeOcultar = Vector3.Distance(transform.position, centro) < distanciaMinima;
        if (debeOcultar == oculto) return;

        oculto = debeOcultar;
        foreach (Renderer r in renderers)
            if (r != null) r.enabled = !oculto;
    }
}