using UnityEngine;

// Vidas de Pino: al recibir daño o caer al vacío pierde una vida y reaparece en el último checkpoint.
[RequireComponent(typeof(JugadorMovimiento))]
public class VidaJugador : MonoBehaviour
{
    public float alturaCaida = -12f;
    public float tiempoInvulnerable = 1.5f;

    JugadorMovimiento movimiento;
    Renderer[] partes;
    float invulnerableHasta;

    public bool Invulnerable => Time.time < invulnerableHasta;

    void Awake()
    {
        movimiento = GetComponent<JugadorMovimiento>();
        partes = GetComponentsInChildren<Renderer>();
    }

    void Update()
    {
        if (transform.position.y < alturaCaida) RecibirDanio(true);

        // Parpadeo mientras es invulnerable
        bool visible = !Invulnerable || Mathf.Repeat(Time.time * 12f, 1f) > 0.4f;
        foreach (Renderer r in partes) r.enabled = visible;
    }

    public void RecibirDanio(bool porCaida = false)
    {
        GameManager gm = GameManager.Instancia;
        if (gm == null || gm.Estado != EstadoJuego.Jugando) return;
        if (!porCaida && Invulnerable) return;

        AudioJuego.Sonar(porCaida ? Sfx.Caida : Sfx.Danio);
        if (gm.PerderVida()) Reaparecer();
    }

    void Reaparecer()
    {
        Checkpoint cp = GameManager.Instancia.CheckpointActual;
        Vector3 destino = cp != null ? cp.PuntoReaparicion : transform.position;
        movimiento.Teletransportar(destino);
        invulnerableHasta = Time.time + tiempoInvulnerable;
    }
}
