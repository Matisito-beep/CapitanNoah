using System.Collections;
using UnityEngine;
using UnityEngine.Events;


public class EstadisticasPersonaje : MonoBehaviour
{
    // PROPIEDADES

    [SerializeField]
    private bool _estaVivo = true;
    public bool estaVivo
    {
        get { return _estaVivo; }
        set
        {
            if (value != _estaVivo)
            {
                _estaVivo = value;

                // Si se murió, invoca el evento asociado
                if (_estaVivo == false)
                    eventos.alMorir.Invoke();
            }
        }
    }

    public Estadisticas estadisticasBase = new Estadisticas { salud = 100f, ataque = 10f, defensa = 0f };
    public Estadisticas estadisticasActuales;

    public float saludActual
    {
        get { return estadisticasActuales.salud; }
        private set
        {
            if (value != estadisticasActuales.salud)
            {
                estadisticasActuales.salud = value;

                eventos.alCambiarSalud.Invoke(estadisticasActuales.salud);
                eventos.alCambiarSalud01.Invoke(Salud01);
            }
        }
    }

    // Salud de 0 a 1 (para barras de vida)
    public float Salud01 => estadisticasBase.salud > 0f ? saludActual / estadisticasBase.salud : 0f;

    [Header("Escudo")]
    
    public bool defendiendo = false;

    [Range(0f, 1f)]
    public float bloqueoEscudo = 0.8f;

    [Header("Configuracion Eventos")]
    public Eventos eventos;

    void Awake()
    {
        estadisticasActuales = estadisticasBase;
        _estaVivo = estadisticasActuales.salud > 0f;
    }

    void Start()
    {
        eventos.alCambiarSalud.Invoke(saludActual);
        eventos.alCambiarSalud01.Invoke(Salud01);
        eventos.alComenzar.Invoke();
    }

    // METODOS

    public void CalcularDanio(float danioEntrante)
    {
        if (estaVivo == false) return;
        if (danioEntrante <= 0f) return;

        float danio = Mathf.Max(0f, danioEntrante - estadisticasActuales.defensa);
        if (defendiendo == true)
            danio *= (1f - bloqueoEscudo);

        saludActual = Mathf.Max(0f, saludActual - danio);
        eventos.alRecibirDanio.Invoke(danio);

        if (saludActual <= 0f)
            estaVivo = false;
    }

    public void Curar(float cantidad)
    {
        if (estaVivo == false) return;
        if (cantidad <= 0f) return;

        saludActual = Mathf.Min(estadisticasBase.salud, saludActual + cantidad);
        eventos.alCurar.Invoke(cantidad);
    }

    // Cambia la salud máxima y deja al personaje con la vida llena
    public void EstablecerSaludMaxima(float saludMaxima)
    {
        estadisticasBase.salud = saludMaxima;
        _estaVivo = saludMaxima > 0f;
        saludActual = saludMaxima;
    }

    public void DestruirConDelay(float delay = 0f)
    {
        StartCoroutine(_DestruirConDelay(delay));
    }

    IEnumerator _DestruirConDelay(float delay = 0f)
    {
        yield return new WaitForSeconds(delay);
        Destroy(this.gameObject);
    }

    // DEFINICION DATOS

    [System.Serializable]
    public struct Estadisticas
    {
        public float salud;
        public float ataque;
        public float defensa;
    }

    [System.Serializable]
    public struct Eventos
    {
        public UnityEvent alComenzar;
        public UnityEvent<float> alCambiarSalud;
        public UnityEvent<float> alCambiarSalud01;
        public UnityEvent<float> alRecibirDanio;
        public UnityEvent<float> alCurar;
        public UnityEvent alMorir;
    }
}