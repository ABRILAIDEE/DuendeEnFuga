using UnityEngine;

// Esfera navideña gigante colgada que se balancea como péndulo (gira sobre el eje Z del punto donde cuelga).
public class Pendulo : MonoBehaviour, IObstaculoConVelocidad
{
    public float amplitud = 55f;     // grados hacia cada lado
    public float velocidad = 1.6f;   // qué tan rápido se balancea
    public float desfase = 0f;

    Quaternion rotacionInicial;

    void Start()
    {
        rotacionInicial = transform.rotation;
    }

    void Update()
    {
        float angulo = Mathf.Sin(Time.time * velocidad + desfase) * amplitud;
        transform.rotation = rotacionInicial * Quaternion.Euler(0f, 0f, angulo);
    }

    // Velocidad de un punto de la esfera (para empujar a Pino hacia donde va el péndulo)
    public Vector3 VelocidadEnPunto(Vector3 punto)
    {
        float omega = Mathf.Cos(Time.time * velocidad + desfase) * amplitud * velocidad * Mathf.Deg2Rad;
        Vector3 eje = transform.forward;
        return Vector3.Cross(eje * omega, punto - transform.position);
    }
}
