using UnityEngine;

// Bola de nieve lanzada por un muñequito: vuela en curva y empuja a Pino al pegarle.
public class ProyectilNieve : MonoBehaviour, IObstaculoConVelocidad
{
    public Vector3 velocidad;
    public float gravedad = -12f;
    public float vida = 4f;

    float tiempo;

    void Update()
    {
        velocidad.y += gravedad * Time.deltaTime;
        transform.position += velocidad * Time.deltaTime;
        tiempo += Time.deltaTime;
        if (tiempo > vida || transform.position.y < -20f) Destroy(gameObject);
    }

    // Se deshace al chocar con algo sólido (la Trampa del mismo objeto se encarga de empujar a Pino)
    void OnTriggerEnter(Collider other)
    {
        if (other.isTrigger) return;
        if (other.CompareTag("Player")) { Destroy(gameObject, 0.05f); return; }
        if (other.GetComponentInParent<MunecoLanzador>() != null) return;
        Destroy(gameObject);
    }

    public Vector3 VelocidadEnPunto(Vector3 punto) => velocidad;
}
