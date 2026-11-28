using UnityEngine;
using UnityEngine.Events;


public class ObjetivoGolpe : MonoBehaviour
{
    public EstadisticasPersonaje estadisticas;
    public float danioRecibido = 0f;

    // Para reacciones extra conectadas en el Inspector
    public UnityEvent<float> alSerGolpeado;
    // Se invoca con la duración del mareo cuando un golpe deja "dizzy"
    public UnityEvent<float> alSerMareado;

    public bool estaVivo => estadisticas == null || estadisticas.estaVivo;

    void Reset()
    {
        if (estadisticas == null)
            estadisticas = GetComponentInParent<EstadisticasPersonaje>();
    }

    void Awake()
    {
        if (estadisticas == null)
            estadisticas = GetComponentInParent<EstadisticasPersonaje>();
    }

    public void RecibirGolpe(float danio)
    {
        RecibirGolpe(danio, 0f);
    }

    public void RecibirGolpe(float danio, float duracionMareo)
    {
        if (estaVivo == false) return;

        bool defendiendo = estadisticas != null && estadisticas.defendiendo;

        danioRecibido = danio;
        alSerGolpeado.Invoke(danio);

        if (estadisticas != null)
            estadisticas.CalcularDanio(danio);

        // Si sigue vivo, no se estaba cubriendo y el golpe marea: queda dizzy
        if (duracionMareo > 0f && defendiendo == false && estaVivo == true)
            alSerMareado.Invoke(duracionMareo);
    }
}