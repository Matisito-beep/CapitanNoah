using UnityEngine;


[RequireComponent(typeof(AudioSource))]
public class SonidosNoah : MonoBehaviour
{
    [Header("Clips (se elige uno al azar cada vez)")]
    public AudioClip[] espadazos;
    public AudioClip[] impactos;
    public AudioClip[] bloqueos;
    public AudioClip[] dolor;
    public AudioClip[] pocion;
    public AudioClip[] muerte;

    [Header("Volumen")]
    [Range(0f, 1f)] public float volumenEspadazo = 0.6f;
    [Range(0f, 1f)] public float volumenImpacto = 0.9f;
    [Range(0f, 1f)] public float volumenBloqueo = 0.9f;

    [Header("Variacion")]
    public float pitchMinimo = 0.92f;
    public float pitchMaximo = 1.08f;

    [Header("Referencias")]
    public ControladorNoah controlador;
    public Arma arma;
    public ObjetivoGolpe objetivoGolpe;
    public EstadisticasPersonaje estadisticas;
    public InventarioJugador inventario;

    private AudioSource fuente;

    void Awake()
    {
        fuente = GetComponent<AudioSource>();
        fuente.playOnAwake = false;
        fuente.spatialBlend = 0f; // el jugador se escucha siempre igual

        if (controlador == null) controlador = GetComponent<ControladorNoah>();
        if (arma == null && controlador != null) arma = controlador.armaActual;
        if (objetivoGolpe == null) objetivoGolpe = GetComponent<ObjetivoGolpe>();
        if (estadisticas == null) estadisticas = GetComponent<EstadisticasPersonaje>();
        if (inventario == null) inventario = GetComponent<InventarioJugador>();
    }

    void OnEnable()
    {
        if (controlador != null) controlador.alAtacar.AddListener(AlAtacar);
        if (arma != null) arma.alGolpear.AddListener(AlGolpear);
        if (objetivoGolpe != null) objetivoGolpe.alSerGolpeado.AddListener(AlSerGolpeado);
        if (inventario != null) inventario.eventos.alUsarPocion.AddListener(AlUsarPocion);
        if (estadisticas != null) estadisticas.eventos.alMorir.AddListener(AlMorir);
    }

    void OnDisable()
    {
        if (controlador != null) controlador.alAtacar.RemoveListener(AlAtacar);
        if (arma != null) arma.alGolpear.RemoveListener(AlGolpear);
        if (objetivoGolpe != null) objetivoGolpe.alSerGolpeado.RemoveListener(AlSerGolpeado);
        if (inventario != null) inventario.eventos.alUsarPocion.RemoveListener(AlUsarPocion);
        if (estadisticas != null) estadisticas.eventos.alMorir.RemoveListener(AlMorir);
    }

    private void AlAtacar() { Reproducir(espadazos, volumenEspadazo); }

    private void AlGolpear(ObjetivoGolpe golpeado) { Reproducir(impactos, volumenImpacto); }

    private void AlSerGolpeado(float danio)
    {
        // Si se estaba cubriendo, suena el escudo; si no, el dolor
        if (estadisticas != null && estadisticas.defendiendo) Reproducir(bloqueos, volumenBloqueo);
        else Reproducir(dolor, 1f);
    }

    private void AlUsarPocion() { Reproducir(pocion, 1f); }

    private void AlMorir() { Reproducir(muerte, 1f); }

    private void Reproducir(AudioClip[] clips, float volumen)
    {
        if (clips == null || clips.Length == 0) return;
        AudioClip clip = clips[Random.Range(0, clips.Length)];
        if (clip == null) return;
        fuente.pitch = Random.Range(pitchMinimo, pitchMaximo);
        fuente.PlayOneShot(clip, volumen);
    }
}