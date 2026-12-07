using UnityEngine;

// Zona de hielo: mientras Pino esté encima, resbala (le cuesta arrancar y frenar).
// Va en una caja "Is Trigger" justo encima del piso congelado.
public class PisoHielo : MonoBehaviour
{
    void OnTriggerStay(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        JugadorMovimiento mov = other.GetComponent<JugadorMovimiento>();
        if (mov != null) mov.MarcarHielo();
    }
}
