using UnityEngine;
using UnityEngine.InputSystem;

// Cámara en tercera persona que gira alrededor del duende con el mouse (o el stick derecho del mando),
// para poder ver a los lados y hacia atrás. Si una pared se interpone, la cámara se acerca.
public class CamaraSeguimiento : MonoBehaviour
{
    public Transform objetivo;

    [Header("Órbita")]
    public float distancia = 8.5f;
    public float alturaMirada = 1.5f;
    public float sensibilidadMouse = 0.15f;     // grados por píxel
    public float velocidadMando = 160f;         // grados por segundo con el stick derecho
    public float inclinacionInicial = 22f;
    public float inclinacionMin = -5f;
    public float inclinacionMax = 65f;

    [Header("Choques con el escenario")]
    public float radioChoque = 0.3f;
    public float distanciaMinima = 1.5f;

    float giro;          // ángulo horizontal (yaw)
    float inclinacion;   // ángulo vertical (pitch)
    float distanciaActual;
    Vector3 ultimaPosicionObjetivo;

    void Start()
    {
        inclinacion = inclinacionInicial;
        distanciaActual = distancia;
        if (objetivo != null) ultimaPosicionObjetivo = objetivo.position;
    }

    void LateUpdate()
    {
        if (objetivo == null) return;

        bool jugando = PuedeGirar();
        Cursor.lockState = jugando ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !jugando;

        if (jugando)
        {
            Vector2 delta = Vector2.zero;
            if (Mouse.current != null) delta += Mouse.current.delta.ReadValue() * sensibilidadMouse;
            if (Gamepad.current != null) delta += Gamepad.current.rightStick.ReadValue() * velocidadMando * Time.deltaTime;
            giro += delta.x;
            inclinacion = Mathf.Clamp(inclinacion - delta.y, inclinacionMin, inclinacionMax);
        }

        // Si el duende reaparece lejos (checkpoint), la cámara vuelve a mirar hacia adelante
        if (Vector3.Distance(objetivo.position, ultimaPosicionObjetivo) > 10f)
        {
            giro = 0f;
            inclinacion = inclinacionInicial;
        }
        ultimaPosicionObjetivo = objetivo.position;

        Vector3 centro = objetivo.position + Vector3.up * alturaMirada;
        Quaternion rotacion = Quaternion.Euler(inclinacion, giro, 0f);
        Vector3 direccion = rotacion * Vector3.back;

        // Acerca la cámara si algo sólido queda en medio
        float deseada = distancia;
        if (Physics.SphereCast(centro, radioChoque, direccion, out RaycastHit hit, distancia, ~0, QueryTriggerInteraction.Ignore))
            deseada = Mathf.Max(distanciaMinima, hit.distance - 0.1f);
        distanciaActual = deseada < distanciaActual ? deseada : Mathf.Lerp(distanciaActual, deseada, Time.deltaTime * 4f);

        transform.position = centro + direccion * distanciaActual;
        transform.rotation = rotacion;
    }

    bool PuedeGirar()
    {
        GameManager gm = GameManager.Instancia;
        if (gm == null || Time.timeScale == 0f) return false;
        return gm.Estado == EstadoJuego.Jugando || gm.Estado == EstadoJuego.Cuenta;
    }
}
