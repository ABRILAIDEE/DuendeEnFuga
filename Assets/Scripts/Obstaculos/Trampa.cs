using UnityEngine;

public enum TipoTrampa { Empujar, Danio }

// Lo que pasa al tocar un obstáculo:
//  - Empujar: lanza a Pino en la dirección en que se mueve el obstáculo (cajas, bastones).
//  - Danio: Pino pierde una vida y vuelve al checkpoint (martillos, bolas de nieve).
// Necesita un Collider marcado como "Is Trigger".
public class Trampa : MonoBehaviour
{
    public TipoTrampa tipo = TipoTrampa.Empujar;
    public float fuerzaEmpuje = 12f;
    public float fuerzaVertical = 5f;
    public float espera = 0.4f;

    float siguiente;
    ObstaculoMovil movil;
    IObstaculoConVelocidad conVelocidad;

    void Awake()
    {
        movil = GetComponentInParent<ObstaculoMovil>();
        conVelocidad = GetComponentInParent<IObstaculoConVelocidad>();
    }

    void OnTriggerEnter(Collider other) { Aplicar(other); }
    void OnTriggerStay(Collider other) { Aplicar(other); }

    void Aplicar(Collider other)
    {
        if (Time.time < siguiente || !other.CompareTag("Player")) return;
        if (tipo == TipoTrampa.Danio && movil != null && !movil.EstaGolpeando()) return; // martillo quieto: no daña
        GameManager gm = GameManager.Instancia;
        if (gm != null && gm.Estado != EstadoJuego.Jugando) return;
        siguiente = Time.time + espera;

        if (tipo == TipoTrampa.Danio)
        {
            VidaJugador vida = other.GetComponent<VidaJugador>();
            if (vida != null) vida.RecibirDanio();
            return;
        }

        JugadorMovimiento mov = other.GetComponent<JugadorMovimiento>();
        if (mov == null) return;
        mov.Empujar(DireccionEmpuje(other.transform.position) * fuerzaEmpuje + Vector3.up * fuerzaVertical);
        AudioJuego.Sonar(Sfx.Empujon);
    }

    Vector3 DireccionEmpuje(Vector3 jugador)
    {
        // Hacia afuera del obstáculo...
        Vector3 afuera = jugador - transform.position;
        afuera.y = 0f;
        afuera = afuera.sqrMagnitude > 0.01f ? afuera.normalized : -transform.forward;

        // ...y en la dirección en que se mueve
        Vector3 vel = Vector3.zero;
        if (conVelocidad != null) vel = conVelocidad.VelocidadEnPunto(jugador);
        vel.y = 0f;

        if (vel.sqrMagnitude < 0.1f) return afuera;
        return (vel.normalized + afuera * 0.5f).normalized;
    }
}
