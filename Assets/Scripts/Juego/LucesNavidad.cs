using UnityEngine;

// Guirnalda de focos: cambian de color y parpadean (algunos fallan, como en una Navidad embrujada).
public class LucesNavidad : MonoBehaviour
{
    public Color[] colores =
    {
        new Color(0.6f, 0.2f, 1f), new Color(0.2f, 0.5f, 1f), new Color(1f, 0.15f, 0.3f), new Color(0.2f, 1f, 0.5f)
    };
    public float intensidad = 4f;
    public float velocidad = 1.5f;
    [Range(0f, 1f)] public float probabilidadFalla = 0.15f;

    Renderer[] focos;
    MaterialPropertyBlock bloque;
    float[] fases;

    void Start()
    {
        focos = GetComponentsInChildren<Renderer>();
        bloque = new MaterialPropertyBlock();
        fases = new float[focos.Length];
        for (int i = 0; i < fases.Length; i++) fases[i] = Random.Range(0f, 10f);
    }

    void Update()
    {
        for (int i = 0; i < focos.Length; i++)
        {
            int indice = (i + Mathf.FloorToInt(Time.time * velocidad)) % colores.Length;
            Color c = colores[indice];

            // Parpadeo tenebroso: a veces un foco se apaga un instante
            float ruido = Mathf.PerlinNoise(Time.time * 3f, fases[i]);
            float brillo = ruido < probabilidadFalla ? 0.05f : intensidad;

            focos[i].GetPropertyBlock(bloque);
            bloque.SetColor("_BaseColor", c);
            bloque.SetColor("_EmissionColor", c * brillo);
            focos[i].SetPropertyBlock(bloque);
        }
    }
}
