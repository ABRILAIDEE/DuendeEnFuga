using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Menú de inicio: JUGAR (ELIGE NIVEL → ELIGE TU DUENDE), CÓMO JUGAR y SALIR.
public class MenuInicio : MonoBehaviour
{
    [Header("Niveles")]
    public string[] escenasNivel = { "Nivel", "Nivel2" };
    public string[] nombresNivel = { "NIVEL 1: EL TALLER MALDITO", "NIVEL 2: LOS TEJADOS DEL PUEBLO" };
    public Button[] botonesNivel;
    public Button botonVolverNiveles;
    public GameObject panelNiveles;
    int nivelElegido;

    [Header("Paneles")]
    public GameObject panelPrincipal;
    public GameObject panelControles;
    public GameObject panelSeleccion;

    [Header("Botones")]
    public Button botonJugar;
    public Button botonControles;
    public Button botonSalir;
    public Button botonVolver;
    public Button[] botonesPersonaje;     // 0 = Pino, 1 = Canela
    public Button botonVolverSeleccion;

    [Header("Selección de duende")]
    public PersonajeMenu[] personajes;
    public string[] descripciones;
    public Text textoDescripcion;
    public Transform pivoteCamara;
    public Rotador rotadorCamara;

    public Text textoRecord;

    void Awake()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        botonJugar.onClick.AddListener(() => Mostrar(panelNiveles, botonesNivel[0]));
        botonVolverNiveles.onClick.AddListener(() => Mostrar(panelPrincipal, botonJugar));
        int desbloqueado = PlayerPrefs.GetInt(GameManager.ClaveDesbloqueado, 1);
        for (int i = 0; i < botonesNivel.Length; i++)
        {
            int indice = i;
            bool abierto = i < desbloqueado;
            botonesNivel[i].interactable = abierto;
            botonesNivel[i].GetComponentInChildren<Text>().text = abierto ? nombresNivel[i] : "NIVEL " + (i + 1) + ": GANA EL NIVEL " + i + " PARA ABRIRLO";
            botonesNivel[i].onClick.AddListener(() => { nivelElegido = indice; Mostrar(panelSeleccion, botonesPersonaje[AparienciaJugador.Elegido]); });
        }
        botonControles.onClick.AddListener(() => Mostrar(panelControles, botonVolver));
        botonVolver.onClick.AddListener(() => Mostrar(panelPrincipal, botonControles));
        botonVolverSeleccion.onClick.AddListener(() => Mostrar(panelNiveles, botonesNivel[nivelElegido]));
        botonSalir.onClick.AddListener(Salir);
        for (int i = 0; i < botonesPersonaje.Length; i++)
        {
            int indice = i;
            botonesPersonaje[i].onClick.AddListener(() => Elegir(indice));
        }

        string records = "";
        for (int i = 0; i < escenasNivel.Length; i++)
        {
            int r = PlayerPrefs.GetInt(GameManager.ClaveRecord(i + 1), 0);
            if (r > 0) records += (records.Length > 0 ? "     " : "RÉCORD   ") + "NIVEL " + (i + 1) + ": " + r;
        }
        textoRecord.text = records;
    }

    void Start()
    {
        Mostrar(panelPrincipal, botonJugar, false);
    }

    void Update()
    {
        // ESC regresa al panel principal
        bool esc = Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
        if (esc && !panelPrincipal.activeSelf) Mostrar(panelPrincipal, botonJugar);

        // En la selección, el duende marcado da saltitos y la cámara se pone de frente
        bool eligiendo = panelSeleccion.activeSelf;
        GameObject actual = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
        for (int i = 0; i < personajes.Length; i++)
        {
            bool marcado = eligiendo && actual == botonesPersonaje[i].gameObject;
            personajes[i].resaltado = marcado;
            if (marcado) textoDescripcion.text = descripciones[i];
        }

        rotadorCamara.enabled = !eligiendo;
        if (eligiendo)
            pivoteCamara.rotation = Quaternion.Slerp(pivoteCamara.rotation, Quaternion.identity, Time.deltaTime * 3f);
    }

    void Mostrar(GameObject panel, Button seleccionado, bool sonido = true)
    {
        if (sonido) AudioJuego.Sonar(Sfx.Boton);
        panelPrincipal.SetActive(panel == panelPrincipal);
        panelControles.SetActive(panel == panelControles);
        panelSeleccion.SetActive(panel == panelSeleccion);
        panelNiveles.SetActive(panel == panelNiveles);
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(seleccionado.gameObject);
    }

    void Elegir(int indice)
    {
        AudioJuego.Sonar(Sfx.Boton);
        PlayerPrefs.SetInt(AparienciaJugador.ClavePersonaje, indice);
        PlayerPrefs.Save();
        SceneManager.LoadScene(escenasNivel[nivelElegido]);
    }

    void Salir()
    {
        AudioJuego.Sonar(Sfx.Boton);
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
