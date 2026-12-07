using UnityEngine;

// Lanza bolas de nieve gigantes rampa abajo cada cierto tiempo.
public class GeneradorBolasNieve : MonoBehaviour
{
    public GameObject prefabBola;
    public float intervalo = 2.2f;
    public float rangoX = 2.4f;
    public Vector3 velocidadInicial = new Vector3(0f, 0f, -3f);
    public float zDestruir = 122.5f;        // al llegar al pie de la rampa se deshacen
    public float distanciaActivacion = 50f; // solo lanza si el jugador está cerca

    float siguiente;

    void Update()
    {
        GameManager gm = GameManager.Instancia;
        if (prefabBola == null || gm == null || gm.Estado != EstadoJuego.Jugando || gm.jugador == null) return;
        if (Vector3.Distance(gm.jugador.transform.position, transform.position) > distanciaActivacion) return;
        if (Time.time < siguiente) return;
        siguiente = Time.time + intervalo * Random.Range(0.8f, 1.2f);

        Vector3 pos = transform.position + transform.right * Random.Range(-rangoX, rangoX);
        GameObject bola = Instantiate(prefabBola, pos, Random.rotation);
        Rigidbody rb = bola.GetComponent<Rigidbody>();
        if (rb != null) rb.linearVelocity = velocidadInicial;
        BolaNieve b = bola.GetComponent<BolaNieve>();
        if (b != null) b.zDestruir = zDestruir;
    }
}
