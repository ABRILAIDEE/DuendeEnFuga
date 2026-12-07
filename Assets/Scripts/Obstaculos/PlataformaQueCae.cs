using System.Collections;
using UnityEngine;

// Galleta de jengibre: tiembla al pisarla, cae después de un segundo y reaparece más tarde.
public class PlataformaQueCae : MonoBehaviour
{
    public float tiempoAntesDeCaer = 1f;
    public float tiempoReaparecer = 3f;
    public float temblor = 0.07f;

    Vector3 posicionInicial;
    bool activada;
    Renderer[] renderers;
    Collider[] colliders;

    void Start()
    {
        posicionInicial = transform.position;
        renderers = GetComponentsInChildren<Renderer>();
        colliders = GetComponentsInChildren<Collider>();
    }

    public void Pisar()
    {
        if (!activada) StartCoroutine(Caer());
    }

    IEnumerator Caer()
    {
        activada = true;
        AudioJuego.Sonar(Sfx.Crujido);

        // Tiembla
        float t = 0f;
        while (t < tiempoAntesDeCaer)
        {
            t += Time.deltaTime;
            transform.position = posicionInicial + Random.insideUnitSphere * temblor;
            yield return null;
        }

        // Cae
        float velocidad = 0f;
        t = 0f;
        while (t < 1.5f)
        {
            t += Time.deltaTime;
            velocidad += 25f * Time.deltaTime;
            transform.position += Vector3.down * velocidad * Time.deltaTime;
            yield return null;
        }
        Mostrar(false);

        // Reaparece en su lugar
        yield return new WaitForSeconds(tiempoReaparecer);
        transform.position = posicionInicial;
        Mostrar(true);
        t = 0f;
        while (t < 0.3f)
        {
            t += Time.deltaTime;
            transform.localScale = Vector3.one * Mathf.SmoothStep(0.3f, 1f, t / 0.3f);
            yield return null;
        }
        transform.localScale = Vector3.one;
        activada = false;
    }

    void Mostrar(bool visible)
    {
        foreach (Renderer r in renderers) r.enabled = visible;
        foreach (Collider c in colliders) c.enabled = visible;
    }
}
