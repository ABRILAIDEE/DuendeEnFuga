using System.Collections;
using UnityEngine;

// Carámbano de hielo colgado: cuando Pino pasa debajo, tiembla, cae y le quita una vida si lo alcanza.
// Después de un rato vuelve a formarse en su lugar.
public class Carambano : MonoBehaviour
{
    public float radioAviso = 2.2f;       // distancia horizontal a la que se suelta
    public float tiempoTemblor = 0.5f;
    public float tiempoReaparecer = 3f;
    public float alturaSuelo = 6f;        // altura del techo donde se rompe

    Vector3 posicionInicial;
    bool cayendo;
    bool activo;
    Renderer[] renderers;

    void Start()
    {
        posicionInicial = transform.position;
        renderers = GetComponentsInChildren<Renderer>();
    }

    void Update()
    {
        if (activo) return;
        GameManager gm = GameManager.Instancia;
        if (gm == null || gm.Estado != EstadoJuego.Jugando || gm.jugador == null) return;

        Vector3 j = gm.jugador.transform.position;
        Vector3 d = j - transform.position;
        d.y = 0f;
        if (d.magnitude < radioAviso && j.y < transform.position.y) StartCoroutine(Caer());
    }

    IEnumerator Caer()
    {
        activo = true;
        AudioJuego.Sonar(Sfx.Crujido);

        // Tiembla como aviso
        float t = 0f;
        while (t < tiempoTemblor)
        {
            t += Time.deltaTime;
            transform.position = posicionInicial + new Vector3(Mathf.Sin(t * 80f), 0f, Mathf.Cos(t * 65f)) * 0.05f;
            yield return null;
        }

        // Cae
        cayendo = true;
        float velocidad = 0f;
        while (transform.position.y > alturaSuelo)
        {
            velocidad += 30f * Time.deltaTime;
            transform.position += Vector3.down * velocidad * Time.deltaTime;
            yield return null;
        }
        cayendo = false;
        AudioJuego.Sonar(Sfx.Crujido);
        foreach (Renderer r in renderers) r.enabled = false;

        // Se vuelve a formar
        yield return new WaitForSeconds(tiempoReaparecer);
        transform.position = posicionInicial;
        foreach (Renderer r in renderers) r.enabled = true;
        activo = false;
    }

    void OnTriggerEnter(Collider other)
    {
        if (!cayendo || !other.CompareTag("Player")) return;
        VidaJugador vida = other.GetComponent<VidaJugador>();
        if (vida != null) vida.RecibirDanio();
    }
}
