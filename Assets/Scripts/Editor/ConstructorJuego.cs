using System.Collections.Generic;
using System.IO;
using System.Text;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// Construye TODO el juego: texturas, modelos, materiales, prefabs, el nivel, el menú, la interfaz y el NavMesh.
// Menú de Unity: Duende en Fuga > Construir juego.
// La primera vez se ejecuta solo (si todavía no existe Assets/Escenas/Nivel.unity).
[InitializeOnLoad]
public static partial class ConstructorJuego
{
    const string CarpetaMateriales = "Assets/Materiales";
    const string CarpetaTexturas = "Assets/Texturas";
    const string CarpetaModelos = "Assets/Modelos";
    const string CarpetaPrefabs = "Assets/Prefabs";
    const string CarpetaEscenas = "Assets/Escenas";
    const string CarpetaConfig = "Assets/Configuracion";
    const string EscenaNivel = CarpetaEscenas + "/Nivel.unity";
    const string EscenaNivel2 = CarpetaEscenas + "/Nivel2.unity";
    const string EscenaMenu = CarpetaEscenas + "/MenuInicio.unity";

    // Al subir este número, Unity reconstruye el juego solo la próxima vez que compile
    const int Version = 5;
    const string ArchivoVersion = CarpetaConfig + "/VersionConstruccion.txt";

    static bool EstaActualizado =>
        File.Exists(EscenaNivel) && File.Exists(ArchivoVersion) && File.ReadAllText(ArchivoVersion).Trim() == Version.ToString();

    static ConstructorJuego()
    {
        EditorApplication.delayCall += () =>
        {
            if (Application.isBatchMode || EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (EstaActualizado) return;
            if (EditorSceneManager.GetActiveScene().isDirty)
            {
                Debug.Log("Duende en Fuga: guarda la escena abierta y usa el menú 'Duende en Fuga > Construir juego'.");
                return;
            }
            Construir();
        };
    }

    [MenuItem("Duende en Fuga/Construir juego")]
    public static void ConstruirDesdeMenu()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        Construir();
    }

    public static void Construir()
    {
        Carpetas();
        CrearTexturas();
        CrearCono();
        CrearMateriales();
        CrearCielo();
        CrearPerfilPostProceso();

        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        CrearPrefabs();

        ConstruirNivel();
        ConstruirNivel2();
        ConstruirMenu();

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(EscenaMenu, true),
            new EditorBuildSettingsScene(EscenaNivel, true),
            new EditorBuildSettingsScene(EscenaNivel2, true)
        };
        File.WriteAllText(ArchivoVersion, Version.ToString());
        AssetDatabase.ImportAsset(ArchivoVersion);
        AssetDatabase.SaveAssets();

        Verificar();
        EditorSceneManager.OpenScene(EscenaMenu);
        Debug.Log("Duende en Fuga: juego construido. Abre Assets/Escenas/MenuInicio.unity y presiona Play.");
    }

    static void Carpetas()
    {
        foreach (string c in new[] { CarpetaMateriales, CarpetaTexturas, CarpetaModelos, CarpetaPrefabs, CarpetaEscenas, CarpetaConfig })
        {
            if (!AssetDatabase.IsValidFolder(c))
                AssetDatabase.CreateFolder("Assets", c.Substring("Assets/".Length));
        }
    }

    // =====================================================================
    // Texturas generadas por código
    // =====================================================================
    static Texture2D texBanda, texCaramelo, texCopo;
    static Sprite spCorazon;

    static void CrearTexturas()
    {
        texBanda = GuardarTextura("Banda", 64, 64, (x, y) =>
            y % 32 < 5 ? new Color(0.95f, 0.7f, 0.1f) : (y % 32 < 7 ? new Color(0.05f, 0.05f, 0.05f) : new Color(0.16f, 0.15f, 0.19f)),
            TextureWrapMode.Repeat, false);

        texCaramelo = GuardarTextura("Caramelo", 64, 64, (x, y) =>
            (x + y) % 32 < 16 ? new Color(0.9f, 0.08f, 0.12f) : new Color(1f, 0.97f, 0.95f),
            TextureWrapMode.Repeat, false);

        texCopo = GuardarTextura("Copo", 32, 32, (x, y) =>
        {
            float d = Vector2.Distance(new Vector2(x, y), new Vector2(15.5f, 15.5f)) / 15.5f;
            return new Color(1f, 1f, 1f, Mathf.Clamp01(1f - d) * Mathf.Clamp01(1f - d));
        }, TextureWrapMode.Clamp, false);

        GuardarTextura("Corazon", 64, 64, (x, y) =>
        {
            // Ecuación del corazón: (x² + y² - 1)³ - x² y³ <= 0
            float a = (x - 31.5f) / 26f, b = (y - 28f) / 26f;
            float f = Mathf.Pow(a * a + b * b - 1f, 3f) - a * a * b * b * b;
            return new Color(1f, 1f, 1f, Mathf.Clamp01(-f * 40f));
        }, TextureWrapMode.Clamp, true);
        spCorazon = AssetDatabase.LoadAssetAtPath<Sprite>(CarpetaTexturas + "/Corazon.png");
    }

    static Texture2D GuardarTextura(string nombre, int w, int h, System.Func<int, int, Color> pixel, TextureWrapMode wrap, bool sprite)
    {
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
                tex.SetPixel(x, y, pixel(x, y));
        tex.Apply();

        string ruta = CarpetaTexturas + "/" + nombre + ".png";
        File.WriteAllBytes(ruta, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(ruta);

        TextureImporter imp = (TextureImporter)AssetImporter.GetAtPath(ruta);
        imp.textureType = sprite ? TextureImporterType.Sprite : TextureImporterType.Default;
        imp.alphaIsTransparency = true;
        imp.wrapMode = wrap;
        imp.filterMode = FilterMode.Bilinear;
        imp.mipmapEnabled = !sprite;
        imp.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Texture2D>(ruta);
    }

    // =====================================================================
    // Cono (Unity no trae cono: lo usamos para gorros, árboles y la nariz de Escarcha)
    // =====================================================================
    static Mesh cono;

    static void CrearCono()
    {
        string ruta = CarpetaModelos + "/Cono.asset";
        cono = AssetDatabase.LoadAssetAtPath<Mesh>(ruta);
        if (cono != null) return;

        const int lados = 20;
        var vertices = new List<Vector3>();
        var triangulos = new List<int>();
        for (int i = 0; i < lados; i++)
        {
            float a0 = i * Mathf.PI * 2f / lados, a1 = (i + 1) * Mathf.PI * 2f / lados;
            Vector3 p0 = new Vector3(Mathf.Cos(a0) * 0.5f, 0f, Mathf.Sin(a0) * 0.5f);
            Vector3 p1 = new Vector3(Mathf.Cos(a1) * 0.5f, 0f, Mathf.Sin(a1) * 0.5f);
            int b = vertices.Count;
            vertices.Add(p0); vertices.Add(Vector3.up); vertices.Add(p1);       // costado
            triangulos.Add(b); triangulos.Add(b + 1); triangulos.Add(b + 2);
            b = vertices.Count;
            vertices.Add(Vector3.zero); vertices.Add(p0); vertices.Add(p1);     // base
            triangulos.Add(b); triangulos.Add(b + 1); triangulos.Add(b + 2);
        }
        cono = new Mesh { name = "Cono" };
        cono.SetVertices(vertices);
        cono.SetTriangles(triangulos, 0);
        cono.RecalculateNormals();
        cono.RecalculateBounds();
        AssetDatabase.CreateAsset(cono, ruta);
    }

    // =====================================================================
    // Materiales (URP Lit)
    // =====================================================================
    static Material mNieve, mMetal, mMetalOscuro, mBanda, mPeligro, mHielo, mGalleta, mChispa, mCaramelo, mMadera,
        mTronco, mTroncoMuerto, mPinoOscuro, mVerdePino, mRojo, mBlanco, mNegro, mPiel, mDorado, mEscarcha, mOjos,
        mZanahoria, mRegaloRojo, mRegaloMorado, mRegaloVerde, mRegaloAzul, mFoco, mFarol, mEstrella, mCopo, mLetrero,
        mVestido, mCabello, mMejilla, mAviso,
        mParedA, mParedB, mParedC, mVentana, mLadrillo, mMarron, mCarambano, mTejado;

    static void CrearMateriales()
    {
        mNieve = Mat("Nieve", new Color(0.86f, 0.9f, 1f), 0.15f);
        mMetal = Mat("Metal", new Color(0.33f, 0.31f, 0.4f), 0.5f, 0.6f);
        mMetalOscuro = Mat("MetalOscuro", new Color(0.15f, 0.14f, 0.2f), 0.5f, 0.5f);
        mBanda = Mat("Banda", Color.white, 0.3f, 0f, null, texBanda, new Vector2(1f, 6f));
        mPeligro = Mat("Peligro", new Color(1f, 0.15f, 0.1f), 0.4f, 0f, new Color(1f, 0.1f, 0.05f) * 2f);
        mHielo = Mat("Hielo", new Color(0.55f, 0.85f, 1f), 0.95f, 0.1f, new Color(0.04f, 0.1f, 0.18f));
        mGalleta = Mat("Galleta", new Color(0.72f, 0.42f, 0.2f), 0.2f);
        mChispa = Mat("Chispa", new Color(0.2f, 0.1f, 0.05f), 0.4f);
        mCaramelo = Mat("Caramelo", Color.white, 0.7f, 0f, null, texCaramelo, new Vector2(1f, 3f));
        mMadera = Mat("Madera", new Color(0.42f, 0.26f, 0.13f), 0.2f);
        mTronco = Mat("Tronco", new Color(0.25f, 0.14f, 0.07f), 0.15f);
        mTroncoMuerto = Mat("TroncoMuerto", new Color(0.17f, 0.15f, 0.2f), 0.15f);
        mPinoOscuro = Mat("PinoOscuro", new Color(0.05f, 0.2f, 0.13f), 0.2f);
        mVerdePino = Mat("VerdePino", new Color(0.15f, 0.65f, 0.25f), 0.3f);
        mRojo = Mat("Rojo", new Color(0.85f, 0.08f, 0.12f), 0.4f);
        mBlanco = Mat("Blanco", new Color(0.95f, 0.95f, 0.95f), 0.3f);
        mNegro = Mat("Negro", new Color(0.03f, 0.03f, 0.04f), 0.6f);
        mPiel = Mat("Piel", new Color(1f, 0.78f, 0.62f), 0.3f);
        mDorado = Mat("Dorado", new Color(1f, 0.78f, 0.2f), 0.6f, 0.7f, new Color(0.4f, 0.3f, 0.05f));
        mEscarcha = Mat("Escarcha", new Color(0.6f, 0.63f, 0.7f), 0.3f);
        mOjos = Mat("OjosEscarcha", new Color(1f, 0.05f, 0.05f), 0.5f, 0f, new Color(1f, 0.05f, 0.02f) * 6f);
        mZanahoria = Mat("Zanahoria", new Color(0.85f, 0.35f, 0.05f), 0.3f);
        mRegaloRojo = Mat("RegaloRojo", new Color(0.8f, 0.1f, 0.15f), 0.4f);
        mRegaloMorado = Mat("RegaloMorado", new Color(0.5f, 0.15f, 0.75f), 0.4f);
        mRegaloVerde = Mat("RegaloVerde", new Color(0.1f, 0.6f, 0.3f), 0.4f);
        mRegaloAzul = Mat("RegaloAzul", new Color(0.15f, 0.35f, 0.85f), 0.4f);
        mFoco = Mat("Foco", Color.white, 0.8f, 0f, Color.white * 3f);
        mFarol = Mat("Farol", new Color(0.45f, 0.2f, 0.8f), 0.6f, 0f, new Color(0.45f, 0.2f, 0.8f) * 1.5f);
        mEstrella = Mat("Estrella", new Color(1f, 0.85f, 0.3f), 0.8f, 0.5f, new Color(1f, 0.85f, 0.3f) * 3f);
        mLetrero = Mat("Letrero", new Color(0.2f, 0.12f, 0.08f), 0.2f);
        mVestido = Mat("VestidoCanela", new Color(0.85f, 0.22f, 0.5f), 0.35f);
        mCabello = Mat("CabelloCanela", new Color(0.5f, 0.24f, 0.1f), 0.3f);
        mMejilla = Mat("Mejillas", new Color(1f, 0.55f, 0.6f), 0.3f);
        mAviso = Mat("AvisoMartillo", new Color(0.5f, 0.08f, 0.1f), 0.3f, 0f, new Color(0.6f, 0.05f, 0.05f));
        mParedA = Mat("ParedRoja", new Color(0.55f, 0.22f, 0.2f), 0.2f);
        mParedB = Mat("ParedAzul", new Color(0.25f, 0.32f, 0.55f), 0.2f);
        mParedC = Mat("ParedVerde", new Color(0.3f, 0.45f, 0.3f), 0.2f);
        mVentana = Mat("Ventana", new Color(1f, 0.8f, 0.45f), 0.5f, 0f, new Color(1f, 0.7f, 0.3f) * 2.5f);
        mLadrillo = Mat("Ladrillo", new Color(0.5f, 0.2f, 0.14f), 0.15f);
        mMarron = Mat("Reno", new Color(0.42f, 0.26f, 0.13f), 0.25f);
        mCarambano = Mat("Carambano", new Color(0.7f, 0.92f, 1f), 0.95f, 0f, new Color(0.2f, 0.45f, 0.6f));
        mTejado = Mat("Tejado", new Color(0.35f, 0.16f, 0.14f), 0.25f);

        // Copo de nieve para las partículas (transparente, sin luz)
        string ruta = CarpetaMateriales + "/Copo.mat";
        mCopo = AssetDatabase.LoadAssetAtPath<Material>(ruta);
        if (mCopo == null)
        {
            mCopo = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit"));
            AssetDatabase.CreateAsset(mCopo, ruta);
        }
        mCopo.SetTexture("_BaseMap", texCopo);
        mCopo.SetColor("_BaseColor", new Color(0.9f, 0.93f, 1f, 0.9f));
        mCopo.SetFloat("_Surface", 1f);
        mCopo.SetFloat("_Blend", 0f);
        mCopo.SetOverrideTag("RenderType", "Transparent");
        mCopo.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
        mCopo.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
        mCopo.SetFloat("_ZWrite", 0f);
        mCopo.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        mCopo.renderQueue = (int)RenderQueue.Transparent;
        EditorUtility.SetDirty(mCopo);
    }

    static Material Mat(string nombre, Color color, float suavidad = 0.3f, float metal = 0f, Color? emision = null,
                        Texture2D tex = null, Vector2? repeticion = null)
    {
        string ruta = CarpetaMateriales + "/" + nombre + ".mat";
        Material m = AssetDatabase.LoadAssetAtPath<Material>(ruta);
        if (m == null)
        {
            m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(m, ruta);
        }
        m.SetColor("_BaseColor", color);
        m.SetFloat("_Smoothness", suavidad);
        m.SetFloat("_Metallic", metal);
        if (tex != null)
        {
            m.SetTexture("_BaseMap", tex);
            m.SetTextureScale("_BaseMap", repeticion ?? Vector2.one);
        }
        if (emision.HasValue)
        {
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", emision.Value);
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
        }
        else
        {
            m.DisableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", Color.black);
        }
        EditorUtility.SetDirty(m);
        return m;
    }

    // =====================================================================
    // Post-procesado: brillo de las luces (bloom), viñeta y color nocturno
    // =====================================================================
    static VolumeProfile perfilPost;

    static void CrearPerfilPostProceso()
    {
        string ruta = CarpetaConfig + "/PostProceso.asset";
        perfilPost = AssetDatabase.LoadAssetAtPath<VolumeProfile>(ruta);
        if (perfilPost != null) return;

        perfilPost = ScriptableObject.CreateInstance<VolumeProfile>();
        AssetDatabase.CreateAsset(perfilPost, ruta);

        Bloom bloom = perfilPost.Add<Bloom>(true);
        bloom.intensity.Override(1.4f);
        bloom.threshold.Override(0.9f);
        bloom.scatter.Override(0.7f);

        Vignette vineta = perfilPost.Add<Vignette>(true);
        vineta.intensity.Override(0.38f);
        vineta.color.Override(new Color(0.08f, 0f, 0.12f));

        ColorAdjustments color = perfilPost.Add<ColorAdjustments>(true);
        color.postExposure.Override(0.3f);
        color.contrast.Override(12f);
        color.saturation.Override(10f);

        Tonemapping tono = perfilPost.Add<Tonemapping>(true);
        tono.mode.Override(TonemappingMode.ACES);

        foreach (VolumeComponent c in perfilPost.components)
        {
            c.hideFlags = HideFlags.HideInInspector | HideFlags.HideInHierarchy;
            AssetDatabase.AddObjectToAsset(c, perfilPost);
        }
        EditorUtility.SetDirty(perfilPost);
    }

    // =====================================================================
    // Utilidades para armar objetos con formas básicas
    // =====================================================================
    static GameObject Prim(PrimitiveType tipo, string nombre, Transform padre, Vector3 pos, Vector3 escala, Material mat,
                           bool conCollider = false, Vector3? rot = null)
    {
        GameObject go = GameObject.CreatePrimitive(tipo);
        go.name = nombre;
        go.transform.SetParent(padre, false);
        go.transform.localPosition = pos;
        go.transform.localScale = escala;
        if (rot.HasValue) go.transform.localRotation = Quaternion.Euler(rot.Value);
        if (!conCollider) Object.DestroyImmediate(go.GetComponent<Collider>());
        go.GetComponent<Renderer>().sharedMaterial = mat;
        return go;
    }

    static GameObject Cono(string nombre, Transform padre, Vector3 pos, Vector3 escala, Material mat, Vector3? rot = null)
    {
        GameObject go = new GameObject(nombre);
        go.transform.SetParent(padre, false);
        go.transform.localPosition = pos;
        go.transform.localScale = escala;
        if (rot.HasValue) go.transform.localRotation = Quaternion.Euler(rot.Value);
        go.AddComponent<MeshFilter>().sharedMesh = cono;
        go.AddComponent<MeshRenderer>().sharedMaterial = mat;
        return go;
    }

    static GameObject Vacio(string nombre, Transform padre, Vector3 pos)
    {
        GameObject go = new GameObject(nombre);
        go.transform.SetParent(padre, false);
        go.transform.localPosition = pos;
        return go;
    }

    // Bloque de piso: centro (x, z), tamaño ancho × largo, con la cara de arriba a la altura "arriba"
    static GameObject Bloque(string nombre, Transform padre, float x, float z, float ancho, float largo, float arriba,
                             Material mat, float alto = 1f)
    {
        return Prim(PrimitiveType.Cube, nombre, padre, new Vector3(x, arriba - alto * 0.5f, z),
                    new Vector3(ancho, alto, largo), mat, true);
    }

    static void ColliderDeMalla(GameObject go)
    {
        Object.DestroyImmediate(go.GetComponent<Collider>());
        MeshCollider mc = go.AddComponent<MeshCollider>();
        mc.sharedMesh = go.GetComponent<MeshFilter>().sharedMesh;
        mc.convex = true;
    }

    static Light PuntoDeLuz(string nombre, Transform padre, Vector3 pos, Color color, float intensidad, float rango)
    {
        GameObject go = Vacio(nombre, padre, pos);
        Light l = go.AddComponent<Light>();
        l.type = LightType.Point;
        l.color = color;
        l.intensity = intensidad;
        l.range = rango;
        return l;
    }

    static GameObject Poner(GameObject prefab, Transform padre, Vector3 pos, float rotY = 0f)
    {
        GameObject go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, padre);
        go.transform.position = pos;
        go.transform.rotation = Quaternion.Euler(0f, rotY, 0f);
        return go;
    }

    // Letrero de texto 3D
    static void Letrero(string texto, Transform padre, Vector3 pos, float tamaño, Color color)
    {
        GameObject go = Vacio("Letrero_" + texto, padre, pos);
        TextMesh tm = go.AddComponent<TextMesh>();
        Font fuente = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        tm.font = fuente;
        tm.text = texto;
        tm.fontSize = 64;
        tm.characterSize = tamaño;
        tm.anchor = TextAnchor.MiddleCenter;
        tm.alignment = TextAlignment.Center;
        tm.color = color;
        go.GetComponent<MeshRenderer>().sharedMaterial = fuente.material;
    }

    // Guirnalda de focos entre dos puntos
    static void Guirnalda(string nombre, Transform padre, Vector3 desde, Vector3 hasta, int focos, float colgar = 0f)
    {
        GameObject g = Vacio(nombre, padre, Vector3.zero);
        for (int i = 0; i < focos; i++)
        {
            float t = focos == 1 ? 0.5f : i / (float)(focos - 1);
            Vector3 p = Vector3.Lerp(desde, hasta, t) + Vector3.down * Mathf.Sin(t * Mathf.PI) * colgar;
            Prim(PrimitiveType.Sphere, "Foco" + i, g.transform, p, Vector3.one * 0.22f, mFoco);
        }
        g.AddComponent<LucesNavidad>();
    }

    // Luz de luna, niebla nocturna, luz ambiente y post-procesado
    static void Ambiente(Transform padre, float niebla)
    {
        RenderSettings.skybox = mCielo;
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogDensity = niebla;
        RenderSettings.fogColor = ColorHorizonte;
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.3f, 0.27f, 0.5f);
        RenderSettings.ambientEquatorColor = new Color(0.15f, 0.12f, 0.26f);
        RenderSettings.ambientGroundColor = new Color(0.06f, 0.05f, 0.1f);

        GameObject luna = Vacio("Luna", padre, Vector3.zero);
        luna.transform.rotation = Quaternion.Euler(45f, -30f, 0f);
        Light l = luna.AddComponent<Light>();
        l.type = LightType.Directional;
        l.color = new Color(0.6f, 0.65f, 1f);
        l.intensity = 0.7f;
        l.shadows = LightShadows.Soft;

        GameObject vol = Vacio("PostProceso", padre, Vector3.zero);
        Volume v = vol.AddComponent<Volume>();
        v.isGlobal = true;
        v.sharedProfile = perfilPost;
    }

    static Camera CrearCamara(Transform padre, Vector3 pos)
    {
        GameObject go = Vacio("Main Camera", padre, pos);
        go.tag = "MainCamera";
        Camera cam = go.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.Skybox;
        cam.backgroundColor = new Color(0.07f, 0.04f, 0.12f);
        cam.fieldOfView = 60f;
        cam.farClipPlane = 400f;
        go.AddComponent<AudioListener>();
        UniversalAdditionalCameraData datos = cam.GetUniversalAdditionalCameraData();
        datos.renderPostProcessing = true;
        datos.antialiasing = AntialiasingMode.FastApproximateAntialiasing;
        return cam;
    }

    // Nieve cayendo alrededor de un objeto (la cámara)
    static void Nevada(Transform padre, Vector3 pos, float area)
    {
        GameObject go = Vacio("Nevada", padre, pos);
        ParticleSystem ps = go.AddComponent<ParticleSystem>();
        ParticleSystem.MainModule main = ps.main;
        main.startLifetime = 9f;
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.8f, 1.6f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.06f, 0.16f);
        main.maxParticles = 3000;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.prewarm = true;
        ParticleSystem.EmissionModule em = ps.emission;
        em.rateOverTime = 280f;
        ParticleSystem.ShapeModule sh = ps.shape;
        sh.shapeType = ParticleSystemShapeType.Box;
        sh.scale = new Vector3(area, area, 1f);
        sh.rotation = new Vector3(90f, 0f, 0f); // emite hacia abajo
        ParticleSystem.NoiseModule ruido = ps.noise;
        ruido.enabled = true;
        ruido.strength = 0.6f;
        ruido.frequency = 0.25f;
        ps.GetComponent<ParticleSystemRenderer>().sharedMaterial = mCopo;
    }

    // =====================================================================
    // Revisión final: escribe Logs/ReporteConstruccion.txt
    // =====================================================================
    static void Verificar()
    {
        var sb = new StringBuilder();
        VerificarEscena(EscenaNivel, "NIVEL 1", sb);
        VerificarEscena(EscenaNivel2, "NIVEL 2", sb);
        sb.AppendLine("Escenas en Build: " + EditorBuildSettings.scenes.Length);
        Directory.CreateDirectory("Logs");
        File.WriteAllText("Logs/ReporteConstruccion.txt", sb.ToString());
        Debug.Log(sb.ToString());
    }

    static void VerificarEscena(string rutaEscena, string titulo, StringBuilder sb)
    {
        EditorSceneManager.OpenScene(rutaEscena);
        sb.AppendLine("== " + titulo);
        sb.AppendLine("Regalos: " + Object.FindObjectsByType<Regalo>().Length);
        sb.AppendLine("Checkpoints: " + Object.FindObjectsByType<Checkpoint>().Length);
        sb.AppendLine("Jugador: " + (Object.FindAnyObjectByType<VidaJugador>() != null));
        MunecoNieveIA escarcha = Object.FindAnyObjectByType<MunecoNieveIA>();
        Meta meta = Object.FindAnyObjectByType<Meta>();
        if (escarcha != null)
        {
            bool sobre = NavMesh.SamplePosition(escarcha.transform.position, out NavMeshHit hit, 1.5f, NavMesh.AllAreas);
            sb.AppendLine("Escarcha sobre NavMesh: " + sobre);
            if (sobre && meta != null)
            {
                NavMeshPath ruta = new NavMeshPath();
                NavMesh.CalculatePath(hit.position, meta.transform.position + Vector3.forward * -4f, NavMesh.AllAreas, ruta);
                sb.AppendLine("Ruta de Escarcha hacia la meta: " + ruta.status);
            }
        }
    }
}
