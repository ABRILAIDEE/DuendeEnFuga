using System.IO;
using UnityEditor;
using UnityEngine;

// Cielo nocturno generado por código: degradado, estrellas, luna, aurora boreal y montañas con pueblitos.
// Se guarda como una imagen panorámica (360°) y se usa como Skybox.
public static partial class ConstructorJuego
{
    // Color del horizonte: la niebla usa el mismo para que lo lejano se funda con el cielo
    static readonly Color ColorHorizonte = new Color(0.3f, 0.15f, 0.4f);

    static Material mCielo;

    static void CrearCielo()
    {
        const int W = 2048, H = 1024;
        Color zenit = new Color(0.015f, 0.015f, 0.06f);
        Color medio = new Color(0.07f, 0.045f, 0.2f);
        Color abajo = new Color(0.09f, 0.05f, 0.14f);
        Color[] px = new Color[W * H];
        System.Random azar = new System.Random(5);

        // Dirección hacia donde avanza el nivel (+Z) en la imagen panorámica
        const float uFrente = 0.25f;

        for (int y = 0; y < H; y++)
        {
            float e = (y + 0.5f) / H * 180f - 90f; // elevación en grados
            for (int x = 0; x < W; x++)
            {
                float u = x / (float)W;
                Color c;
                if (e < 0f) c = Color.Lerp(ColorHorizonte, abajo, Mathf.Clamp01(-e / 12f));
                else
                {
                    float k = e / 90f;
                    c = k < 0.25f ? Color.Lerp(ColorHorizonte, medio, Mathf.SmoothStep(0f, 1f, k / 0.25f))
                                  : Color.Lerp(medio, zenit, (k - 0.25f) / 0.75f);
                }

                // Aurora boreal: cortinas verdes y moradas que ondulan
                if (e > 4f)
                {
                    float centro = 30f + 7f * Mathf.Sin(u * Mathf.PI * 6f + 1f) + 3f * Mathf.Sin(u * Mathf.PI * 14f);
                    float d = (e - centro) / 8f;
                    float banda = Mathf.Exp(-d * d);
                    float cortina = 0.55f + 0.45f * Mathf.Sin(u * Mathf.PI * 180f + 3f * Mathf.Sin(u * Mathf.PI * 10f));
                    float du = Mathf.Repeat(u - uFrente + 0.5f, 1f) - 0.5f;
                    float zona = 0.25f + 0.75f * Mathf.Exp(-(du / 0.2f) * (du / 0.2f));
                    Color aurora = Color.Lerp(new Color(0.1f, 0.95f, 0.55f), new Color(0.65f, 0.3f, 1f), Mathf.Clamp01((e - centro) / 14f + 0.5f));
                    c += aurora * banda * cortina * zona * 0.4f;
                }
                px[y * W + x] = c;
            }
        }

        // Estrellas (más arriba hay más)
        for (int i = 0; i < 5000; i++)
        {
            int x = azar.Next(W);
            float elev = Mathf.Pow((float)azar.NextDouble(), 0.7f) * 88f + 2f;
            int y = Mathf.Clamp((int)((elev + 90f) / 180f * H), 0, H - 1);
            float brillo = 0.3f + 0.7f * (float)azar.NextDouble() * (float)azar.NextDouble();
            Color estrella = Color.Lerp(new Color(0.8f, 0.85f, 1f), new Color(1f, 0.9f, 0.75f), (float)azar.NextDouble()) * brillo;
            px[y * W + x] += estrella;
            if (brillo > 0.75f)
            {
                px[y * W + (x + 1) % W] += estrella * 0.5f;
                if (y + 1 < H) px[(y + 1) * W + x] += estrella * 0.5f;
            }
        }

        // Luna llena con brillo alrededor
        float uLuna = uFrente - 0.06f, eLuna = 17f, radio = 3.4f;
        for (int y = 0; y < H; y++)
        {
            float e = (y + 0.5f) / H * 180f - 90f;
            if (Mathf.Abs(e - eLuna) > 35f) continue;
            for (int x = 0; x < W; x++)
            {
                float du = (Mathf.Repeat(x / (float)W - uLuna + 0.5f, 1f) - 0.5f) * 360f * Mathf.Cos(e * Mathf.Deg2Rad);
                float dist = Mathf.Sqrt(du * du + (e - eLuna) * (e - eLuna));
                if (dist < radio)
                {
                    float crater = Mathf.PerlinNoise(x * 0.08f, y * 0.08f);
                    px[y * W + x] = Color.Lerp(new Color(1f, 0.97f, 0.86f), new Color(0.82f, 0.8f, 0.78f), crater * 0.6f);
                }
                else
                {
                    px[y * W + x] += new Color(0.55f, 0.5f, 0.7f) * Mathf.Exp(-(dist - radio) / 4f) * 0.45f;
                }
            }
        }

        // Montañas en el horizonte: una capa lejana (clara, con nieve) y una cercana (más oscura, con pueblitos)
        for (int x = 0; x < W; x++)
        {
            float u = x / (float)W;
            float alturaLejos = 4f + 9f * Mathf.PerlinNoise(u * 6f, 0.7f) + 3f * Mathf.PerlinNoise(u * 22f, 2.3f);
            float alturaCerca = 1.5f + 5f * Mathf.PerlinNoise(u * 11f, 5.1f) + 2f * Mathf.PerlinNoise(u * 35f, 8.4f);
            for (int y = H / 2; y < H; y++)
            {
                float e = (y + 0.5f) / H * 180f - 90f;
                if (e > alturaLejos && e > alturaCerca) break;
                Color c;
                if (e <= alturaCerca)
                {
                    float k = e / alturaCerca;
                    c = Color.Lerp(new Color(0.11f, 0.07f, 0.2f), new Color(0.17f, 0.11f, 0.28f), k);
                    if (azar.NextDouble() < 0.0012 && k < 0.6f) c = new Color(1f, 0.78f, 0.4f);
                }
                else
                {
                    float k = e / alturaLejos;
                    c = Color.Lerp(new Color(0.2f, 0.13f, 0.33f), new Color(0.27f, 0.2f, 0.42f), k);
                    if (e > alturaLejos - 1.2f) c = Color.Lerp(c, new Color(0.55f, 0.52f, 0.72f), 0.6f); // nieve en las cimas
                }
                // Neblina en la base: se funde con el color del horizonte
                c = Color.Lerp(ColorHorizonte, c, Mathf.Clamp01(e / 2.5f));
                px[y * W + x] = c;
            }
        }

        Texture2D tex = new Texture2D(W, H, TextureFormat.RGBA32, false);
        tex.SetPixels(px);
        tex.Apply();
        string ruta = CarpetaTexturas + "/Cielo.png";
        File.WriteAllBytes(ruta, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(ruta);
        TextureImporter imp = (TextureImporter)AssetImporter.GetAtPath(ruta);
        imp.mipmapEnabled = false;
        imp.wrapModeU = TextureWrapMode.Repeat;
        imp.wrapModeV = TextureWrapMode.Clamp;
        imp.textureCompression = TextureImporterCompression.Uncompressed;
        imp.maxTextureSize = 2048;
        imp.SaveAndReimport();
        Texture2D cielo = AssetDatabase.LoadAssetAtPath<Texture2D>(ruta);

        string rutaMat = CarpetaMateriales + "/Cielo.mat";
        mCielo = AssetDatabase.LoadAssetAtPath<Material>(rutaMat);
        if (mCielo == null)
        {
            mCielo = new Material(Shader.Find("Skybox/Panoramic"));
            AssetDatabase.CreateAsset(mCielo, rutaMat);
        }
        mCielo.SetTexture("_MainTex", cielo);
        mCielo.SetFloat("_Mapping", 1f);   // latitud / longitud
        mCielo.SetFloat("_ImageType", 0f); // 360°
        mCielo.SetFloat("_Exposure", 1f);
        EditorUtility.SetDirty(mCielo);
    }

    // Lucecitas mágicas que flotan y suben despacio alrededor de la cámara
    static void LucesFlotantes(Transform padre, float area)
    {
        GameObject go = Vacio("LucesFlotantes", padre, new Vector3(0f, 0f, 10f));
        ParticleSystem ps = go.AddComponent<ParticleSystem>();
        ParticleSystem.MainModule main = ps.main;
        main.startLifetime = new ParticleSystem.MinMaxCurve(6f, 10f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.2f, 0.6f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.15f, 0.35f);
        main.maxParticles = 400;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.prewarm = true;
        main.gravityModifier = -0.02f;
        ParticleSystem.MinMaxGradient colores = new ParticleSystem.MinMaxGradient(new Color(1f, 0.8f, 0.35f), new Color(0.6f, 0.4f, 1f));
        colores.mode = ParticleSystemGradientMode.TwoColors;
        main.startColor = colores;
        ParticleSystem.EmissionModule em = ps.emission;
        em.rateOverTime = 35f;
        ParticleSystem.ShapeModule sh = ps.shape;
        sh.shapeType = ParticleSystemShapeType.Box;
        sh.scale = new Vector3(area, 10f, area);
        ParticleSystem.ColorOverLifetimeModule col = ps.colorOverLifetime;
        col.enabled = true;
        Gradient g = new Gradient();
        g.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                  new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.25f), new GradientAlphaKey(1f, 0.7f), new GradientAlphaKey(0f, 1f) });
        col.color = g;
        ParticleSystem.NoiseModule ruido = ps.noise;
        ruido.enabled = true;
        ruido.strength = 0.4f;
        ruido.frequency = 0.2f;
        ps.GetComponent<ParticleSystemRenderer>().sharedMaterial = mCopo;
    }
}
