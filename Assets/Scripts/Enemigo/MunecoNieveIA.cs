using UnityEngine;
using UnityEngine.AI;

public enum EstadoMuneco
{
    Esperar,    // enterrado en la nieve, invisible
    Aparecer,   // sale de la nieve
    Perseguir,  // persigue a Pino con NavMesh
    Atacar,     // alcanzó a Pino: le quita una vida
    Regresar    // vuelve a su escondite
}

// Escarcha, el muñeco de nieve malvado. Máquina de estados finitos + NavMeshAgent.
[RequireComponent(typeof(NavMeshAgent))]
public class MunecoNieveIA : MonoBehaviour
{
    [Header("Referencias")]
    public Transform jugador;
    public Transform modelo;

    [Header("Detección")]
    public float rangoDeteccion = 14f;
    public float rangoPerdida = 30f;
    public float rangoAtaque = 1.6f;
    public float diferenciaAltura = 3f;   // solo persigue si Pino está en el bosque (mismo nivel)

    [Header("Movimiento")]
    public float velocidadPersecucion = 5.5f;
    public float velocidadRegreso = 3.5f;
    public float tiempoAparecer = 0.8f;

    [Header("Estado actual")]
    [SerializeField] EstadoMuneco estadoActual;

    NavMeshAgent agente;
    VidaJugador vidaJugador;
    Vector3 escondite;
    float tiempoEstado;

    public EstadoMuneco Estado => estadoActual;

    void Start()
    {
        agente = GetComponent<NavMeshAgent>();
        escondite = transform.position;
        if (jugador != null) vidaJugador = jugador.GetComponent<VidaJugador>();
        CambiarEstado(EstadoMuneco.Esperar);
    }

    void Update()
    {
        if (jugador == null || !agente.isOnNavMesh) return;

        // Si la partida terminó, se queda quieto
        GameManager gm = GameManager.Instancia;
        if (gm != null && gm.Estado != EstadoJuego.Jugando)
        {
            agente.isStopped = true;
            return;
        }

        tiempoEstado += Time.deltaTime;

        switch (estadoActual)
        {
            case EstadoMuneco.Esperar: Esperar(); break;
            case EstadoMuneco.Aparecer: Aparecer(); break;
            case EstadoMuneco.Perseguir: Perseguir(); break;
            case EstadoMuneco.Atacar: Atacar(); break;
            case EstadoMuneco.Regresar: Regresar(); break;
        }

        // Da saltitos mientras se mueve
        if (modelo != null && estadoActual != EstadoMuneco.Esperar && estadoActual != EstadoMuneco.Aparecer)
        {
            float salto = agente.velocity.magnitude > 0.5f ? Mathf.Abs(Mathf.Sin(Time.time * 9f)) * 0.25f : 0f;
            modelo.localPosition = Vector3.up * salto;
        }
    }

    void CambiarEstado(EstadoMuneco nuevo)
    {
        estadoActual = nuevo;
        tiempoEstado = 0f;
        if (!agente.isOnNavMesh) return;

        agente.isStopped = false;
        switch (nuevo)
        {
            case EstadoMuneco.Esperar:
                agente.isStopped = true;
                agente.ResetPath();
                if (modelo != null) modelo.localScale = Vector3.zero;
                break;
            case EstadoMuneco.Aparecer:
                agente.isStopped = true;
                AudioJuego.Sonar(Sfx.Aparicion);
                HUD.Avisar("¡ESCARCHA DESPERTÓ! ¡CORRE!", 2f);
                break;
            case EstadoMuneco.Perseguir:
                agente.speed = velocidadPersecucion;
                break;
            case EstadoMuneco.Atacar:
                agente.isStopped = true;
                agente.ResetPath();
                break;
            case EstadoMuneco.Regresar:
                agente.speed = velocidadRegreso;
                agente.SetDestination(escondite);
                break;
        }
        Debug.Log("Escarcha: " + nuevo);
    }

    void Esperar()
    {
        if (PuedeVerAlJugador(rangoDeteccion)) CambiarEstado(EstadoMuneco.Aparecer);
    }

    void Aparecer()
    {
        // Sale de la nieve creciendo
        float k = Mathf.Clamp01(tiempoEstado / tiempoAparecer);
        float rebote = 1f + Mathf.Sin(k * Mathf.PI) * 0.25f;
        if (modelo != null) modelo.localScale = Vector3.one * k * rebote;
        if (k >= 1f)
        {
            if (modelo != null) modelo.localScale = Vector3.one;
            CambiarEstado(EstadoMuneco.Perseguir);
        }
    }

    void Perseguir()
    {
        if (!PuedeVerAlJugador(rangoPerdida))
        {
            CambiarEstado(EstadoMuneco.Regresar);
            return;
        }
        if (DistanciaJugador() <= rangoAtaque)
        {
            CambiarEstado(EstadoMuneco.Atacar);
            return;
        }
        agente.SetDestination(jugador.position);
    }

    void Atacar()
    {
        if (vidaJugador != null) vidaJugador.RecibirDanio();
        CambiarEstado(EstadoMuneco.Regresar);
    }

    void Regresar()
    {
        // Si Pino vuelve a acercarse (y ya no parpadea), lo persigue otra vez
        bool invulnerable = vidaJugador != null && vidaJugador.Invulnerable;
        if (!invulnerable && PuedeVerAlJugador(rangoDeteccion))
        {
            CambiarEstado(EstadoMuneco.Perseguir);
            return;
        }
        if (!agente.pathPending && agente.remainingDistance <= 0.6f)
            CambiarEstado(EstadoMuneco.Esperar);
    }

    bool PuedeVerAlJugador(float rango)
    {
        bool mismoNivel = Mathf.Abs(jugador.position.y - transform.position.y) < diferenciaAltura;
        return mismoNivel && DistanciaJugador() <= rango;
    }

    float DistanciaJugador()
    {
        Vector3 a = transform.position, b = jugador.position;
        a.y = b.y = 0f;
        return Vector3.Distance(a, b);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, rangoDeteccion);
        Gizmos.color = Color.gray;
        Gizmos.DrawWireSphere(transform.position, rangoPerdida);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, rangoAtaque);
    }
}
