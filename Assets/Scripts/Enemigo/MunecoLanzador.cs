using UnityEngine;

// Muñequito de nieve que gira hacia Pino y le lanza bolas de nieve en curva cuando está cerca.
public class MunecoLanzador : MonoBehaviour
{
    public GameObject prefabProyectil;
    public Transform puntoLanzamiento;
    public float rango = 20f;
    public float intervalo = 2.2f;
    public float tiempoVuelo = 1.1f;   // segundos que tarda la bola en llegar
    public float gravedadProyectil = -12f;

    float siguiente;

    void Start()
    {
        siguiente = Time.time + Random.Range(0.5f, intervalo);
    }

    void Update()
    {
        GameManager gm = GameManager.Instancia;
        if (gm == null || gm.Estado != EstadoJuego.Jugando || gm.jugador == null) return;

        Vector3 objetivo = gm.jugador.transform.position + Vector3.up * 0.9f;
        Vector3 hacia = objetivo - transform.position;
        hacia.y = 0f;
        if (hacia.magnitude > rango) return;

        // Gira para mirar a Pino
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(hacia), Time.deltaTime * 5f);

        if (Time.time < siguiente) return;
        siguiente = Time.time + intervalo * Random.Range(0.85f, 1.15f);
        Lanzar(objetivo, gm.jugador.GetComponent<JugadorMovimiento>());
    }

    void Lanzar(Vector3 objetivo, JugadorMovimiento mov)
    {
        if (prefabProyectil == null) return;

        // Apunta un poco adelante de donde va Pino
        if (mov != null) objetivo += mov.Velocidad * tiempoVuelo * 0.6f;

        Vector3 inicio = puntoLanzamiento != null ? puntoLanzamiento.position : transform.position + Vector3.up * 1.5f;
        float t = tiempoVuelo;
        Vector3 vel = (objetivo - inicio) / t;
        vel.y -= 0.5f * gravedadProyectil * t; // compensa la caída para que llegue al objetivo

        GameObject bola = Instantiate(prefabProyectil, inicio, Quaternion.identity);
        ProyectilNieve p = bola.GetComponent<ProyectilNieve>();
        p.velocidad = vel;
        p.gravedad = gravedadProyectil;
        AudioJuego.Sonar(Sfx.Lanzar);
    }
}
