using TMPro;
using UnityEngine;


public class PantallaResumen : MonoBehaviour
{
    public GameObject panel;
    public TMP_Text textoTitulo;
    public TMP_Text textoDetalle;

    public Color colorVictoria = new Color(1f, 0.82f, 0.25f, 1f);
    public Color colorDerrota = new Color(0.85f, 0.1f, 0.1f, 1f);

    void Awake()
    {
        if (panel != null) panel.SetActive(false);
    }

    public void Mostrar(bool gano, int ronda, int zombiesEliminados, float tiempo)
    {
        if (panel != null) panel.SetActive(true);

        if (textoTitulo != null)
        {
            textoTitulo.text = gano ? "¡VICTORIA!" : "EL CAPITÁN HA CAÍDO";
            textoTitulo.color = gano ? colorVictoria : colorDerrota;
        }

        if (textoDetalle != null)
        {
            int minutos = Mathf.FloorToInt(tiempo / 60f);
            int segundos = Mathf.FloorToInt(tiempo % 60f);
            textoDetalle.text =
                "Ronda alcanzada: " + ronda + "\n" +
                "Zombies eliminados: " + zombiesEliminados + "\n" +
                "Tiempo: " + minutos.ToString("00") + ":" + segundos.ToString("00");
        }
    }
}