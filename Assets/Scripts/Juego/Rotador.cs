using UnityEngine;

// Gira un objeto sin parar (cámara del menú, estrella del árbol, etc.).
public class Rotador : MonoBehaviour
{
    public Vector3 velocidad = new Vector3(0f, 10f, 0f);

    void Update()
    {
        transform.Rotate(velocidad * Time.deltaTime, Space.World);
    }
}
