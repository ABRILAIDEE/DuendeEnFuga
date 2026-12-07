using UnityEngine;

// Chimenea trampolín: al pisarla, una bocanada de humo lanza a Pino muy alto.
// Va en una caja "Is Trigger" encima de la chimenea.
public class Trampolin : MonoBehaviour
{
    public float fuerza = 18f;
    public ParticleSystem humo;

    float siguiente;

    void OnTriggerEnter(Collider other) { Lanzar(other); }
    void OnTriggerStay(Collider other) { Lanzar(other); }

    void Lanzar(Collider other)
    {
        if (Time.time < siguiente || !other.CompareTag("Player")) return;
        JugadorMovimiento mov = other.GetComponent<JugadorMovimiento>();
        if (mov == null) return;

        siguiente = Time.time + 0.5f;
        mov.Impulsar(fuerza);
        if (humo != null) humo.Emit(25);
        AudioJuego.Sonar(Sfx.Rebote);
    }
}
