using UnityEngine;

// Gira un obstáculo sobre su eje vertical (bastones de caramelo que barren el lago).
public class ObstaculoGiratorio : MonoBehaviour, IObstaculoConVelocidad
{
    public float velocidad = 70f; // grados por segundo (negativo = al revés)

    void Update()
    {
        transform.Rotate(0f, velocidad * Time.deltaTime, 0f, Space.World);
    }

    // Velocidad en un punto del obstáculo (giro = velocidad tangente)
    public Vector3 VelocidadEnPunto(Vector3 punto)
    {
        Vector3 radio = punto - transform.position;
        radio.y = 0f;
        return Vector3.Cross(Vector3.up * velocidad * Mathf.Deg2Rad, radio);
    }
}
