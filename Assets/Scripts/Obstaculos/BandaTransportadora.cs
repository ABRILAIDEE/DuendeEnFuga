using UnityEngine;

// Banda transportadora: arrastra a Pino hacia atrás. La textura de la banda se desplaza para que se vea en movimiento.
// Va en una caja "Is Trigger" justo encima de la banda.
public class BandaTransportadora : MonoBehaviour
{
    public Vector3 direccion = Vector3.back;
    public float velocidad = 3.5f;
    public Renderer cinta;
    public float velocidadTextura = 0.6f;

    Material materialCinta;
    float desplazamiento;

    void Start()
    {
        if (cinta != null) materialCinta = cinta.material;
    }

    void Update()
    {
        if (materialCinta == null) return;
        desplazamiento += velocidadTextura * Time.deltaTime;
        materialCinta.SetTextureOffset("_BaseMap", new Vector2(0f, desplazamiento));
    }

    void OnTriggerStay(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        JugadorMovimiento mov = other.GetComponent<JugadorMovimiento>();
        if (mov != null) mov.Arrastrar(direccion.normalized * velocidad);
    }
}
