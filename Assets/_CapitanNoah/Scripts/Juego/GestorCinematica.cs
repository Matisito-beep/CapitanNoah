using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.Playables;
using Unity.Cinemachine;

// Reproduce una cinemática hecha con Timeline. Va en el mismo objeto que el Playable Director.
// Mientras dura: quita el control al jugador, oculta lo que se indique y permite saltarla.
[RequireComponent(typeof(PlayableDirector))]
public class GestorCinematica : MonoBehaviour
{
    public static bool enCurso = false;

    [Header("Reproducción")]
    public bool reproducirAlIniciar = false;
    [Tooltip("Congela el juego (zombies, rondas) mientras dura. La cinemática sigue corriendo.")]
    public bool congelarJuego = false;
    [Tooltip("Al reintentar la partida no se vuelve a mostrar (se salta sola)")]
    public bool soloLaPrimeraVez = false;

    [Header("Objetos")]
    [Tooltip("Se apagan durante la cinemática (HUD, etc.)")]
    public GameObject[] desactivarDurante;
    [Tooltip("Se vuelven invisibles durante la cinemática, pero siguen funcionando (el Noah jugable)")]
    public GameObject[] ocultarDurante;
    [Tooltip("Solo existen durante la cinemática (Noah de cinemática, moto, franjas negras, textos)")]
    public GameObject[] activarDurante;

    [Header("Saltar")]
    public InputActionReference accionSaltar;
    public bool sePuedeSaltar = true;

    [Header("Configuracion Eventos")]
    public Eventos eventos;

    private PlayableDirector director;
    private ControladorNoah jugador;
    private CinemachineBrain brain;
    private bool brainIgnorabaTiempo;
    private bool reproduciendo = false;
    private static System.Collections.Generic.HashSet<string> vistas = new System.Collections.Generic.HashSet<string>();

    // Limpia la lista al apretar Play en el editor
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Reiniciar()
    {
        vistas.Clear();
        enCurso = false;
    }

    void Awake()
    {
        director = GetComponent<PlayableDirector>();
        director.playOnAwake = false;
        foreach (GameObject obj in activarDurante)
            if (obj != null) obj.SetActive(false);
    }

    void Start()
    {
        jugador = FindFirstObjectByType<ControladorNoah>();
        if (Camera.main != null) brain = Camera.main.GetComponent<CinemachineBrain>();
        if (reproducirAlIniciar) Reproducir();
    }

    void OnEnable()
    {
        if (accionSaltar != null && accionSaltar.action != null)
        {
            accionSaltar.action.Enable();
            accionSaltar.action.started += AlPresionarSaltar;
        }
    }

    void OnDisable()
    {
        if (accionSaltar != null && accionSaltar.action != null)
            accionSaltar.action.started -= AlPresionarSaltar;
        director.stopped -= AlDetenerse;
    }

    private void AlPresionarSaltar(InputAction.CallbackContext context)
    {
        if (reproduciendo && sePuedeSaltar) Saltar();
    }

    public void Reproducir()
    {
        if (reproduciendo) return;

        string clave = gameObject.scene.name + "/" + name;
        if (soloLaPrimeraVez && vistas.Contains(clave))
        {
            eventos.alTerminar.Invoke();
            return;
        }
        vistas.Add(clave);

        reproduciendo = true;
        enCurso = true;

        if (jugador != null) jugador.ControlActivo = false;

        foreach (GameObject obj in desactivarDurante)
            if (obj != null) obj.SetActive(false);
        MostrarRenderers(false);
        foreach (GameObject obj in activarDurante)
            if (obj != null) obj.SetActive(true);

        if (congelarJuego)
        {
            Time.timeScale = 0f;
            director.timeUpdateMode = DirectorUpdateMode.UnscaledGameTime;
            if (brain != null)
            {
                brainIgnorabaTiempo = brain.IgnoreTimeScale;
                brain.IgnoreTimeScale = true;
            }
        }

        director.stopped -= AlDetenerse;
        director.stopped += AlDetenerse;
        director.time = 0;
        director.Play();
        eventos.alComenzar.Invoke();
    }

    public void Saltar()
    {
        if (!reproduciendo) return;
        director.Stop(); // llama a AlDetenerse
    }

    private void AlDetenerse(PlayableDirector d)
    {
        if (!reproduciendo) return;
        reproduciendo = false;
        enCurso = false;
        director.stopped -= AlDetenerse;

        if (congelarJuego)
        {
            Time.timeScale = 1f;
            if (brain != null) brain.IgnoreTimeScale = brainIgnorabaTiempo;
        }

        foreach (GameObject obj in activarDurante)
            if (obj != null) obj.SetActive(false);
        MostrarRenderers(true);
        foreach (GameObject obj in desactivarDurante)
            if (obj != null) obj.SetActive(true);

        if (jugador != null) jugador.ControlActivo = true;
        eventos.alTerminar.Invoke();
    }

    // Para llamarlo con un Signal desde el Timeline: vuelve a mostrar lo que estaba en "Ocultar Durante"
    // antes de que termine la cinemática (por ejemplo, el Noah jugable de pie junto a la moto)
    public void MostrarOcultos()
    {
        MostrarRenderers(true);
    }

    private void MostrarRenderers(bool mostrar)
    {
        foreach (GameObject obj in ocultarDurante)
        {
            if (obj == null) continue;
            foreach (Renderer r in obj.GetComponentsInChildren<Renderer>(true))
            {
                // las estrellas del mareo se manejan solas
                if (r.GetComponentInParent<EstrellasMareo>() != null) continue;
                r.enabled = mostrar;
            }
        }
    }

    [System.Serializable]
    public struct Eventos
    {
        public UnityEvent alComenzar;
        public UnityEvent alTerminar;
    }
}