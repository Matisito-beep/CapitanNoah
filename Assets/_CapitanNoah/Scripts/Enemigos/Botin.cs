using UnityEngine;


/// Al morir el zombie, puede soltar oro o una pocion.

public class Botin : MonoBehaviour
{
    public EstadisticasPersonaje estadisticas;

    [Header("Oro")]
    public GameObject prefabOro;
    [Range(0f, 1f)] public float probabilidadOro = 0.7f;

    [Header("Pocion")]
    public GameObject prefabPocion;
    [Range(0f, 1f)] public float probabilidadPocion = 0.12f;

    [Tooltip("Altura sobre el suelo donde aparece el botín.")]
    public float altura = 0.3f;

    private InventarioJugador inventarioJugador;

    void Awake()
    {
        if (estadisticas == null) estadisticas = GetComponent<EstadisticasPersonaje>();
    }

    void Start()
    {
        GameObject jugador = GameObject.FindGameObjectWithTag("Player");
        if (jugador != null) inventarioJugador = jugador.GetComponent<InventarioJugador>();
    }

    void OnEnable()
    {
        if (estadisticas != null) estadisticas.eventos.alMorir.AddListener(SoltarBotin);
    }

    void OnDisable()
    {
        if (estadisticas != null) estadisticas.eventos.alMorir.RemoveListener(SoltarBotin);
    }

    public void SoltarBotin()
    {
        Vector3 pos = transform.position + Vector3.up * altura;

    
        bool pocionesLlenas = inventarioJugador != null && inventarioJugador.pociones >= inventarioJugador.maximoPociones;

        if (prefabPocion != null && !pocionesLlenas && Random.value < probabilidadPocion)
            Instantiate(prefabPocion, pos, Quaternion.identity);
        else if (prefabOro != null && Random.value < probabilidadOro)
            Instantiate(prefabOro, pos, Quaternion.identity);
    }
}