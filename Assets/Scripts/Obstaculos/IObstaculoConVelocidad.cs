using UnityEngine;

// Obstáculos que se mueven: la Trampa les pregunta su velocidad para empujar a Pino en esa dirección.
public interface IObstaculoConVelocidad
{
    Vector3 VelocidadEnPunto(Vector3 punto);
}
