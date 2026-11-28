using UnityEngine;
using UnityEngine.Events;


[RequireComponent(typeof(Collider))]
public class Recogible : MonoBehaviour
{
    public enum Tipo { Oro, Pocion };

    [Header("Contenido")]
    public Tipo tipo = Tipo.Oro;
    public int oroMinimo = 10;
    public int oroMaximo = 20;

    [Header("Animacion")]
    public float velocidadGiro = 90f;
    public float alturaFlotar = 0.05f;
    public float velocidadFlotar = 2f;

   
    public float tiempoVida = 25f;

    [Header("Sonido")]
    public AudioClip sonidoRecoger;
    [Range(0f, 1f)] public float volumenRecoger = 0.8f;

    public UnityEvent alRecoger;

    private Vector3 posicionInicial;

    void Awake()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    void Start()
    {
        posicionInicial = transform.position;
        if (tiempoVida > 0f) Destroy(gameObject, tiempoVida);
    }

    void Update()
    {
        transform.Rotate(0f, velocidadGiro * Time.deltaTime, 0f, Space.World);
        Vector3 pos = posicionInicial;
        pos.y += Mathf.Sin(Time.time * velocidadFlotar) * alturaFlotar;
        transform.position = pos;
    }

    void OnTriggerEnter(Collider other)
    {
        InventarioJugador inventario = other.GetComponentInParent<InventarioJugador>();
        if (inventario == null) return;

        if (tipo == Tipo.Oro)
        {
            inventario.AgregarOro(Random.Range(oroMinimo, oroMaximo + 1));
        }
        else
        {
            // Si ya lleva el maximo de pociones, la deja en el suelo
            if (inventario.AgregarPocion(1) == false)
            {
                // si está herido, se la toma al tiro; si no, la deja
                EstadisticasPersonaje est = inventario.estadisticas;
                if (est == null || est.saludActual >= est.estadisticasBase.salud) return;
                est.Curar(inventario.curacionPocion);
            }
        }

        if (sonidoRecoger != null)
            AudioSource.PlayClipAtPoint(sonidoRecoger, transform.position, volumenRecoger);
        alRecoger.Invoke();
        Destroy(gameObject);
    }
}