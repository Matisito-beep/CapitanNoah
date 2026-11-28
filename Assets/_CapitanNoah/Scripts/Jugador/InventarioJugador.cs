using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;


public class InventarioJugador : MonoBehaviour
{
    // PROPIEDADES

    [SerializeField]
    private int _oro = 0;
    public int oro
    {
        get { return _oro; }
        private set
        {
            if (value != _oro)
            {
                _oro = value;
                eventos.alCambiarOro.Invoke(_oro);
            }
        }
    }

    [SerializeField]
    private int _pociones = 0;
    public int pociones
    {
        get { return _pociones; }
        private set
        {
            if (value != _pociones)
            {
                _pociones = value;
                eventos.alCambiarPociones.Invoke(_pociones);
            }
        }
    }

    [Header("Pociones")]
    public int maximoPociones = 3;
    public float curacionPocion = 40f;

    [Header("Referencias")]
    public EstadisticasPersonaje estadisticas;
   
    public InputActionReference accionUsarPocion;

    [Header("Configuracion Eventos")]
    public Eventos eventos;

    void Awake()
    {
        if (estadisticas == null) estadisticas = GetComponent<EstadisticasPersonaje>();
    }

    void Start()
    {
        eventos.alCambiarOro.Invoke(_oro);
        eventos.alCambiarPociones.Invoke(_pociones);
    }

    void OnEnable()
    {
        if (accionUsarPocion != null && accionUsarPocion.action != null)
        {
            accionUsarPocion.action.Enable();
            accionUsarPocion.action.started += AlPresionarPocion;
        }
    }

    void OnDisable()
    {
        if (accionUsarPocion != null && accionUsarPocion.action != null)
            accionUsarPocion.action.started -= AlPresionarPocion;
    }

    // METODOS

    public void AgregarOro(int cantidad)
    {
        if (cantidad > 0) oro += cantidad;
    }

    public bool GastarOro(int cantidad)
    {
        if (cantidad > oro) return false;
        oro -= cantidad;
        return true;
    }

    public bool AgregarPocion(int cantidad = 1)
    {
        if (pociones >= maximoPociones) return false;
        pociones = Mathf.Min(maximoPociones, pociones + cantidad);
        return true;
    }

    private void AlPresionarPocion(InputAction.CallbackContext context)
    {
        UsarPocion();
    }

    public void UsarPocion()
    {
        if (pociones <= 0 || estadisticas == null) return;
        if (estadisticas.estaVivo == false) return;
        // No gastar la pocion si ya tiene la vida llena
        if (estadisticas.saludActual >= estadisticas.estadisticasBase.salud) return;

        pociones--;
        estadisticas.Curar(curacionPocion);
        eventos.alUsarPocion.Invoke();
    }

    // DEFINICION DATOS

    [System.Serializable]
    public struct Eventos
    {
        public UnityEvent<int> alCambiarOro;
        public UnityEvent<int> alCambiarPociones;
        public UnityEvent alUsarPocion;
    }
}