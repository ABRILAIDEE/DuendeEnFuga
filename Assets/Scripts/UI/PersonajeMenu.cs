using UnityEngine;

// Duende del menú: da saltitos y crece un poco cuando está seleccionado.
public class PersonajeMenu : MonoBehaviour
{
    public bool resaltado;

    Vector3 posicionBase;
    Vector3 escalaBase;

    void Awake()
    {
        posicionBase = transform.localPosition;
        escalaBase = transform.localScale;
    }

    void Update()
    {
        float salto = resaltado ? Mathf.Abs(Mathf.Sin(Time.time * 6f)) * 0.45f : 0f;
        transform.localPosition = posicionBase + Vector3.up * salto;
        Vector3 escala = escalaBase * (resaltado ? 1.2f : 1f);
        transform.localScale = Vector3.Lerp(transform.localScale, escala, Time.deltaTime * 8f);
    }
}
