using System.Collections;
using UnityEngine;
using UnityEngine.Events;


[RequireComponent(typeof(Light))]
public class Relampagos : MonoBehaviour
{
    [Header("Frecuencia (segundos entre relámpagos)")]
    public float esperaMinima = 12f;
    public float esperaMaxima = 30f;

    [Header("Destello")]
    public float intensidadDestello = 2.5f;
    public Color colorDestello = new Color(0.85f, 0.9f, 1f, 1f);
    public int parpadeosMaximos = 3;

    [Header("Trueno")]
    public AudioClip[] truenos;
    
    public float retrasoTrueno = 0.8f;
    [Range(0f, 1f)] public float volumenTrueno = 0.8f;

    public UnityEvent alRelampago;

    private Light luz;
    private AudioSource fuente;
    private float intensidadBase;
    private Color colorBase;

    void Awake()
    {
        luz = GetComponent<Light>();
        intensidadBase = luz.intensity;
        colorBase = luz.color;

        fuente = GetComponent<AudioSource>();
        if (fuente == null) fuente = gameObject.AddComponent<AudioSource>();
        fuente.playOnAwake = false;
        fuente.spatialBlend = 0f; // se escucha igual en todo el mapa
    }

    void OnEnable() { StartCoroutine(_Ciclo()); }

    void OnDisable()
    {
        StopAllCoroutines();
        if (luz != null)
        {
            luz.intensity = intensidadBase;
            luz.color = colorBase;
        }
    }

    IEnumerator _Trueno()
    {
        yield return new WaitForSecondsRealtime(retrasoTrueno);
        AudioClip clip = truenos[Random.Range(0, truenos.Length)];
        if (clip != null)
        {
            fuente.pitch = Random.Range(0.9f, 1.05f);
            fuente.PlayOneShot(clip, volumenTrueno);
        }
    }

    IEnumerator _Ciclo()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(esperaMinima, esperaMaxima));
            yield return _Destello();
        }
    }


    public void Destello()
    {
        StartCoroutine(_Destello());
    }

    IEnumerator _Destello()
    {
        alRelampago.Invoke();
        if (truenos != null && truenos.Length > 0) StartCoroutine(_Trueno());

        int parpadeos = Random.Range(1, parpadeosMaximos + 1);
        for (int i = 0; i < parpadeos; i++)
        {
            luz.intensity = intensidadDestello * Random.Range(0.6f, 1f);
            luz.color = colorDestello;
            yield return new WaitForSecondsRealtime(Random.Range(0.04f, 0.1f));
            luz.intensity = intensidadBase;
            luz.color = colorBase;
            yield return new WaitForSecondsRealtime(Random.Range(0.05f, 0.2f));
        }
    }
}