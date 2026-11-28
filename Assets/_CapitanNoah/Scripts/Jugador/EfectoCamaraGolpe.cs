using System.Collections;
using Unity.Cinemachine;
using UnityEngine;


public class EfectoCamaraGolpe : MonoBehaviour
{
    [Header("Referencias")]
    public CinemachineCamera camaraJugador;
   
    public Arma armaJugador;
    
    public ObjetivoGolpe objetivoJugador;

    [Header("Zoom")]
    
    public float zoomAlGolpear = 8f;
    
    public float zoomAlRecibir = 4f;
    public float duracionEntrada = 0.06f;
    public float duracionSalida = 0.25f;

    private float fovBase;
    private Coroutine rutina;

    void Reset()
    {
        camaraJugador = GetComponent<CinemachineCamera>();
    }

    void Awake()
    {
        if (camaraJugador == null) camaraJugador = GetComponent<CinemachineCamera>();
        if (camaraJugador != null) fovBase = camaraJugador.Lens.FieldOfView;
    }

    void OnEnable()
    {
        if (armaJugador != null) armaJugador.alGolpear.AddListener(AlGolpear);
        if (objetivoJugador != null) objetivoJugador.alSerGolpeado.AddListener(AlRecibirGolpe);
    }

    void OnDisable()
    {
        if (armaJugador != null) armaJugador.alGolpear.RemoveListener(AlGolpear);
        if (objetivoJugador != null) objetivoJugador.alSerGolpeado.RemoveListener(AlRecibirGolpe);

        if (camaraJugador != null) camaraJugador.Lens.FieldOfView = fovBase;
    }

    private void AlGolpear(ObjetivoGolpe golpeado) { ZoomGolpe(zoomAlGolpear); }

    private void AlRecibirGolpe(float danio) { ZoomGolpe(zoomAlRecibir); }

    public void ZoomGolpe(float cantidad)
    {
        if (camaraJugador == null || cantidad <= 0f) return;
        if (rutina != null) StopCoroutine(rutina);
        rutina = StartCoroutine(_ZoomGolpe(cantidad));
    }

    IEnumerator _ZoomGolpe(float cantidad)
    {
        float fovObjetivo = fovBase - cantidad;


        // Acercar rápido
        float inicio = camaraJugador.Lens.FieldOfView;
        for (float t = 0f; t < duracionEntrada; t += Time.unscaledDeltaTime)
        {
            camaraJugador.Lens.FieldOfView = Mathf.Lerp(inicio, fovObjetivo, t / duracionEntrada);
            yield return null;
        }
        camaraJugador.Lens.FieldOfView = fovObjetivo;

        // Volver suave
        for (float t = 0f; t < duracionSalida; t += Time.unscaledDeltaTime)
        {
            float k = t / duracionSalida;
            camaraJugador.Lens.FieldOfView = Mathf.Lerp(fovObjetivo, fovBase, 1f - (1f - k) * (1f - k));
            yield return null;
        }
        camaraJugador.Lens.FieldOfView = fovBase;
        rutina = null;
    }
}