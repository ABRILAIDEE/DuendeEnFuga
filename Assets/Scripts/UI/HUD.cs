using UnityEngine;
using UnityEngine.UI;

// Interfaz durante el juego: corazones (vidas), tiempo hasta medianoche, regalos, cuenta regresiva y avisos.
public class HUD : MonoBehaviour
{
    public static HUD Instancia { get; private set; }

    public Image[] corazones;
    public Text textoTiempo;
    public Text textoRegalos;
    public Text textoCuenta;
    public Text textoAviso;
    public Color colorCorazon = new Color(1f, 0.25f, 0.35f);
    public Color colorCorazonVacio = new Color(0.25f, 0.2f, 0.3f, 0.6f);
    public Color colorTiempo = new Color(0.85f, 0.9f, 1f);
    public Color colorUrgente = new Color(1f, 0.3f, 0.3f);

    float tiempoAviso;
    int vidasMostradas = -1;
    float latido;

    void Awake()
    {
        Instancia = this;
        textoAviso.gameObject.SetActive(false);
    }

    void Update()
    {
        GameManager gm = GameManager.Instancia;
        if (gm == null) return;

        // Corazones (laten cuando pierdes uno)
        if (gm.Vidas != vidasMostradas)
        {
            if (vidasMostradas > 0) latido = 1f;
            vidasMostradas = gm.Vidas;
        }
        latido = Mathf.MoveTowards(latido, 0f, Time.unscaledDeltaTime * 2.5f);
        for (int i = 0; i < corazones.Length; i++)
        {
            corazones[i].color = i < gm.Vidas ? colorCorazon : colorCorazonVacio;
            corazones[i].transform.localScale = Vector3.one * (1f + latido * 0.35f);
        }

        // Tiempo (se pone rojo y late en los últimos 30 segundos)
        int total = Mathf.CeilToInt(gm.TiempoRestante);
        textoTiempo.text = (total / 60).ToString("00") + ":" + (total % 60).ToString("00");
        bool urgente = gm.TiempoRestante <= 30f && gm.Estado == EstadoJuego.Jugando;
        textoTiempo.color = urgente ? colorUrgente : colorTiempo;
        textoTiempo.transform.localScale = Vector3.one * (urgente ? 1f + Mathf.Abs(Mathf.Sin(Time.time * 4f)) * 0.12f : 1f);

        textoRegalos.text = gm.Regalos + " / " + gm.TotalRegalos;

        // Cuenta regresiva 3, 2, 1
        bool contando = gm.Estado == EstadoJuego.Cuenta;
        textoCuenta.gameObject.SetActive(contando);
        if (contando)
        {
            textoCuenta.text = gm.CuentaRegresiva.ToString();
            textoCuenta.transform.localScale = Vector3.one * (1.4f - Mathf.Repeat(Time.time, 1f) * 0.4f);
        }

        // Avisos en el centro
        if (tiempoAviso > 0f)
        {
            tiempoAviso -= Time.unscaledDeltaTime;
            if (tiempoAviso <= 0f) textoAviso.gameObject.SetActive(false);
        }
    }

    public void MostrarAviso(string texto, float duracion)
    {
        textoAviso.text = texto;
        textoAviso.gameObject.SetActive(true);
        tiempoAviso = duracion;
    }

    // Atajo para llamar desde cualquier script
    public static void Avisar(string texto, float duracion = 1.6f)
    {
        if (Instancia != null) Instancia.MostrarAviso(texto, duracion);
    }
}
