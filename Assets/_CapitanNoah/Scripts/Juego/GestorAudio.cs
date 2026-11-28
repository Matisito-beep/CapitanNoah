using System.Collections;
using UnityEngine;


public class GestorAudio : MonoBehaviour
{
    [Header("Ambiente")]
    public AudioClip ambiente;
    [Range(0f, 1f)] public float volumenAmbiente = 0.5f;

    [Header("Musica")]
    public AudioClip musica;
    public AudioClip musicaJefe;
    [Range(0f, 1f)] public float volumenMusica = 0.35f;
    public float duracionFundido = 2f;

    private AudioSource fuenteAmbiente;
    private AudioSource fuenteMusica;
    private Coroutine rutinaFundido;

    void Awake()
    {
        fuenteAmbiente = CrearFuente("Ambiente");
        fuenteMusica = CrearFuente("Musica");
    }

    void Start()
    {
        AudioListener.pause = false;

        if (ambiente != null)
        {
            fuenteAmbiente.clip = ambiente;
            fuenteAmbiente.volume = volumenAmbiente;
            fuenteAmbiente.Play();
        }
        if (musica != null) CambiarMusica(musica);

        PeleaJefe pelea = FindFirstObjectByType<PeleaJefe>();
        if (pelea != null) pelea.eventos.alComenzarPelea.AddListener(() => CambiarMusica(musicaJefe));

        GestorJuego juego = FindFirstObjectByType<GestorJuego>();
        if (juego != null)
        {
            juego.eventos.alGanar.AddListener(() => CambiarMusica(null));
            juego.eventos.alPerder.AddListener(() => CambiarMusica(null));
        }
    }

    // Cambia la música con un fundido
    public void CambiarMusica(AudioClip nueva)
    {
        if (rutinaFundido != null) StopCoroutine(rutinaFundido);
        rutinaFundido = StartCoroutine(_Fundido(nueva));
    }

    IEnumerator _Fundido(AudioClip nueva)
    {
        // Bajar la actual
        float inicio = fuenteMusica.volume;
        for (float t = 0f; t < duracionFundido && fuenteMusica.isPlaying; t += Time.unscaledDeltaTime)
        {
            fuenteMusica.volume = Mathf.Lerp(inicio, 0f, t / duracionFundido);
            yield return null;
        }
        fuenteMusica.Stop();
        if (nueva == null) yield break;

        // Subir la nueva
        fuenteMusica.clip = nueva;
        fuenteMusica.volume = 0f;
        fuenteMusica.Play();
        for (float t = 0f; t < duracionFundido; t += Time.unscaledDeltaTime)
        {
            fuenteMusica.volume = Mathf.Lerp(0f, volumenMusica, t / duracionFundido);
            yield return null;
        }
        fuenteMusica.volume = volumenMusica;
    }

    private AudioSource CrearFuente(string nombre)
    {
        GameObject go = new GameObject(nombre);
        go.transform.SetParent(transform, false);
        AudioSource fuente = go.AddComponent<AudioSource>();
        fuente.loop = true;
        fuente.playOnAwake = false;
        fuente.spatialBlend = 0f;
        return fuente;
    }
}