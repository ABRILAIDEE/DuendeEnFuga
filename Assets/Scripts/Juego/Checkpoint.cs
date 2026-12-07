using UnityEngine;

// Punto de control: al pasar, Pino reaparecerá aquí si pierde una vida.
public class Checkpoint : MonoBehaviour
{
    public string mensaje = "¡PUNTO DE CONTROL!";
    public Transform puntoReaparicion;
    public Renderer[] faroles;
    public Light luz;
    public Color colorApagado = new Color(0.45f, 0.2f, 0.8f);
    public Color colorActivo = new Color(1f, 0.75f, 0.25f);

    public bool Activo { get; private set; }

    public Vector3 PuntoReaparicion =>
        (puntoReaparicion != null ? puntoReaparicion.position : transform.position) + Vector3.up * 0.1f;

    void Start()
    {
        Pintar(Activo);
    }

    void OnTriggerEnter(Collider other)
    {
        if (Activo || !other.CompareTag("Player")) return;
        GameManager gm = GameManager.Instancia;
        if (gm == null || gm.Estado != EstadoJuego.Jugando) return;
        gm.ActivarCheckpoint(this);
    }

    public void Activar(bool conAviso)
    {
        Activo = true;
        Pintar(true);
        if (conAviso)
        {
            AudioJuego.Sonar(Sfx.Checkpoint);
            HUD.Avisar(mensaje, 2.5f);
        }
    }

    public void Desactivar()
    {
        Activo = false;
        Pintar(false);
    }

    void Pintar(bool activo)
    {
        Color c = activo ? colorActivo : colorApagado;
        foreach (Renderer r in faroles)
        {
            if (r == null) continue;
            r.material.SetColor("_BaseColor", c);
            r.material.SetColor("_EmissionColor", c * (activo ? 4f : 1.5f));
        }
        if (luz != null)
        {
            luz.color = c;
            luz.intensity = activo ? 6f : 2f;
        }
    }
}
