using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum EstadoJuego { Cuenta, Jugando, Victoria, Derrota }

// Controla la partida: cuenta regresiva, tiempo hasta medianoche, vidas, regalos, checkpoints y el final.
public class GameManager : MonoBehaviour
{
    public static GameManager Instancia { get; private set; }

    [Header("Partida")]
    public float tiempoLimite = 180f;      // 3:00 hasta medianoche
    public int vidasIniciales = 3;
    public float duracionCuenta = 3f;

    [Header("Puntos")]
    public int puntosPorRegalo = 500;
    public int puntosPorSegundo = 10;
    public int puntosPorVida = 1000;

    [Header("Referencias")]
    public VidaJugador jugador;
    public Checkpoint checkpointInicial;
    public string escenaMenu = "MenuInicio";

    [Header("Nivel")]
    public int numeroNivel = 1;
    public string siguienteEscena = "";                      // vacío = es el último nivel
    public string mensajeInicio = "ZONA 1: LA FÁBRICA DE JUGUETES";
    public string mensajeMeta = "¡LLEGASTE AL ÁRBOL DE LA LUZ!";
    public string mensajeVictoria = "¡Rompiste la maldición!";

    public const string ClaveDesbloqueado = "NivelDesbloqueado";
    public static string ClaveRecord(int nivel) => "Record_" + nivel;
    public bool HaySiguienteNivel => !string.IsNullOrEmpty(siguienteEscena);

    public EstadoJuego Estado { get; private set; }
    public float TiempoRestante { get; private set; }
    public int Vidas { get; private set; }
    public int Regalos { get; private set; }
    public int TotalRegalos { get; private set; }
    public int Puntos { get; private set; }
    public int Record { get; private set; }
    public bool NuevoRecord { get; private set; }
    public Checkpoint CheckpointActual { get; private set; }

    public bool PuedeMoverse => Estado == EstadoJuego.Jugando;
    public int CuentaRegresiva => Mathf.CeilToInt(cuenta);

    float cuenta;
    int ultimoNumero;

    void Awake()
    {
        Instancia = this;
        Time.timeScale = 1f;
        Vidas = vidasIniciales;
        TiempoRestante = tiempoLimite;
        TotalRegalos = FindObjectsByType<Regalo>().Length;
        Record = PlayerPrefs.GetInt(ClaveRecord(numeroNivel), 0);
        Estado = EstadoJuego.Cuenta;
        cuenta = duracionCuenta;
        CheckpointActual = checkpointInicial;
    }

    void Start()
    {
        if (checkpointInicial != null) checkpointInicial.Activar(false);
    }

    void Update()
    {
        if (Estado == EstadoJuego.Cuenta)
        {
            cuenta -= Time.deltaTime;
            int numero = CuentaRegresiva;
            if (numero != ultimoNumero && numero > 0) AudioJuego.Sonar(Sfx.Cuenta);
            ultimoNumero = numero;

            if (cuenta <= 0f)
            {
                Estado = EstadoJuego.Jugando;
                AudioJuego.Sonar(Sfx.Corre);
                HUD.Avisar(mensajeInicio, 2.5f);
            }
        }
        else if (Estado == EstadoJuego.Jugando)
        {
            TiempoRestante -= Time.deltaTime;
            if (TiempoRestante <= 0f)
            {
                TiempoRestante = 0f;
                Derrota("¡Llegó la medianoche!");
            }
        }
    }

    // ---------- Llamados desde otros scripts ----------
    public void RecogerRegalo()
    {
        Regalos++;
        HUD.Avisar("¡REGALO! " + Regalos + " / " + TotalRegalos, 1.2f);
    }

    public void ActivarCheckpoint(Checkpoint cp)
    {
        if (CheckpointActual != null && CheckpointActual != cp) CheckpointActual.Desactivar();
        CheckpointActual = cp;
        cp.Activar(true);
    }

    // Devuelve true si todavía quedan vidas
    public bool PerderVida()
    {
        Vidas = Mathf.Max(0, Vidas - 1);
        if (Vidas <= 0)
        {
            Derrota("¡Te quedaste sin vidas!");
            return false;
        }
        HUD.Avisar("-1 VIDA", 1.2f);
        return true;
    }

    public void Victoria()
    {
        if (Estado != EstadoJuego.Jugando) return;
        Estado = EstadoJuego.Victoria;

        int segundos = Mathf.FloorToInt(TiempoRestante);
        Puntos = Regalos * puntosPorRegalo + segundos * puntosPorSegundo + Vidas * puntosPorVida;
        if (Puntos > Record)
        {
            Record = Puntos;
            NuevoRecord = true;
            PlayerPrefs.SetInt(ClaveRecord(numeroNivel), Record);
        }

        // Desbloquea el siguiente nivel
        if (PlayerPrefs.GetInt(ClaveDesbloqueado, 1) < numeroNivel + 1)
            PlayerPrefs.SetInt(ClaveDesbloqueado, numeroNivel + 1);
        PlayerPrefs.Save();

        AudioJuego.DetenerMusica();
        AudioJuego.Sonar(Sfx.Victoria);
        HUD.Avisar(mensajeMeta, 2.5f);
        StartCoroutine(MostrarFinal(true, mensajeVictoria, 2.5f));
    }

    public void Derrota(string motivo)
    {
        if (Estado == EstadoJuego.Victoria || Estado == EstadoJuego.Derrota) return;
        Estado = EstadoJuego.Derrota;
        AudioJuego.DetenerMusica();
        AudioJuego.Sonar(Sfx.Derrota);
        StartCoroutine(MostrarFinal(false, motivo, 1.5f));
    }

    IEnumerator MostrarFinal(bool gano, string motivo, float espera)
    {
        yield return new WaitForSeconds(espera);
        if (PantallaFinal.Instancia != null) PantallaFinal.Instancia.Mostrar(gano, motivo);
    }

    public void Reiniciar()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void SiguienteNivel()
    {
        Time.timeScale = 1f;
        if (HaySiguienteNivel) SceneManager.LoadScene(siguienteEscena);
        else IrAlMenu();
    }

    public void IrAlMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(escenaMenu);
    }
}
