using System.Collections;
using UnityEngine;


[RequireComponent(typeof(AudioSource))]
public class SonidosZombie : MonoBehaviour
{
    [Header("Clips")]
    public AudioClip[] grunidos;
    public AudioClip[] ataques;
    public AudioClip[] golpes;
    public AudioClip[] muertes;

    [Header("Gruñidos")]
    public float esperaMinimaGrunido = 3f;
    public float esperaMaximaGrunido = 8f;
    [Range(0f, 1f)] public float volumenGrunidos = 0.6f;

    [Header("Variacion")]
    public float pitchMinimo = 0.9f;
    public float pitchMaximo = 1.1f;

    [Header("Distancia")]
    public float distanciaMinima = 1f;
    public float distanciaMaxima = 15f;

    private AudioSource fuente;
    private ControladorZombie controlador;
    private EstadisticasPersonaje estadisticas;
    private Coroutine rutinaGrunidos;

    void Awake()
    {
        fuente = GetComponent<AudioSource>();
        fuente.playOnAwake = false;
        fuente.spatialBlend = 1f;
        fuente.rolloffMode = AudioRolloffMode.Linear;
        fuente.minDistance = distanciaMinima;
        fuente.maxDistance = distanciaMaxima;

        controlador = GetComponent<ControladorZombie>();
        estadisticas = GetComponent<EstadisticasPersonaje>();
    }

    void OnEnable()
    {
        if (controlador != null) controlador.eventos.alAtacar.AddListener(AlAtacar);
        if (estadisticas != null)
        {
            estadisticas.eventos.alRecibirDanio.AddListener(AlRecibirDanio);
            estadisticas.eventos.alMorir.AddListener(AlMorir);
        }
        rutinaGrunidos = StartCoroutine(_Grunir());
    }

    void OnDisable()
    {
        if (controlador != null) controlador.eventos.alAtacar.RemoveListener(AlAtacar);
        if (estadisticas != null)
        {
            estadisticas.eventos.alRecibirDanio.RemoveListener(AlRecibirDanio);
            estadisticas.eventos.alMorir.RemoveListener(AlMorir);
        }
    }

    IEnumerator _Grunir()
    {
        // Espera inicial al azar para que no gruñan todos al mismo tiempo
        yield return new WaitForSeconds(Random.Range(0.5f, esperaMaximaGrunido));
        while (true)
        {
            Reproducir(grunidos, volumenGrunidos);
            yield return new WaitForSeconds(Random.Range(esperaMinimaGrunido, esperaMaximaGrunido));
        }
    }

    private void AlAtacar() { Reproducir(ataques, 1f); }

    private void AlRecibirDanio(float danio) { Reproducir(golpes, 1f); }

    private void AlMorir()
    {
        if (rutinaGrunidos != null) StopCoroutine(rutinaGrunidos);
        fuente.Stop();
        Reproducir(muertes, 1f);
    }

    private void Reproducir(AudioClip[] clips, float volumen)
    {
        if (clips == null || clips.Length == 0) return;
        AudioClip clip = clips[Random.Range(0, clips.Length)];
        if (clip == null) return;
        fuente.pitch = Random.Range(pitchMinimo, pitchMaximo);
        fuente.PlayOneShot(clip, volumen);
    }
}