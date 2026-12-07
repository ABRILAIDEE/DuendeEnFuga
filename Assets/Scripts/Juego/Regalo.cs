using UnityEngine;

// Regalo coleccionable: gira, flota y suma al contador al tocarlo.
public class Regalo : MonoBehaviour
{
    public float velocidadGiro = 90f;
    public float alturaFlotacion = 0.2f;

    Vector3 posicionInicial;
    float fase;
    bool recogido;
    float tiempoRecogido;

    void Start()
    {
        posicionInicial = transform.position;
        fase = Random.Range(0f, 6f);
    }

    void Update()
    {
        transform.Rotate(0f, velocidadGiro * Time.deltaTime, 0f, Space.World);

        if (!recogido)
        {
            float y = Mathf.Sin(Time.time * 2.5f + fase) * alturaFlotacion;
            transform.position = posicionInicial + Vector3.up * y;
        }
        else
        {
            // Animación al recogerlo: sube y se encoge
            tiempoRecogido += Time.deltaTime;
            transform.position += Vector3.up * 4f * Time.deltaTime;
            transform.localScale = Vector3.one * Mathf.Max(0f, 1f - tiempoRecogido * 3f);
            if (tiempoRecogido > 0.35f) Destroy(gameObject);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (recogido || !other.CompareTag("Player")) return;
        GameManager gm = GameManager.Instancia;
        if (gm == null || gm.Estado != EstadoJuego.Jugando) return;

        recogido = true;
        gm.RecogerRegalo();
        AudioJuego.Sonar(Sfx.Regalo);
    }
}
