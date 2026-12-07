using UnityEngine;

// Muestra el duende elegido en el menú (Pino o Canela). Los dos juegan igual: solo cambia el aspecto.
// Se ejecuta antes que los demás scripts para que JugadorMovimiento y VidaJugador usen el modelo correcto.
[DefaultExecutionOrder(-100)]
public class AparienciaJugador : MonoBehaviour
{
    public const string ClavePersonaje = "Personaje";

    public Transform[] modelos;
    public string[] nombres = { "PINO", "CANELA" };
    public int indiceForzado = -1; // en el menú cada duende muestra siempre su propio modelo

    public int Indice { get; private set; }
    public string Nombre => nombres[Indice];

    public static int Elegido => PlayerPrefs.GetInt(ClavePersonaje, 0);

    void Awake()
    {
        Indice = Mathf.Clamp(indiceForzado >= 0 ? indiceForzado : Elegido, 0, modelos.Length - 1);
        for (int i = 0; i < modelos.Length; i++) modelos[i].gameObject.SetActive(i == Indice);

        JugadorMovimiento mov = GetComponent<JugadorMovimiento>();
        if (mov != null) mov.modelo = modelos[Indice];
    }
}
