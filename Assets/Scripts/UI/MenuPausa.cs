using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Pausa con ESC: detiene el tiempo (Time.timeScale = 0) y muestra Reanudar, Reiniciar y Menú.
public class MenuPausa : MonoBehaviour
{
    public GameObject panel;
    public Button botonReanudar;
    public Button botonReiniciar;
    public Button botonMenu;

    public bool Pausado { get; private set; }

    void Awake()
    {
        panel.SetActive(false);
        botonReanudar.onClick.AddListener(Reanudar);
        botonReiniciar.onClick.AddListener(() => { AudioJuego.Sonar(Sfx.Boton); GameManager.Instancia.Reiniciar(); });
        botonMenu.onClick.AddListener(() => { AudioJuego.Sonar(Sfx.Boton); GameManager.Instancia.IrAlMenu(); });
    }

    void Update()
    {
        bool esc = Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
        bool start = Gamepad.current != null && Gamepad.current.startButton.wasPressedThisFrame;
        if (!esc && !start) return;

        GameManager gm = GameManager.Instancia;
        if (gm == null || gm.Estado == EstadoJuego.Victoria || gm.Estado == EstadoJuego.Derrota) return;

        if (Pausado) Reanudar();
        else Pausar();
    }

    void Pausar()
    {
        Pausado = true;
        Time.timeScale = 0f;
        panel.SetActive(true);
        AudioJuego.Sonar(Sfx.Boton);
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(botonReanudar.gameObject);
    }

    public void Reanudar()
    {
        Pausado = false;
        Time.timeScale = 1f;
        panel.SetActive(false);
        AudioJuego.Sonar(Sfx.Boton);
    }
}
