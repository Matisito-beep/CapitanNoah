using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;


[RequireComponent(typeof(Collider))]
public class PuertaCompra : MonoBehaviour
{
    [Header("Puerta")]
    public int costo = 150;
    public float tiempoMantener = 1f;
    
    public GameObject[] obstaculos;
    
    public string zonaQueActiva = "Zona3";

    [Header("Sonido")]
    public AudioClip sonidoAbrir;
    public AudioClip sonidoSinOro;
    [Range(0f, 1f)] public float volumen = 0.9f;

    [Header("Referencias")]
    public GestorRondas gestorRondas;
    public HUDJuego hud;
    
    public InputActionReference accionInteractuar;

    [Header("Estado")]
    public bool abierta = false;
    [Range(0f, 1f)] public float progreso = 0f;

    [Header("Configuracion Eventos")]
    public Eventos eventos;

    private InventarioJugador jugadorCerca;

    void Awake()
    {
        GetComponent<Collider>().isTrigger = true;
        if (gestorRondas == null) gestorRondas = FindFirstObjectByType<GestorRondas>();
        if (hud == null) hud = FindFirstObjectByType<HUDJuego>();
    }

    void OnEnable()
    {
        if (accionInteractuar != null && accionInteractuar.action != null)
            accionInteractuar.action.Enable();
    }

    void OnTriggerEnter(Collider other)
    {
        if (abierta) return;
        InventarioJugador inventario = other.GetComponentInParent<InventarioJugador>();
        if (inventario == null) return;

        jugadorCerca = inventario;
        eventos.alEntrarJugador.Invoke();
    }

    void OnTriggerExit(Collider other)
    {
        if (jugadorCerca == null) return;
        if (other.GetComponentInParent<InventarioJugador>() != jugadorCerca) return;

        jugadorCerca = null;
        CambiarProgreso(0f);
        if (hud != null) hud.OcultarMensaje();
        eventos.alSalirJugador.Invoke();
    }

    void Update()
    {
        if (abierta || jugadorCerca == null) return;

        bool alcanza = jugadorCerca.oro >= costo;
        bool presionando = accionInteractuar != null && accionInteractuar.action != null
                           && accionInteractuar.action.IsPressed();

        if (hud != null)
        {
            if (alcanza) hud.MostrarMensaje("Mantén E para abrir  –  " + costo + " de oro");
            else hud.MostrarMensaje("Necesitas " + costo + " de oro (tienes " + jugadorCerca.oro + ")");
        }

        if (presionando && alcanza)
        {
            CambiarProgreso(progreso + Time.deltaTime / Mathf.Max(0.01f, tiempoMantener));
            if (progreso >= 1f) Abrir();
        }
        else
        {
            if (accionInteractuar != null && accionInteractuar.action != null &&
                accionInteractuar.action.WasPressedThisFrame() && !alcanza)
            {
                if (sonidoSinOro != null) AudioSource.PlayClipAtPoint(sonidoSinOro, transform.position, volumen);
                eventos.alFaltarOro.Invoke();
            }
            CambiarProgreso(0f);
        }
    }

    public void Abrir()
    {
        if (abierta || jugadorCerca == null) return;
        if (jugadorCerca.GastarOro(costo) == false) return;

        abierta = true;
        foreach (GameObject obstaculo in obstaculos)
            if (obstaculo != null) obstaculo.SetActive(false);
        if (gestorRondas != null && string.IsNullOrEmpty(zonaQueActiva) == false)
            gestorRondas.ActivarZona(zonaQueActiva);

        CambiarProgreso(0f);
        if (hud != null) hud.OcultarMensaje();
        if (sonidoAbrir != null) AudioSource.PlayClipAtPoint(sonidoAbrir, transform.position, volumen);
        eventos.alAbrir.Invoke();

        // La zona de interacción ya no se necesita
        GetComponent<Collider>().enabled = false;
        jugadorCerca = null;
    }

    private void CambiarProgreso(float valor)
    {
        valor = Mathf.Clamp01(valor);
        if (Mathf.Approximately(valor, progreso)) return;
        progreso = valor;
        eventos.alCambiarProgreso.Invoke(progreso);
        if (hud != null) hud.MostrarProgreso(progreso);
    }

    [System.Serializable]
    public struct Eventos
    {
        public UnityEvent alEntrarJugador;
        public UnityEvent alSalirJugador;
        public UnityEvent<float> alCambiarProgreso;
        public UnityEvent alFaltarOro;
        public UnityEvent alAbrir;
    }
}