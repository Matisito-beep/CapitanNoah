using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;


public class GestorJuego : MonoBehaviour
{
    [Header("Referencias")]
    public EstadisticasPersonaje saludJugador;
    public ControladorNoah controladorJugador;
    public GestorRondas gestorRondas;
    public PantallaResumen pantallaResumen;
    public CargadorEscenas cargadorEscenas;

    [Header("Inicio")]
    public Transform puntoInicio;

    [Header("Configuracion")]
    public float esperaPantallaFinal = 2.5f;
    public string escenaMenu = "MenuPrincipal";

    [Header("Estado")]
    public bool juegoTerminado = false;
    public float tiempoJugado = 0f;

    [Header("Configuracion Eventos")]
    public Eventos eventos;

    void Start()
    {
        Time.timeScale = 1f;

        GameObject jugador = GameObject.FindGameObjectWithTag("Player");
        if (jugador != null)
        {
            if (saludJugador == null) saludJugador = jugador.GetComponent<EstadisticasPersonaje>();
            if (controladorJugador == null) controladorJugador = jugador.GetComponent<ControladorNoah>();
        }
        if (gestorRondas == null) gestorRondas = FindFirstObjectByType<GestorRondas>();
        if (pantallaResumen == null) pantallaResumen = FindFirstObjectByType<PantallaResumen>();
        if (cargadorEscenas == null) cargadorEscenas = FindFirstObjectByType<CargadorEscenas>();

        if (saludJugador != null) saludJugador.eventos.alMorir.AddListener(Derrota);

        ColocarJugadorEnInicio(jugador);

        // Cuando exista el jefe, su muerte da la victoria
        PeleaJefe pelea = FindFirstObjectByType<PeleaJefe>();
        if (pelea != null) pelea.eventos.alDerrotarJefe.AddListener(Victoria);
    }

    // Pone al Capitán en SpawnJugador, así basta con mover ese punto para cambiar el inicio
    private void ColocarJugadorEnInicio(GameObject jugador)
    {
        if (jugador == null) return;
        if (puntoInicio == null)
        {
            GameObject spawn = GameObject.Find("SpawnJugador");
            if (spawn != null) puntoInicio = spawn.transform;
        }
        if (puntoInicio == null) return;

        // El CharacterController no deja mover el transform directamente: se apaga un instante
        CharacterController cc = jugador.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;
        jugador.transform.SetPositionAndRotation(puntoInicio.position, Quaternion.Euler(0f, puntoInicio.eulerAngles.y, 0f));
        if (cc != null) cc.enabled = true;
    }

    void Update()
    {
        if (!juegoTerminado) tiempoJugado += Time.deltaTime;
    }

    // FIN DE PARTIDA

    public void Victoria() { Terminar(true); }

    public void Derrota() { Terminar(false); }

    private void Terminar(bool gano)
    {
        if (juegoTerminado) return;
        juegoTerminado = true;

        if (gestorRondas != null) gestorRondas.Detener();
        if (controladorJugador != null) controladorJugador.ControlActivo = false;

        if (gano) eventos.alGanar.Invoke();
        else eventos.alPerder.Invoke();

        StartCoroutine(_MostrarResumen(gano));
    }

    IEnumerator _MostrarResumen(bool gano)
    {
        yield return new WaitForSeconds(esperaPantallaFinal);

        ControladorNoah.BloquearCursor(false);
        if (pantallaResumen != null)
        {
            int ronda = gestorRondas != null ? gestorRondas.ronda : 0;
            int eliminados = gestorRondas != null ? gestorRondas.zombiesEliminados : 0;
            pantallaResumen.Mostrar(gano, ronda, eliminados, tiempoJugado);
        }
    }

    // BOTONES

    public void Reintentar()
    {
        Time.timeScale = 1f;
        CargarEscena(SceneManager.GetActiveScene().name);
    }

    public void IrAlMenu()
    {
        Time.timeScale = 1f;
        CargarEscena(escenaMenu);
    }

    private void CargarEscena(string nombre)
    {
        if (cargadorEscenas != null) cargadorEscenas.CargarEscena(nombre);
        else SceneManager.LoadScene(nombre);
    }

    [System.Serializable]
    public struct Eventos
    {
        public UnityEvent alGanar;
        public UnityEvent alPerder;
    }
}