using UnityEngine;

// Bola de nieve gigante: rueda con física y se deshace al llegar al pie de la rampa o al caer.
[RequireComponent(typeof(Rigidbody))]
public class BolaNieve : MonoBehaviour
{
    public float vida = 10f;
    public float zDestruir = -1000f;

    float tiempo;
    bool deshaciendo;
    Vector3 escalaInicial;

    void Start()
    {
        escalaInicial = transform.localScale;
    }

    void Update()
    {
        tiempo += Time.deltaTime;
        if (!deshaciendo && (tiempo > vida || transform.position.z < zDestruir || transform.position.y < -20f))
            deshaciendo = true;

        if (deshaciendo)
        {
            transform.localScale = Vector3.MoveTowards(transform.localScale, Vector3.zero, 6f * Time.deltaTime);
            if (transform.localScale.x <= 0.05f) Destroy(gameObject);
        }
        else if (transform.localScale != escalaInicial)
        {
            transform.localScale = escalaInicial;
        }
    }
}
