using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;


[RequireComponent(typeof(NavMeshAgent))]
public class ControladorZombie : MonoBehaviour
{
    [Header("Referencias")]
    public NavMeshAgent agente;
    public Animator animatorZombie;
    public EstadisticasPersonaje estadisticas;

    [Header("Estado")]
    public Estado estado = Estado.esperando;

    // Propiedad de objetivo a perseguir: al detectarlo, invoca el evento
    [SerializeField]
    private Transform _objetivo;
    public Transform objetivo
    {
        get { return _objetivo; }
        set
        {
            if (value != _objetivo)
            {
                _objetivo = value;

                if (_objetivo != null)
                {
                    objetivoGolpe = _objetivo.GetComponentInChildren<ObjetivoGolpe>();
                    eventos.alDetectarObjetivo.Invoke(_objetivo);
                }
                else objetivoGolpe = null;
            }
        }
    }

    [Header("Deteccion")]
    public string tagObjetivo = "Player";
    
    public bool detectarAlAparecer = false;
    public float rangoVision = 10f;
    [Range(0f, 360f)]
    public float anguloVision = 120f;

    public float rangoOido = 3f;
    public float rangoOlvido = 25f;
    
    public bool nuncaOlvidar = false;

    [Header("Movimiento")]
    public float velocidadPersecucion = 1.2f;
   
    public float velocidadGiro = 360f;

    [Header("Ataque")]
    public float rangoAtaque = 0.8f;
    public float danio = 10f;
    
    public float momentoGolpe = 0.5f;
    public float tiempoEntreAtaques = 1.5f;
    
    [Range(0f, 1f)]
    public float probabilidadMareo = 0.2f;
    
    public float duracionMareo = 1.5f;
  
    public float tiempoAturdido = 0.4f;
   
    public float tiempoDesaparecer = 4f;

    // Distancia actual al objetivo (para ver en el Inspector)
    public float distancia = 100f;

    [Header("Configuracion Eventos")]
    public Eventos eventos;

    private Transform jugador;
    private ObjetivoGolpe objetivoGolpe;
    private bool aturdido = false;

    void Reset()
    {
        agente = GetComponent<NavMeshAgent>();
        animatorZombie = GetComponentInChildren<Animator>();
        estadisticas = GetComponent<EstadisticasPersonaje>();
    }

    void Awake()
    {
        if (agente == null) agente = GetComponent<NavMeshAgent>();
        if (animatorZombie == null) animatorZombie = GetComponentInChildren<Animator>();
        if (estadisticas == null) estadisticas = GetComponent<EstadisticasPersonaje>();
        if (animatorZombie != null) animatorZombie.applyRootMotion = false;
    }

    void OnEnable()
    {
        if (estadisticas != null)
        {
            estadisticas.eventos.alRecibirDanio.AddListener(RecibirGolpe);
            estadisticas.eventos.alMorir.AddListener(Morir);
        }
    }

    void OnDisable()
    {
        if (estadisticas != null)
        {
            estadisticas.eventos.alRecibirDanio.RemoveListener(RecibirGolpe);
            estadisticas.eventos.alMorir.RemoveListener(Morir);
        }
    }

    void Start()
    {
        agente.speed = velocidadPersecucion;
        agente.stoppingDistance = rangoAtaque * 0.8f;

        GameObject objJugador = GameObject.FindGameObjectWithTag(tagObjetivo);
        if (objJugador != null) jugador = objJugador.transform;
        else Debug.LogWarning(name + ": no encontré ningún objeto con el Tag '" + tagObjetivo + "'.");

        if (detectarAlAparecer == true && jugador != null)
            Detectar(jugador);
    }

    void Update()
    {
        if (estado == Estado.muerto) return;

        ActualizarAnimator();

        if (jugador == null) return;
        distancia = Vector3.Distance(transform.position, jugador.position);

        switch (estado)
        {
            case Estado.esperando:
                if ((nuncaOlvidar && !ObjetivoGolpeMuerto(jugador)) || PuedeDetectarJugador())
                    Detectar(jugador);
                break;

            case Estado.persiguiendo:
                if (ObjetivoMuerto() || (!nuncaOlvidar && distancia > rangoOlvido))
                {
                    DejarDePerseguir();
                }
                else if (distancia <= rangoAtaque)
                {
                    StartCoroutine(_Atacar());
                }
                else if (aturdido == false && agente.isOnNavMesh)
                {
                    agente.isStopped = false;
                    agente.SetDestination(objetivo.position);
                }
                break;

            case Estado.atacando:
                MirarHacia(objetivo);
                break;
        }
    }

    // DETECCION

    private bool PuedeDetectarJugador()
    {
        if (ObjetivoGolpeMuerto(jugador)) return false;

        // muy cerca, lo detecta aunque esté de espaldas
        if (distancia <= rangoOido) return true;

        // dentro del rango y del ángulo de visión
        if (distancia > rangoVision) return false;
        Vector3 haciaJugador = jugador.position - transform.position;
        haciaJugador.y = 0f;
        return Vector3.Angle(transform.forward, haciaJugador) <= anguloVision * 0.5f;
    }

    public void Detectar(Transform nuevoObjetivo)
    {
        if (estado == Estado.muerto) return;
        objetivo = nuevoObjetivo;
        estado = Estado.persiguiendo;
    }

    private void DejarDePerseguir()
    {
        estado = Estado.esperando;
        objetivo = null;
        if (agente.isOnNavMesh) agente.ResetPath();
    }

    // ATAQUE

    IEnumerator _Atacar()
    {
        estado = Estado.atacando;
        if (agente.isOnNavMesh) agente.isStopped = true;

        // Atacamos mientras el objetivo siga vivo y cerca
        while (estado == Estado.atacando && ObjetivoMuerto() == false && distancia <= rangoAtaque * 1.3f)
        {
            animatorZombie.SetTrigger("atacar");
            eventos.alAtacar.Invoke();

            // Esperamos al momento del golpe en la animación
            yield return new WaitForSeconds(momentoGolpe);
            if (estado != Estado.atacando) yield break;

            // Si sigue cerca, le hacemos daño
            if (distancia <= rangoAtaque * 1.3f && objetivoGolpe != null)
            {
                float mareo = Random.value < probabilidadMareo ? duracionMareo : 0f;
                objetivoGolpe.RecibirGolpe(danio, mareo);
            }

            yield return new WaitForSeconds(Mathf.Max(0f, tiempoEntreAtaques - momentoGolpe));
        }

        if (estado == Estado.muerto) yield break;

        if (ObjetivoMuerto()) DejarDePerseguir();
        else estado = Estado.persiguiendo;
    }

    private void MirarHacia(Transform destino)
    {
        if (destino == null) return;
        Vector3 direccion = destino.position - transform.position;
        direccion.y = 0f;
        if (direccion.sqrMagnitude < 0.001f) return;
        Quaternion rotacion = Quaternion.LookRotation(direccion);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, rotacion, velocidadGiro * Time.deltaTime);
    }

    // REACCIONES A LA VIDA (conectadas a EstadisticasPersonaje)

    public void RecibirGolpe(float danioRecibido)
    {
        if (estado == Estado.muerto) return;

        animatorZombie.SetTrigger("golpeado");

        // Si lo golpean sin haberlo visto, se da cuenta del jugador
        if (estado == Estado.esperando && jugador != null)
            Detectar(jugador);

        StartCoroutine(_Aturdir());
    }

    IEnumerator _Aturdir()
    {
        aturdido = true;
        if (agente.isOnNavMesh) agente.isStopped = true;
        yield return new WaitForSeconds(tiempoAturdido);
        aturdido = false;
        if (estado == Estado.persiguiendo && agente.isOnNavMesh) agente.isStopped = false;
    }

    public void Morir()
    {
        if (estado == Estado.muerto) return;
        estado = Estado.muerto;
        StopAllCoroutines();

        if (agente.isOnNavMesh) agente.isStopped = true;
        agente.enabled = false;

        // Que el cuerpo no estorbe ni reciba más golpes
        foreach (Collider col in GetComponentsInChildren<Collider>())
            col.enabled = false;

        animatorZombie.SetFloat("Speed", 0f);
        animatorZombie.SetBool("muerto", true);
        eventos.alMorir.Invoke();

        Destroy(gameObject, tiempoDesaparecer);
    }

    // UTILIDADES

    private void ActualizarAnimator()
    {
        if (animatorZombie == null) return;
        float velocidad = agente.enabled && agente.speed > 0f ? agente.velocity.magnitude / agente.speed : 0f;
        animatorZombie.SetFloat("Speed", velocidad, 0.1f, Time.deltaTime);
    }

    private bool ObjetivoMuerto()
    {
        return objetivo == null || ObjetivoGolpeMuerto(objetivo);
    }

    private static bool ObjetivoGolpeMuerto(Transform t)
    {
        if (t == null) return true;
        ObjetivoGolpe og = t.GetComponentInChildren<ObjetivoGolpe>();
        return og != null && og.estaVivo == false;
    }

    // Dibuja los rangos en la escena al seleccionar el zombie
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, rangoVision);
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, rangoOido);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, rangoAtaque);
        Vector3 izq = Quaternion.Euler(0f, -anguloVision * 0.5f, 0f) * transform.forward;
        Vector3 der = Quaternion.Euler(0f, anguloVision * 0.5f, 0f) * transform.forward;
        Gizmos.color = Color.yellow;
        Gizmos.DrawRay(transform.position, izq * rangoVision);
        Gizmos.DrawRay(transform.position, der * rangoVision);
    }

    // DEFINICION DE DATOS

    public enum Estado { esperando, persiguiendo, atacando, muerto };

    [System.Serializable]
    public struct Eventos
    {
        public UnityEvent<Transform> alDetectarObjetivo;
        public UnityEvent alAtacar;
        public UnityEvent alMorir;
    }
}