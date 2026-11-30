using UnityEngine;
using UnityEngine.InputSystem;


public class MenuPausa : MonoBehaviour
{
    public GameObject panel;
    public InputActionReference accionPausa;

    [Header("Referencias")]
    public ControladorNoah jugador;
    public GestorJuego gestorJuego;

    public bool pausado = false;

    [Header("Presentación")]
    public int oroDemo = 500;

    void Awake()
    {
        if (panel != null) panel.SetActive(false);
    }

    void Start()
    {
        if (jugador == null) jugador = FindFirstObjectByType<ControladorNoah>();
        if (gestorJuego == null) gestorJuego = FindFirstObjectByType<GestorJuego>();
    }

    void OnEnable()
    {
        if (accionPausa != null && accionPausa.action != null)
        {
            accionPausa.action.Enable();
            accionPausa.action.started += AlPresionarPausa;
        }
    }

    void OnDisable()
    {
        if (accionPausa != null && accionPausa.action != null)
            accionPausa.action.started -= AlPresionarPausa;
    }

    void Update()
    {
        if (accionPausa == null && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            Alternar();
    }

    private void AlPresionarPausa(InputAction.CallbackContext context) { Alternar(); }

    public void Alternar()
    {
        if (pausado) Continuar();
        else Pausar();
    }

    public void Pausar()
    {
        if (gestorJuego != null && gestorJuego.juegoTerminado) return;
        if (GestorCinematica.enCurso) return; // durante una cinemática no se pausa

        pausado = true;
        Time.timeScale = 0f;
        AudioListener.pause = true;
        if (panel != null) panel.SetActive(true);
        if (jugador != null) jugador.ControlActivo = false;
        ControladorNoah.BloquearCursor(false);
    }

    public void Continuar()
    {
        pausado = false;
        Time.timeScale = 1f;
        AudioListener.pause = false;
        if (panel != null) panel.SetActive(false);
        if (jugador != null) jugador.ControlActivo = true;
        ControladorNoah.BloquearCursor(true);
    }

    public void Reiniciar()
    {
        pausado = false;
        AudioListener.pause = false;
        if (gestorJuego != null) gestorJuego.Reintentar();
    }

    public void IrAlMenu()
    {
        pausado = false;
        AudioListener.pause = false;
        if (gestorJuego != null) gestorJuego.IrAlMenu();
    }

    //  entrega oro para pasar las puertas rapido 
    public void DarOroDemo()
    {
        InventarioJugador inventario = FindFirstObjectByType<InventarioJugador>();
        if (inventario != null) inventario.AgregarOro(oroDemo);
    }

    public void Salir()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}