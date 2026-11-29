using System.Collections;
using UnityEngine;

// Fundido de entrada y salida para los textos de una cinemática.
// Se usa con una pista "Activation Track" del Timeline: cuando el Timeline activa el objeto,
// el texto aparece de a poco; antes de que termine "duracion", desaparece de a poco.
// La duración del clip de activación en el Timeline debe ser igual a "duracion".
[RequireComponent(typeof(CanvasGroup))]
public class FundidoTexto : MonoBehaviour
{
    public float duracion = 5f;
    public float tiempoEntrada = 0.8f;
    public float tiempoSalida = 0.8f;

    private CanvasGroup grupo;

    void Awake()
    {
        grupo = GetComponent<CanvasGroup>();
    }

    void OnEnable()
    {
        // En el editor (vista previa del Timeline) se muestra completo para poder acomodarlo
        if (!Application.isPlaying) { if (grupo != null) grupo.alpha = 1f; return; }
        StopAllCoroutines();
        StartCoroutine(_Fundido());
    }

    IEnumerator _Fundido()
    {
        grupo.alpha = 0f;
        float t = 0f;
        while (t < duracion)
        {
            t += Time.unscaledDeltaTime;
            float entrada = tiempoEntrada > 0f ? Mathf.Clamp01(t / tiempoEntrada) : 1f;
            float salida = tiempoSalida > 0f ? Mathf.Clamp01((duracion - t) / tiempoSalida) : 1f;
            grupo.alpha = Mathf.Min(entrada, salida);
            yield return null;
        }
        grupo.alpha = 0f;
    }
}