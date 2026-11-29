using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;


public class GestorRondas : MonoBehaviour
{
    [Header("Zombies")]
    
    public GameObject prefabZombie;
    
    public GameObject efectoAparicion;
    public Transform contenedorZombies;

    [Header("Zonas de aparicion")]
    public List<ZonaSpawn> zonas = new List<ZonaSpawn>();

    [Header("Rondas")]
    public bool comenzarAlIniciar = true;
    public float esperaInicial = 3f;
    public float tiempoEntreRondas = 6f;
    public int zombiesPrimeraRonda = 5;
    public int zombiesExtraPorRonda = 2;
    
    public int maximoVivos = 8;
    public float tiempoEntreApariciones = 1.2f;
    
    public float distanciaMinimaJugador = 5f;
    
    public float radioBusquedaNavMesh = 0.5f;
     public bool mostrarAparicionesEnConsola = false;
    
    public float tiempoMaximoAtascado = 12f;

    [Header("Dificultad por ronda")]
    
    public float vidaExtraPorRonda = 0.15f;
    public float velocidadExtraPorRonda = 0.08f;
    public float velocidadMaxima = 2.2f;

    // PROPIEDADES

    [SerializeField]
    private int _ronda = 0;
    public int ronda
    {
        get { return _ronda; }
        private set
        {
            if (value != _ronda)
            {
                _ronda = value;
                eventos.alCambiarRonda.Invoke(_ronda);
            }
        }
    }

    [SerializeField]
    private int _zombiesRestantes = 0;
    public int zombiesRestantes
    {
        get { return _zombiesRestantes; }
        private set
        {
            if (value != _zombiesRestantes)
            {
                _zombiesRestantes = value;
                eventos.alCambiarZombiesRestantes.Invoke(_zombiesRestantes);
            }
        }
    }

    public bool enCurso = false;
    public int zombiesEliminados = 0;

    [Header("Configuracion Eventos")]
    public Eventos eventos;

    private Transform jugador;
    private int vivos = 0;
    private Coroutine rutinaRondas;
    private readonly List<Seguimiento> seguimientos = new List<Seguimiento>();

    // Para vigilar cada zombie vivo 
    private class Seguimiento
    {
        public ControladorZombie zombie;
        public Vector3 ultimaPosicion;
        public float tiempoQuieto;
        public bool contado; // ya se descontó de la ronda
    }

    void Start()
    {
        GameObject objJugador = GameObject.FindGameObjectWithTag("Player");
        if (objJugador != null) jugador = objJugador.transform;

        if (comenzarAlIniciar) Comenzar();
        StartCoroutine(_VigilarZombies());
    }

    // METODOS PUBLICOS

    public void Comenzar()
    {
        if (rutinaRondas != null) return;
        enCurso = true;
        rutinaRondas = StartCoroutine(_Rondas());
    }

    public void Detener()
    {
        if (rutinaRondas != null) StopCoroutine(rutinaRondas);
        rutinaRondas = null;
        enCurso = false;
    }

    public void ActivarZona(string nombreZona)
    {
        ZonaSpawn zona = BuscarZona(nombreZona);
        if (zona != null) zona.activa = true;
    }

    public void DesactivarZona(string nombreZona)
    {
        ZonaSpawn zona = BuscarZona(nombreZona);
        if (zona != null) zona.activa = false;
    }

    // Deja activa solo esa zona
    public void SoloZona(string nombreZona)
    {
        if (BuscarZona(nombreZona) == null) return;
        foreach (ZonaSpawn zona in zonas)
            zona.activa = zona.nombre == nombreZona;
    }

    // Los zombies vivos que ya no pueden llegar al jugador (por ejemplo,
    // quedaron fuera de la arena al cerrarse la puerta) se mueven a un punto de las zonas activas
    public void ReubicarZombiesSinCamino()
    {
        if (jugador == null) return;
        NavMeshPath camino = new NavMeshPath();

        for (int i = seguimientos.Count - 1; i >= 0; i--)
        {
            Seguimiento seg = seguimientos[i];
            if (seg.zombie == null || seg.zombie.estado == ControladorZombie.Estado.muerto) continue;

            bool llega = NavMesh.CalculatePath(seg.zombie.transform.position, jugador.position, NavMesh.AllAreas, camino)
                         && camino.status == NavMeshPathStatus.PathComplete;
            if (llega == false) Reubicar(seg);
        }
    }

    private ZonaSpawn BuscarZona(string nombreZona)
    {
        foreach (ZonaSpawn zona in zonas)
            if (zona.nombre == nombreZona) return zona;
        Debug.LogWarning("GestorRondas: no existe una zona llamada '" + nombreZona + "'.");
        return null;
    }

    // RONDAS

    IEnumerator _Rondas()
    {
        yield return new WaitForSeconds(esperaInicial);

        while (enCurso)
        {
            ronda++;
            int total = zombiesPrimeraRonda + zombiesExtraPorRonda * (ronda - 1);
            int porAparecer = total;
            zombiesRestantes = total;
            eventos.alComenzarRonda.Invoke(ronda);

            // Aparecen de a uno, sin pasar el máximo de vivos
            while (porAparecer > 0)
            {
                if (vivos < maximoVivos && AparecerZombie())
                    porAparecer--;
                yield return new WaitForSeconds(tiempoEntreApariciones);
            }

            // Esperamos a que mueran todos
            while (zombiesRestantes > 0)
                yield return null;

            eventos.alTerminarRonda.Invoke(ronda);
            yield return new WaitForSeconds(tiempoEntreRondas);
        }
    }

    private bool AparecerZombie()
    {
        Transform punto = ElegirPunto(out ZonaSpawn zonaElegida);
        if (punto == null) return false;

        GameObject prefab = ElegirPrefab(zonaElegida);
        if (prefab == null)
        {
            Debug.LogError("GestorRondas: la zona '" + zonaElegida.nombre + "' no tiene Prefabs Zombie y falta el Prefab Zombie por defecto.");
            return false;
        }


        Vector3 pos;
        if (NavMesh.SamplePosition(punto.position, out NavMeshHit hit, radioBusquedaNavMesh, NavMesh.AllAreas))
        {
            pos = hit.position;
        }
        else
        {
            Debug.LogWarning("GestorRondas: el punto '" + punto.name + "' no está sobre el NavMesh. Muévelo a un lugar libre.", punto);
            return false;
        }

        if (mostrarAparicionesEnConsola)
            Debug.Log("GestorRondas: " + prefab.name + " en '" + punto.name + "' (" + zonaElegida.nombre + ", ronda " + ronda + ")", punto);

        if (efectoAparicion != null)
            Destroy(Instantiate(efectoAparicion, pos, Quaternion.identity), 3f);

        GameObject zombie = Instantiate(prefab, pos, punto.rotation, contenedorZombies);
        ConfigurarZombie(zombie);
        vivos++;
        return true;
    }

    private void ConfigurarZombie(GameObject zombie)
    {
        float multiplicador = 1f + vidaExtraPorRonda * (ronda - 1);
        ControladorZombie ctrl = zombie.GetComponent<ControladorZombie>();

        Seguimiento seg = new Seguimiento
        {
            zombie = ctrl,
            ultimaPosicion = zombie.transform.position,
        };
        seguimientos.Add(seg);

        EstadisticasPersonaje est = zombie.GetComponent<EstadisticasPersonaje>();
        if (est != null)
        {
            est.EstablecerSaludMaxima(est.estadisticasBase.salud * multiplicador);
            est.eventos.alMorir.AddListener(() => Descontar(seg, true));
        }

        if (ctrl != null)
        {
            // En las rondas el zombie sabe dónde está el jugador desde que aparece y nunca lo pierde
            ctrl.detectarAlAparecer = true;
            ctrl.nuncaOlvidar = true;
            ctrl.velocidadPersecucion = Mathf.Min(velocidadMaxima,
                ctrl.velocidadPersecucion + velocidadExtraPorRonda * (ronda - 1));
        }
    }

    private void Descontar(Seguimiento seg, bool murio)
    {
        if (seg.contado) return;
        seg.contado = true;
        if (murio) zombiesEliminados++;
        seguimientos.Remove(seg);
        vivos = Mathf.Max(0, vivos - 1);
        zombiesRestantes = Mathf.Max(0, zombiesRestantes - 1);
    }

    // Cada segundo revisa los zombies vivos:
    // - si uno desapareció sin morir, se descuenta igual
    // - si uno lleva mucho rato sin avanzar (atascado), se reubica en otro punto
    IEnumerator _VigilarZombies()
    {
        WaitForSeconds espera = new WaitForSeconds(1f);
        while (true)
        {
            yield return espera;

            for (int i = seguimientos.Count - 1; i >= 0; i--)
            {
                Seguimiento seg = seguimientos[i];

                if (seg.zombie == null)
                {
                    Descontar(seg, false);
                    continue;
                }
                if (seg.zombie.estado == ControladorZombie.Estado.muerto ||
                    seg.zombie.estado == ControladorZombie.Estado.atacando)
                {
                    seg.tiempoQuieto = 0f;
                    seg.ultimaPosicion = seg.zombie.transform.position;
                    continue;
                }

                Vector3 pos = seg.zombie.transform.position;
                bool sinAvanzar = Vector3.Distance(pos, seg.ultimaPosicion) < 0.3f;
                bool sinCamino = seg.zombie.agente != null && seg.zombie.agente.enabled &&
                                 seg.zombie.agente.pathStatus != NavMeshPathStatus.PathComplete;

                seg.tiempoQuieto = (sinAvanzar || sinCamino) ? seg.tiempoQuieto + 1f : 0f;
                seg.ultimaPosicion = pos;

                if (seg.tiempoQuieto >= tiempoMaximoAtascado)
                {
                    Reubicar(seg);
                    seg.tiempoQuieto = 0f;
                }
            }
        }
    }

    private void Reubicar(Seguimiento seg)
    {
        Transform punto = ElegirPunto(out _);
        if (punto == null) return;
        if (NavMesh.SamplePosition(punto.position, out NavMeshHit hit, radioBusquedaNavMesh, NavMesh.AllAreas)
            && seg.zombie.agente != null && seg.zombie.agente.enabled)
        {
            seg.zombie.agente.Warp(hit.position);
            seg.ultimaPosicion = hit.position;
            if (mostrarAparicionesEnConsola)
                Debug.Log("GestorRondas: zombie atascado reubicado en '" + punto.name + "'", punto);
        }
    }

    private GameObject ElegirPrefab(ZonaSpawn zona)
    {
        if (zona != null && zona.prefabsZombie != null && zona.prefabsZombie.Length > 0)
        {
            GameObject elegido = zona.prefabsZombie[Random.Range(0, zona.prefabsZombie.Length)];
            if (elegido != null) return elegido;
        }
        return prefabZombie;
    }

    private Transform ElegirPunto(out ZonaSpawn zonaDelPunto)
    {
        List<Transform> lejanos = new List<Transform>();
        List<ZonaSpawn> zonasLejanos = new List<ZonaSpawn>();
        List<Transform> todos = new List<Transform>();
        List<ZonaSpawn> zonasTodos = new List<ZonaSpawn>();

        foreach (ZonaSpawn zona in zonas)
        {
            if (zona.activa == false || zona.puntos == null) continue;
            foreach (Transform punto in zona.puntos)
            {
                todos.Add(punto);
                zonasTodos.Add(zona);
                if (jugador == null || Vector3.Distance(punto.position, jugador.position) >= distanciaMinimaJugador)
                {
                    lejanos.Add(punto);
                    zonasLejanos.Add(zona);
                }
            }
        }

        bool usarLejanos = lejanos.Count > 0;
        List<Transform> opciones = usarLejanos ? lejanos : todos;
        List<ZonaSpawn> zonasOpciones = usarLejanos ? zonasLejanos : zonasTodos;

        if (opciones.Count == 0)
        {
            Debug.LogWarning("GestorRondas: no hay zonas activas con puntos de aparición.");
            zonaDelPunto = null;
            return null;
        }

        int i = Random.Range(0, opciones.Count);
        zonaDelPunto = zonasOpciones[i];
        return opciones[i];
    }

    // DEFINICION DATOS

    [System.Serializable]
    public class ZonaSpawn
    {
        public string nombre = "Zona1";
        [Tooltip("Objeto cuyos hijos son los puntos de aparición (ej: PuntosSpawnZombies).")]
        public Transform puntos;
        public bool activa = true;
        [Tooltip("Modelos de zombie que aparecen en esta zona (vacío = Prefab Zombie por defecto).")]
        public GameObject[] prefabsZombie;
    }

    [System.Serializable]
    public struct Eventos
    {
        public UnityEvent<int> alComenzarRonda;
        public UnityEvent<int> alTerminarRonda;
        public UnityEvent<int> alCambiarRonda;
        public UnityEvent<int> alCambiarZombiesRestantes;
    }
}