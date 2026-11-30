using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class HUDJuego : MonoBehaviour
{
    [Header("Referencias de juego")]
    public EstadisticasPersonaje saludJugador;
    public InventarioJugador inventario;
    public GestorRondas gestorRondas;

    [Header("Elementos UI")]
   
    public RectTransform rellenoVida;
    public TMP_Text textoVida;
    public TMP_Text textoOro;
    public TMP_Text textoPociones;
    public TMP_Text textoRonda;
    public TMP_Text textoAviso;
    public TMP_Text textoMensaje;
    public GameObject barraProgreso;
    public RectTransform rellenoProgreso;

    [Header("Jefe")]
    public GameObject barraJefe;
    public RectTransform rellenoJefe;
    public TMP_Text textoJefe;

    [Header("Aviso de ronda")]
    public float duracionAviso = 2.5f;

    private Coroutine rutinaAviso;
    private EstadisticasPersonaje jefeActual;

    void Start()
    {
        GameObject jugador = GameObject.FindGameObjectWithTag("Player");
        if (jugador != null)
        {
            if (saludJugador == null) saludJugador = jugador.GetComponent<EstadisticasPersonaje>();
            if (inventario == null) inventario = jugador.GetComponent<InventarioJugador>();
        }
        if (gestorRondas == null) gestorRondas = FindFirstObjectByType<GestorRondas>();

        if (saludJugador != null)
        {
            saludJugador.eventos.alCambiarSalud01.AddListener(ActualizarVida);
            ActualizarVida(saludJugador.Salud01);
        }
        if (inventario != null)
        {
            inventario.eventos.alCambiarOro.AddListener(ActualizarOro);
            inventario.eventos.alCambiarPociones.AddListener(ActualizarPociones);
            ActualizarOro(inventario.oro);
            ActualizarPociones(inventario.pociones);
        }
        if (gestorRondas != null)
        {
            gestorRondas.eventos.alComenzarRonda.AddListener(AlComenzarRonda);
            gestorRondas.eventos.alTerminarRonda.AddListener(AlTerminarRonda);
        }

        if (textoRonda != null) textoRonda.text = "";
        if (textoAviso != null) textoAviso.text = "";
        OcultarMensaje();
        if (barraJefe == null) CrearBarraJefe();
        if (barraJefe != null) barraJefe.SetActive(false);
    }

    // Si el HUD no tiene barra del jefe, se arma sola al empezar (arriba al centro)
    private void CrearBarraJefe()
    {
        GameObject fondo = new GameObject("BarraJefe", typeof(RectTransform), typeof(Image));
        fondo.transform.SetParent(transform, false);
        RectTransform rtFondo = fondo.GetComponent<RectTransform>();
        rtFondo.anchorMin = rtFondo.anchorMax = rtFondo.pivot = new Vector2(0.5f, 1f);
        rtFondo.anchoredPosition = new Vector2(0f, -110f);
        rtFondo.sizeDelta = new Vector2(760f, 30f);
        fondo.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.55f);

        GameObject relleno = new GameObject("Relleno", typeof(RectTransform), typeof(Image));
        relleno.transform.SetParent(fondo.transform, false);
        RectTransform rtRelleno = relleno.GetComponent<RectTransform>();
        rtRelleno.anchorMin = Vector2.zero;
        rtRelleno.anchorMax = Vector2.one;
        rtRelleno.pivot = new Vector2(0f, 0.5f);
        rtRelleno.offsetMin = new Vector2(4f, 4f);
        rtRelleno.offsetMax = new Vector2(-4f, -4f);
        relleno.GetComponent<Image>().color = new Color(0.55f, 0.05f, 0.05f, 1f);

        GameObject nombre = new GameObject("NombreJefe", typeof(RectTransform));
        nombre.transform.SetParent(fondo.transform, false);
        RectTransform rtNombre = nombre.GetComponent<RectTransform>();
        rtNombre.anchorMin = rtNombre.anchorMax = rtNombre.pivot = new Vector2(0.5f, 1f);
        rtNombre.anchoredPosition = new Vector2(0f, 42f);
        rtNombre.sizeDelta = new Vector2(760f, 44f);
        TextMeshProUGUI texto = nombre.AddComponent<TextMeshProUGUI>();
        // Misma fuente que el aviso de ronda
        if (textoAviso != null) texto.font = textoAviso.font;
        texto.fontSize = 30;
        texto.fontStyle = FontStyles.Bold;
        texto.alignment = TextAlignmentOptions.Center;
        texto.color = Color.white;
        texto.raycastTarget = false;

        barraJefe = fondo;
        rellenoJefe = rtRelleno;
        textoJefe = texto;
    }

    void OnDestroy()
    {
        if (saludJugador != null) saludJugador.eventos.alCambiarSalud01.RemoveListener(ActualizarVida);
        if (inventario != null)
        {
            inventario.eventos.alCambiarOro.RemoveListener(ActualizarOro);
            inventario.eventos.alCambiarPociones.RemoveListener(ActualizarPociones);
        }
        if (gestorRondas != null)
        {
            gestorRondas.eventos.alComenzarRonda.RemoveListener(AlComenzarRonda);
            gestorRondas.eventos.alTerminarRonda.RemoveListener(AlTerminarRonda);
        }
    }

    // ACTUALIZACIONES

    public void ActualizarVida(float vida01)
    {
        if (rellenoVida != null) rellenoVida.localScale = new Vector3(Mathf.Clamp01(vida01), 1f, 1f);
        if (textoVida != null && saludJugador != null)
            textoVida.text = Mathf.CeilToInt(saludJugador.saludActual) + " / " + Mathf.CeilToInt(saludJugador.estadisticasBase.salud);
    }

    public void ActualizarOro(int oro)
    {
        if (textoOro != null) textoOro.text = "Oro: " + oro;
    }

    public void ActualizarPociones(int pociones)
    {
        if (textoPociones != null) textoPociones.text = "Pociones: " + pociones + "  [Q]";
    }

    // Durante la batalla final las rondas siguen (para que salgan zombies),pero no se anuncian
    [HideInInspector] public bool batallaFinal = false;

    public void EmpezarBatallaFinal()
    {
        batallaFinal = true;
        if (textoRonda != null) textoRonda.text = "Batalla final";
    }

    private void AlComenzarRonda(int ronda)
    {
        if (batallaFinal) return;
        if (textoRonda != null) textoRonda.text = "Ronda " + ronda;
        MostrarAviso("RONDA " + ronda);
    }

    private void AlTerminarRonda(int ronda)
    {
        if (batallaFinal) return;
        MostrarAviso("Ronda " + ronda + " superada");
    }

    // JEFE

    public void MostrarJefe(EstadisticasPersonaje jefe, string nombre)
    {
        OcultarJefe();
        jefeActual = jefe;
        if (barraJefe != null) barraJefe.SetActive(true);
        if (textoJefe != null) textoJefe.text = nombre;
        if (jefeActual != null)
        {
            jefeActual.eventos.alCambiarSalud01.AddListener(ActualizarJefe);
            ActualizarJefe(jefeActual.Salud01);
        }
    }

    public void OcultarJefe()
    {
        if (jefeActual != null) jefeActual.eventos.alCambiarSalud01.RemoveListener(ActualizarJefe);
        jefeActual = null;
        if (barraJefe != null) barraJefe.SetActive(false);
    }

    private void ActualizarJefe(float vida01)
    {
        if (rellenoJefe != null) rellenoJefe.localScale = new Vector3(Mathf.Clamp01(vida01), 1f, 1f);
    }

    // MENSAJES

    public void MostrarAviso(string texto)
    {
        if (textoAviso == null) return;
        if (rutinaAviso != null) StopCoroutine(rutinaAviso);
        rutinaAviso = StartCoroutine(_Aviso(texto));
    }

    IEnumerator _Aviso(string texto)
    {
        textoAviso.text = texto;
        yield return new WaitForSeconds(duracionAviso);
        textoAviso.text = "";
        rutinaAviso = null;
    }

    public void MostrarMensaje(string texto)
    {
        if (textoMensaje == null) return;
        textoMensaje.gameObject.SetActive(true);
        textoMensaje.text = texto;
    }

    public void OcultarMensaje()
    {
        if (textoMensaje != null) textoMensaje.gameObject.SetActive(false);
        MostrarProgreso(0f);
    }

    public void MostrarProgreso(float progreso01)
    {
        if (barraProgreso != null) barraProgreso.SetActive(progreso01 > 0f);
        if (rellenoProgreso != null) rellenoProgreso.localScale = new Vector3(Mathf.Clamp01(progreso01), 1f, 1f);
    }
}