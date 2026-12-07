using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Ventana de VICTORIA o GAME OVER con el resumen de la partida.
public class PantallaFinal : MonoBehaviour
{
    public static PantallaFinal Instancia { get; private set; }

    public GameObject panel;
    public Text textoTitulo;
    public Text textoMotivo;
    public Text textoDetalle;
    public Button botonReintentar;
    public Button botonMenu;
    public Button botonSiguiente;
    public Color colorVictoria = new Color(1f, 0.82f, 0.3f);
    public Color colorDerrota = new Color(0.75f, 0.45f, 1f);

    void Awake()
    {
        Instancia = this;
        panel.SetActive(false);
        botonReintentar.onClick.AddListener(() => { AudioJuego.Sonar(Sfx.Boton); GameManager.Instancia.Reiniciar(); });
        botonMenu.onClick.AddListener(() => { AudioJuego.Sonar(Sfx.Boton); GameManager.Instancia.IrAlMenu(); });
        botonSiguiente.onClick.AddListener(() => { AudioJuego.Sonar(Sfx.Boton); GameManager.Instancia.SiguienteNivel(); });
    }

    public void Mostrar(bool victoria, string motivo)
    {
        GameManager gm = GameManager.Instancia;
        panel.SetActive(true);

        textoTitulo.text = victoria ? "¡VICTORIA!" : "GAME OVER";
        textoTitulo.color = victoria ? colorVictoria : colorDerrota;
        textoMotivo.text = motivo;

        int t = Mathf.FloorToInt(gm.TiempoRestante);
        string tiempo = (t / 60).ToString("0") + ":" + (t % 60).ToString("00");

        if (victoria)
        {
            textoDetalle.text =
                "Tiempo restante:  " + tiempo + "\n" +
                "Regalos:  " + gm.Regalos + " / " + gm.TotalRegalos + "\n" +
                "Vidas:  " + gm.Vidas + "\n\n" +
                "PUNTUACIÓN:  " + gm.Puntos + "\n" +
                (gm.NuevoRecord ? "¡NUEVO RÉCORD!" : "Récord:  " + gm.Record);
        }
        else
        {
            textoDetalle.text =
                "Regalos:  " + gm.Regalos + " / " + gm.TotalRegalos + "\n" +
                "Tiempo restante:  " + tiempo + "\n\n" +
                "La maldición sigue sobre el taller...\n¡Inténtalo otra vez!";
        }

        bool haySiguiente = victoria && gm.HaySiguienteNivel;
        botonSiguiente.gameObject.SetActive(haySiguiente);
        GameObject primero = haySiguiente ? botonSiguiente.gameObject : botonReintentar.gameObject;
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(primero);
    }
}
