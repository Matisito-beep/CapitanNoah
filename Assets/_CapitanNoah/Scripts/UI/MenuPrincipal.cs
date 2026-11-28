using UnityEngine;


public class MenuPrincipal : MonoBehaviour
{
    public string escenaJuego = "Level01";
    public CargadorEscenas cargadorEscenas;
    public GameObject panelControles;

    void Start()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        if (cargadorEscenas == null) cargadorEscenas = FindFirstObjectByType<CargadorEscenas>();
        if (panelControles != null) panelControles.SetActive(false);
    }

    public void Jugar()
    {
        if (cargadorEscenas != null) cargadorEscenas.CargarEscena(escenaJuego);
        else UnityEngine.SceneManagement.SceneManager.LoadScene(escenaJuego);
    }

    public void MostrarControles()
    {
        if (panelControles != null) panelControles.SetActive(true);
    }

    public void OcultarControles()
    {
        if (panelControles != null) panelControles.SetActive(false);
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