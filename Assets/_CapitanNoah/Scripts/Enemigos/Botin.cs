using UnityEngine;


/// Al morir el zombie, puede soltar oro o una poción.
/// Va en el prefab del zombie, junto a EstadisticasPersonaje.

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

    void Awake()
    {
        if (estadisticas == null) estadisticas = GetComponent<EstadisticasPersonaje>();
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

        // Primero se sortea la poción (más rara); si no sale, se sortea el oro
        if (prefabPocion != null && Random.value < probabilidadPocion)
            Instantiate(prefabPocion, pos, Quaternion.identity);
        else if (prefabOro != null && Random.value < probabilidadOro)
            Instantiate(prefabOro, pos, Quaternion.identity);
    }
}