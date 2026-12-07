using UnityEngine;

public enum ModoMovimiento { IdaVuelta, Golpe }

// Mueve un obstáculo:
//  - IdaVuelta: va y viene suavemente (cajas de regalo).
//  - Golpe: espera arriba, baja de golpe, espera y sube despacio (martillos).
[DefaultExecutionOrder(-50)] // se mueve antes que el jugador (para que los trineos lo lleven sin temblar)
public class ObstaculoMovil : MonoBehaviour, IObstaculoConVelocidad
{
    public ModoMovimiento modo = ModoMovimiento.IdaVuelta;
    public Vector3 desplazamiento = new Vector3(4f, 0f, 0f);
    public float velocidad = 1.5f;
    public float desfase = 0f;

    [Header("Solo modo Golpe")]
    public float tiempoArriba = 1f;
    public float tiempoBajada = 0.15f;
    public float tiempoAbajo = 0.5f;
    public float tiempoSubida = 0.9f;

    Vector3 posicionInicial;
    float progresoAnterior;

    void Start()
    {
        posicionInicial = transform.position;
    }

    void Update()
    {
        float progreso = Progreso(Time.time + desfase);
        transform.position = posicionInicial + desplazamiento * progreso + Temblor();

        // Sonido del martillo al golpear (solo si el jugador está cerca)
        if (modo == ModoMovimiento.Golpe && progreso >= 1f && progresoAnterior < 1f && JugadorCerca(14f))
            AudioJuego.Sonar(Sfx.Golpe);
        progresoAnterior = progreso;
    }

    float Progreso(float t)
    {
        if (modo == ModoMovimiento.IdaVuelta)
            return Mathf.Sin(t * velocidad);

        float ciclo = tiempoArriba + tiempoBajada + tiempoAbajo + tiempoSubida;
        float c = Mathf.Repeat(t, ciclo);
        if (c < tiempoArriba) return 0f;
        c -= tiempoArriba;
        if (c < tiempoBajada) { float k = c / tiempoBajada; return k * k; }
        c -= tiempoBajada;
        if (c < tiempoAbajo) return 1f;
        c -= tiempoAbajo;
        return 1f - c / tiempoSubida;
    }

    // Martillo: tiembla un momento antes de caer, como aviso
    Vector3 Temblor()
    {
        if (modo != ModoMovimiento.Golpe) return Vector3.zero;
        float ciclo = tiempoArriba + tiempoBajada + tiempoAbajo + tiempoSubida;
        float c = Mathf.Repeat(Time.time + desfase, ciclo);
        if (c < tiempoArriba - 0.45f || c >= tiempoArriba) return Vector3.zero;
        return new Vector3(Mathf.Sin(Time.time * 70f), 0f, Mathf.Cos(Time.time * 55f)) * 0.07f;
    }

    // Martillo: solo hace daño mientras cae y justo al golpear (no cuando ya está abajo o subiendo)
    public bool EstaGolpeando()
    {
        if (modo != ModoMovimiento.Golpe) return true;
        float ciclo = tiempoArriba + tiempoBajada + tiempoAbajo + tiempoSubida;
        float c = Mathf.Repeat(Time.time + desfase, ciclo) - tiempoArriba;
        return c >= 0f && c < tiempoBajada + 0.1f;
    }

    // Velocidad actual del obstáculo (la usa la trampa para empujar en la dirección correcta)
    public Vector3 VelocidadEnPunto(Vector3 punto) => VelocidadActual();

    public Vector3 VelocidadActual()
    {
        float dt = 0.02f;
        float t = Time.time + desfase;
        return desplazamiento * (Progreso(t + dt) - Progreso(t)) / dt;
    }

    bool JugadorCerca(float distancia)
    {
        GameManager gm = GameManager.Instancia;
        return gm != null && gm.jugador != null &&
               Vector3.Distance(gm.jugador.transform.position, transform.position) < distancia;
    }
}
