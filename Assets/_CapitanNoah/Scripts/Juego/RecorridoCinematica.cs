using System.Collections;
using UnityEngine;

// Mueve un objeto (la moto de la intro) desde donde esta en la escena hasta un punto de destino.
public class RecorridoCinematica : MonoBehaviour
{
    public Transform destino;
    public float duracion = 2.5f;
    public float frenado = 2.5f;

    private Vector3 posicionInicial;
    private Quaternion rotacionInicial;
    private bool guardado = false;

    void Awake()
    {
        GuardarInicio();
    }

    void OnEnable()
    {
        if (!Application.isPlaying || destino == null) return;
        GuardarInicio();
        transform.SetPositionAndRotation(posicionInicial, rotacionInicial);
        StopAllCoroutines();
        StartCoroutine(_Recorrer());
    }

    private void GuardarInicio()
    {
        if (guardado) return;
        posicionInicial = transform.position;
        rotacionInicial = transform.rotation;
        guardado = true;
    }

    IEnumerator _Recorrer()
    {
        float t = 0f;
        while (t < duracion)
        {
            t += Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(t / duracion);
            float suave = 1f - Mathf.Pow(1f - k, frenado); 
            transform.position = Vector3.Lerp(posicionInicial, destino.position, suave);
            transform.rotation = Quaternion.Slerp(rotacionInicial, destino.rotation, suave);
            yield return null;
        }
        transform.SetPositionAndRotation(destino.position, destino.rotation);
    }
}