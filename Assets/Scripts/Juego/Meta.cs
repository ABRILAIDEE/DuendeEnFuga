using System.Collections;
using UnityEngine;

// El Árbol de la Luz: al tocarlo se encienden sus luces y Pino gana.
public class Meta : MonoBehaviour
{
    public Renderer[] luces;
    public Renderer estrella;
    public Light luzArbol;
    public Transform despegar;   // opcional: el trineo de Santa sale volando al ganar
    public Color[] colores =
    {
        new Color(1f, 0.2f, 0.2f), new Color(1f, 0.8f, 0.2f), new Color(0.3f, 1f, 0.4f), new Color(0.4f, 0.6f, 1f)
    };

    bool alcanzada;

    void Start()
    {
        // Al inicio el árbol está "maldito": apagado
        foreach (Renderer r in luces) r.material.SetColor("_EmissionColor", Color.black);
        if (estrella != null) estrella.material.SetColor("_EmissionColor", new Color(0.3f, 0.25f, 0.1f));
        if (luzArbol != null) luzArbol.intensity = 0f;
    }

    void OnTriggerEnter(Collider other)
    {
        if (alcanzada || !other.CompareTag("Player")) return;
        GameManager gm = GameManager.Instancia;
        if (gm == null || gm.Estado != EstadoJuego.Jugando) return;

        alcanzada = true;
        gm.Victoria();
        StartCoroutine(Encender());
        if (despegar != null) StartCoroutine(Despegar());
    }

    IEnumerator Encender()
    {
        for (int i = 0; i < luces.Length; i++)
        {
            Color c = colores[i % colores.Length];
            luces[i].material.SetColor("_BaseColor", c);
            luces[i].material.SetColor("_EmissionColor", c * 5f);
            yield return new WaitForSeconds(0.05f);
        }
        if (estrella != null) estrella.material.SetColor("_EmissionColor", new Color(1f, 0.85f, 0.3f) * 8f);

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime;
            if (luzArbol != null) luzArbol.intensity = Mathf.Lerp(0f, 12f, t);
            yield return null;
        }
    }

    // El trineo de Santa se eleva y se aleja volando
    IEnumerator Despegar()
    {
        yield return new WaitForSeconds(0.8f);
        float t = 0f;
        Vector3 inicio = despegar.position;
        while (t < 4f)
        {
            t += Time.deltaTime;
            despegar.position = inicio + new Vector3(0f, t * t * 1.5f, t * 6f);
            despegar.rotation = Quaternion.Euler(-Mathf.Min(20f, t * 10f), 0f, 0f);
            yield return null;
        }
    }
}
