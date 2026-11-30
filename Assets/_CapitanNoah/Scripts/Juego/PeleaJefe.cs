using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;

// Pelea con el jefe final
[RequireComponent(typeof(Collider))]
public class PeleaJefe : MonoBehaviour
{
    [Header("Jefe")]
    
    public GameObject prefabJefe;
    public Transform puntoAparicion;
    public GameObject efectoAparicion;
    public string nombreJefe = "El Zombie Rey";

    [Header("Arena")]
    public GestorRondas gestorRondas;
   
    public string zonaArena = "Arena";
    
    public GameObject[] cerrarAlEntrar;

    public float retrasoCierre = 2f;
    
    public bool matarZombiesAlGanar = true;


    public string mensajeVictoria = "¡La maldición se ha roto!";

    [Header("Cinemática (opcional)")]
    public GestorCinematica cinematica;
    public GameObject jefeCinematica;
    public Transform puntoJugadorArena;

    [Header("Referencias")]
    public HUDJuego hud;

    [Header("Estado")]
    public bool comenzada = false;
    public bool terminada = false;
    public EstadisticasPersonaje jefe;

    [Header("Configuracion Eventos")]
    public Eventos eventos;

    void Awake()
    {
        GetComponent<Collider>().isTrigger = true;
        if (gestorRondas == null) gestorRondas = FindFirstObjectByType<GestorRondas>();
        if (hud == null) hud = FindFirstObjectByType<HUDJuego>();
    }

    void Start()
    {
        // La zona de la arena queda apagada hasta que empiece la pelea
        if (gestorRondas != null && string.IsNullOrEmpty(zonaArena) == false)
            gestorRondas.DesactivarZona(zonaArena);
    }

    void OnTriggerEnter(Collider other)
    {
        if (comenzada) return;
        if (other.GetComponentInParent<InventarioJugador>() == null) return;
        ComenzarPelea();
    }

    public void ComenzarPelea()
    {
        if (comenzada) return;
        comenzada = true;
        if (hud != null) hud.EmpezarBatallaFinal();

        if (cinematica != null)
        {
            // la puerta se cierra al tiro y el Capitan queda adentro
            MoverJugadorAdentro();
            CerrarPuerta();
            StartCoroutine(_TraerZombies());
        }
        else
        {
            StartCoroutine(_CerrarPuerta());
        }

        if (gestorRondas != null && string.IsNullOrEmpty(zonaArena) == false)
            gestorRondas.SoloZona(zonaArena);

        if (cinematica != null)
        {
            cinematica.eventos.alTerminar.AddListener(EmpezarCombate);
            cinematica.Reproducir();
        }
        else
        {
            EmpezarCombate();
        }
    }

    private void EmpezarCombate()
    {
        if (cinematica != null) cinematica.eventos.alTerminar.RemoveListener(EmpezarCombate);
        if (jefeCinematica != null) jefeCinematica.SetActive(false);

        AparecerJefe();

        if (hud != null) hud.MostrarAviso("¡" + nombreJefe.ToUpper() + "!");
        eventos.alComenzarPelea.Invoke();
    }

    private void MoverJugadorAdentro()
    {
        if (puntoJugadorArena == null) return;
        InventarioJugador inventario = FindFirstObjectByType<InventarioJugador>();
        if (inventario == null) return;

        Transform jugador = inventario.transform;
        CharacterController cc = jugador.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;
        jugador.SetPositionAndRotation(puntoJugadorArena.position,
            Quaternion.Euler(0f, puntoJugadorArena.eulerAngles.y, 0f));
        if (cc != null) cc.enabled = true;
    }

    private void CerrarPuerta()
    {
        foreach (GameObject obj in cerrarAlEntrar)
            if (obj != null) obj.SetActive(true);
    }

    IEnumerator _TraerZombies()
    {
        yield return new WaitForSeconds(0.5f);
        if (gestorRondas != null) gestorRondas.ReubicarZombiesSinCamino();
    }

    IEnumerator _CerrarPuerta()
    {
        yield return new WaitForSeconds(retrasoCierre);
        foreach (GameObject obj in cerrarAlEntrar)
            if (obj != null) obj.SetActive(true);

        // Esperamos a que el NavMesh se actualice con la puerta cerrada y traemos a la arena a los zombies que quedaron afuera
        yield return new WaitForSeconds(0.5f);
        if (gestorRondas != null) gestorRondas.ReubicarZombiesSinCamino();
    }

    private void AparecerJefe()
    {
        if (prefabJefe == null || puntoAparicion == null)
        {
            Debug.LogError("PeleaJefe: falta asignar Prefab Jefe o Punto Aparicion.");
            return;
        }

        Vector3 pos = puntoAparicion.position;
        if (NavMesh.SamplePosition(pos, out NavMeshHit hit, 1f, NavMesh.AllAreas))
            pos = hit.position;

        if (efectoAparicion != null)
            Destroy(Instantiate(efectoAparicion, pos, Quaternion.identity), 3f);

        GameObject obj = Instantiate(prefabJefe, pos, puntoAparicion.rotation);

        ControladorZombie ctrl = obj.GetComponent<ControladorZombie>();
        if (ctrl != null)
        {
            ctrl.detectarAlAparecer = true;
            ctrl.nuncaOlvidar = true;
        }

        jefe = obj.GetComponent<EstadisticasPersonaje>();
        if (jefe != null)
        {
            jefe.eventos.alMorir.AddListener(Victoria);
            if (hud != null) hud.MostrarJefe(jefe, nombreJefe);
        }
    }

    private void Victoria()
    {
        if (terminada) return;
        terminada = true;

        if (gestorRondas != null) gestorRondas.Detener();

        if (matarZombiesAlGanar)
        {
            foreach (ControladorZombie z in FindObjectsByType<ControladorZombie>(FindObjectsSortMode.None))
            {
                if (z.estadisticas != null && z.estadisticas != jefe && z.estadisticas.estaVivo)
                    z.estadisticas.CalcularDanio(999999f);
            }
        }

        if (hud != null)
        {
            hud.OcultarJefe();
            hud.MostrarAviso(mensajeVictoria);
        }
        eventos.alDerrotarJefe.Invoke();
    }

    [System.Serializable]
    public struct Eventos
    {
        public UnityEvent alComenzarPelea;
        public UnityEvent alDerrotarJefe;
    }
}