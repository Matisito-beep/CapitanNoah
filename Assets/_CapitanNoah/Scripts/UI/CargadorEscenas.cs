using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CargadorEscenas : MonoBehaviour
{
    public GameObject panelCarga;
  
    public RectTransform rellenoBarra;
    public TMP_Text textoProgreso;
    
    public float tiempoMinimo = 1.2f;

    private bool cargando = false;

    void Awake()
    {
        if (panelCarga != null) panelCarga.SetActive(false);
    }

    public void CargarEscena(string nombreEscena)
    {
        if (cargando) return;
        StartCoroutine(_Cargar(nombreEscena));
    }

    IEnumerator _Cargar(string nombreEscena)
    {
        cargando = true;
        Time.timeScale = 1f;
        if (panelCarga != null) panelCarga.SetActive(true);

        AsyncOperation operacion = SceneManager.LoadSceneAsync(nombreEscena);
        if (operacion == null)
        {
            Debug.LogError("CargadorEscenas: la escena '" + nombreEscena + "' no está en File → Build Profiles (Scene List).");
            cargando = false;
            yield break;
        }
        operacion.allowSceneActivation = false;

        float tiempo = 0f;
        float progreso = 0f;
        while (progreso < 1f)
        {
            tiempo += Time.unscaledDeltaTime;
            float progresoCarga = Mathf.Clamp01(operacion.progress / 0.9f);
            float progresoTiempo = Mathf.Clamp01(tiempo / Mathf.Max(0.01f, tiempoMinimo));
            progreso = Mathf.Min(progresoCarga, progresoTiempo);

            if (rellenoBarra != null) rellenoBarra.localScale = new Vector3(progreso, 1f, 1f);
            if (textoProgreso != null) textoProgreso.text = "Cargando... " + Mathf.RoundToInt(progreso * 100f) + "%";
            yield return null;
        }

        operacion.allowSceneActivation = true;
    }
}