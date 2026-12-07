using System.IO;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// El nivel: Inicio → Zona 1 (Fábrica) → Zona 2 (Lago) → Zona 3 (Bosque) → Árbol de la Luz.
// El recorrido avanza hacia +Z. Las superficies normales están a la altura 0; el bosque está a la altura 6.
public static partial class ConstructorJuego
{
    static Material[] coloresRegalo;

    static void ConstruirNivel()
    {
        Scene escena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        coloresRegalo = new[] { mRegaloRojo, mRegaloMorado, mRegaloVerde, mRegaloAzul };

        Transform ambiente = new GameObject("Ambiente").transform;
        Ambiente(ambiente, 0.011f);

        Transform nivel = new GameObject("Nivel").transform;
        Transform regalos = new GameObject("Regalos").transform;

        // ---------------- INICIO ----------------
        Transform inicio = Vacio("Inicio", nivel, Vector3.zero).transform;
        Bloque("PisoInicio", inicio, 0f, 0f, 10f, 12f, 0f, mNieve);
        GameObject cp1 = Poner(pfCheckpoint, inicio, new Vector3(0f, 0f, -2f));
        cp1.GetComponent<Checkpoint>().mensaje = "¡PUNTO DE CONTROL!";
        Arco(inicio, 5.5f, 10f, "EL TALLER MALDITO");
        Poner(pfPino3D, inicio, new Vector3(-3.8f, 0f, -5f));
        Poner(pfPino3D, inicio, new Vector3(3.8f, 0f, -5f));

        // ---------------- ZONA 1: LA FÁBRICA DE JUGUETES ----------------
        Transform z1 = Vacio("Zona1_Fabrica", nivel, Vector3.zero).transform;

        // Banda transportadora (z 6..24): empuja hacia atrás
        Bloque("BandaBase", z1, 0f, 15f, 6f, 18f, 0f, mMetal);
        GameObject cinta = Prim(PrimitiveType.Cube, "Cinta", z1, new Vector3(0f, 0.01f, 15f), new Vector3(5.6f, 0.02f, 18f), mBanda);
        Bloque("BarandalIzq", z1, -3.15f, 15f, 0.3f, 18f, 0.4f, mMetalOscuro, 0.4f);
        Bloque("BarandalDer", z1, 3.15f, 15f, 0.3f, 18f, 0.4f, mMetalOscuro, 0.4f);
        Prim(PrimitiveType.Cylinder, "Rodillo1", z1, new Vector3(0f, -0.3f, 6.2f), new Vector3(0.7f, 3.1f, 0.7f), mMetalOscuro, false, new Vector3(0f, 0f, 90f));
        Prim(PrimitiveType.Cylinder, "Rodillo2", z1, new Vector3(0f, -0.3f, 23.8f), new Vector3(0.7f, 3.1f, 0.7f), mMetalOscuro, false, new Vector3(0f, 0f, 90f));
        GameObject zonaBanda = Vacio("ZonaBanda", z1, new Vector3(0f, 0.4f, 15f));
        BoxCollider bcBanda = zonaBanda.AddComponent<BoxCollider>();
        bcBanda.isTrigger = true;
        bcBanda.size = new Vector3(6f, 0.8f, 18f);
        BandaTransportadora banda = zonaBanda.AddComponent<BandaTransportadora>();
        banda.cinta = cinta.GetComponent<Renderer>();

        // Plataforma de las cajas que van y vienen (z 24..44)
        Bloque("PlataformaCajas", z1, 0f, 34f, 12f, 20f, 0f, mMetal);
        float[] zCajas = { 28.5f, 34f, 39.5f };
        float[] velCajas = { 1.4f, 1.9f, 1.6f };
        for (int i = 0; i < zCajas.Length; i++)
        {
            ObstaculoMovil om = Poner(pfCaja, z1, new Vector3(0f, 0f, zCajas[i])).GetComponent<ObstaculoMovil>();
            om.velocidad = velCajas[i];
            om.desfase = i * 1.3f;
        }
        Guirnalda("LucesCajasIzq", z1, new Vector3(-5.9f, 0.15f, 24.5f), new Vector3(-5.9f, 0.15f, 43.5f), 10);
        Guirnalda("LucesCajasDer", z1, new Vector3(5.9f, 0.15f, 24.5f), new Vector3(5.9f, 0.15f, 43.5f), 10);

        // Plataforma de los martillos (z 44..60)
        Bloque("PlataformaMartillos", z1, 0f, 52f, 8f, 16f, 0f, mMetal);
        float[] zFilas = { 46.5f, 50.5f, 54.5f };
        for (int f = 0; f < zFilas.Length; f++)
        {
            for (int lado = 0; lado < 2; lado++)
            {
                float x = lado == 0 ? -2f : 2f;
                ObstaculoMovil om = Poner(pfMartillo, z1, new Vector3(x, 5f, zFilas[f])).GetComponent<ObstaculoMovil>();
                om.desfase = f * 1f + lado * 1.5f; // cada lado cae a destiempo: siempre hay un hueco
                Prim(PrimitiveType.Cube, "Marca" + f + lado, z1, new Vector3(x, 0.01f, zFilas[f]), new Vector3(3.6f, 0.02f, 2.8f), mAviso);
            }
            Prim(PrimitiveType.Cube, "PilarIzq" + f, z1, new Vector3(-4.4f, 5f, zFilas[f]), new Vector3(0.5f, 10f, 0.5f), mMetalOscuro, true);
            Prim(PrimitiveType.Cube, "PilarDer" + f, z1, new Vector3(4.4f, 5f, zFilas[f]), new Vector3(0.5f, 10f, 0.5f), mMetalOscuro, true);
            Prim(PrimitiveType.Cube, "Viga" + f, z1, new Vector3(0f, 9.8f, zFilas[f]), new Vector3(9.3f, 0.5f, 0.6f), mMetalOscuro);
        }
        Letrero("¡CUIDADO CON LOS MARTILLOS!", z1, new Vector3(0f, 10.8f, 46.5f), 0.08f, new Color(1f, 0.4f, 0.3f));

        PuntoDeLuz("LuzFabrica1", z1, new Vector3(0f, 6f, 15f), new Color(0.6f, 0.3f, 1f), 6f, 18f);
        PuntoDeLuz("LuzFabrica2", z1, new Vector3(0f, 6f, 36f), new Color(0.3f, 0.5f, 1f), 6f, 18f);
        PuntoDeLuz("LuzMartillos", z1, new Vector3(0f, 7f, 53f), new Color(1f, 0.3f, 0.25f), 6f, 16f);

        PonerRegalo(regalos, new Vector3(0f, 1f, 12f));
        PonerRegalo(regalos, new Vector3(0f, 2.7f, 19f));      // encima de la banda: hay que saltar
        PonerRegalo(regalos, new Vector3(-5f, 1f, 26f));
        PonerRegalo(regalos, new Vector3(5f, 1f, 42f));
        PonerRegalo(regalos, new Vector3(0f, 1f, 48.5f));      // entre los martillos

        // ---------------- ZONA 2: EL LAGO CONGELADO ----------------
        Transform z2 = Vacio("Zona2_Lago", nivel, Vector3.zero).transform;
        Bloque("PisoZona2", z2, 0f, 66.75f, 8f, 6.5f, 0f, mNieve);
        GameObject cp2 = Poner(pfCheckpoint, z2, new Vector3(0f, 0f, 66.5f));
        cp2.GetComponent<Checkpoint>().mensaje = "ZONA 2: EL LAGO CONGELADO";
        Arco(z2, 64f, 8f, "EL LAGO CONGELADO");

        // Lago de hielo con dos bastones de caramelo giratorios (z 70..92)
        Bloque("Lago", z2, 0f, 81f, 14f, 22f, 0f, mHielo);
        GameObject zonaHielo = Vacio("ZonaHielo", z2, new Vector3(0f, 0.3f, 81f));
        BoxCollider bcHielo = zonaHielo.AddComponent<BoxCollider>();
        bcHielo.isTrigger = true;
        bcHielo.size = new Vector3(14f, 0.6f, 22f);
        zonaHielo.AddComponent<PisoHielo>();
        Poner(pfBarredora, z2, new Vector3(0f, 0f, 76f)).GetComponent<ObstaculoGiratorio>().velocidad = 70f;
        Poner(pfBarredora, z2, new Vector3(0f, 0f, 86f)).GetComponent<ObstaculoGiratorio>().velocidad = -85f;
        Guirnalda("LucesLagoIzq", z2, new Vector3(-6.9f, 0.15f, 70.5f), new Vector3(-6.9f, 0.15f, 91.5f), 11);
        Guirnalda("LucesLagoDer", z2, new Vector3(6.9f, 0.15f, 70.5f), new Vector3(6.9f, 0.15f, 91.5f), 11);

        // Galletas que se caen sobre el vacío (z 92..112)
        Vector3[] galletas =
        {
            new Vector3(-1.5f, 0f, 94f), new Vector3(1.5f, 0f, 97.2f), new Vector3(-1f, 0f, 100.4f),
            new Vector3(1.8f, 0f, 103.6f), new Vector3(-0.5f, 0f, 106.8f), new Vector3(1f, 0f, 110f)
        };
        foreach (Vector3 g in galletas) Poner(pfGalleta, z2, g, Random.Range(0f, 360f));

        PuntoDeLuz("LuzLago1", z2, new Vector3(0f, 5f, 78f), new Color(0.3f, 0.6f, 1f), 6f, 18f);
        PuntoDeLuz("LuzLago2", z2, new Vector3(0f, 5f, 101f), new Color(0.5f, 0.3f, 1f), 6f, 16f);

        PonerRegalo(regalos, new Vector3(-6f, 1f, 73f));
        PonerRegalo(regalos, new Vector3(6f, 1f, 90f));
        PonerRegalo(regalos, new Vector3(0f, 1.6f, 81f));      // entre los dos bastones
        PonerRegalo(regalos, new Vector3(1.8f, 1.1f, 103.6f)); // sobre una galleta
        PonerRegalo(regalos, new Vector3(0f, 2.8f, 108.4f));   // en el aire entre galletas

        // ---------------- ZONA 3: EL BOSQUE MALDITO ----------------
        Transform z3 = Vacio("Zona3_Bosque", nivel, Vector3.zero).transform;
        Bloque("PisoZona3", z3, 0f, 117.25f, 8f, 9.5f, 0f, mNieve);
        GameObject cp3 = Poner(pfCheckpoint, z3, new Vector3(0f, 0f, 115f));
        cp3.GetComponent<Checkpoint>().mensaje = "ZONA 3: EL BOSQUE MALDITO";
        Arco(z3, 113f, 8f, "EL BOSQUE MALDITO");

        // Rampa con bolas de nieve gigantes (z 122..146, sube de 0 a 6)
        Rampa(z3, 122f, 146f, 6f, 8f);
        Bloque("Cima", z3, 0f, 149f, 8f, 6f, 6f, mNieve);
        GameObject generador = Vacio("GeneradorBolas", z3, new Vector3(0f, 8.2f, 147.5f));
        GeneradorBolasNieve gen = generador.AddComponent<GeneradorBolasNieve>();
        gen.prefabBola = pfBola;
        gen.zDestruir = 122.5f;
        Prim(PrimitiveType.Sphere, "MontonIzq", z3, new Vector3(-3.6f, 6.6f, 149f), new Vector3(2.6f, 2.2f, 4f), mNieve);
        Prim(PrimitiveType.Sphere, "MontonDer", z3, new Vector3(3.6f, 6.6f, 149f), new Vector3(2.6f, 2.2f, 4f), mNieve);

        // Puente angosto con huecos (z 152..172)
        float[,] tramos = { { 152f, 156f }, { 157.5f, 161f }, { 162.6f, 165.6f }, { 167.2f, 172f } };
        for (int i = 0; i < tramos.GetLength(0); i++)
        {
            float a = tramos[i, 0], b = tramos[i, 1];
            Bloque("Puente" + i, z3, 0f, (a + b) * 0.5f, 1.6f, b - a, 6f, mMadera, 0.4f);
            foreach (float zp in new[] { a + 0.2f, b - 0.2f })
                foreach (float xp in new[] { -0.75f, 0.75f })
                    Prim(PrimitiveType.Cylinder, "Poste", z3, new Vector3(xp, 6.4f, zp), new Vector3(0.12f, 0.4f, 0.12f), mMadera);
        }
        PuntoDeLuz("LuzRampa", z3, new Vector3(0f, 10f, 134f), new Color(0.6f, 0.3f, 1f), 6f, 20f);
        PuntoDeLuz("LuzPuente", z3, new Vector3(0f, 9f, 162f), new Color(0.7f, 0.25f, 1f), 6f, 16f);

        // El claro del bosque (z 172..216, altura 6): aquí vive Escarcha. Esta parte lleva NavMesh.
        Transform bosque = Vacio("BosqueNavMesh", z3, Vector3.zero).transform;
        Bloque("Claro", bosque, 0f, 194f, 26f, 44f, 6f, mNieve);
        Vector3[] pinos =
        {
            new Vector3(-8f, 6f, 182f), new Vector3(4f, 6f, 183f), new Vector3(9f, 6f, 188f), new Vector3(-5f, 6f, 193f),
            new Vector3(7f, 6f, 196f), new Vector3(-2f, 6f, 199f), new Vector3(4f, 6f, 203f), new Vector3(-6.5f, 6f, 206f),
            new Vector3(-11f, 6f, 211f), new Vector3(-4f, 6f, 213.5f), new Vector3(8f, 6f, 213f)
        };
        Vector3[] muertos =
        {
            new Vector3(-3f, 6f, 184.5f), new Vector3(-10f, 6f, 190f), new Vector3(2f, 6f, 191f), new Vector3(-9f, 6f, 201f),
            new Vector3(10.5f, 6f, 205f), new Vector3(11f, 6f, 212f), new Vector3(-12f, 6f, 178f), new Vector3(12f, 6f, 180f)
        };
        foreach (Vector3 p in pinos) Poner(pfPino3D, bosque, p, Random.Range(0f, 360f)).transform.localScale = Vector3.one * Random.Range(0.9f, 1.3f);
        foreach (Vector3 p in muertos) Poner(pfArbolMuerto, bosque, p, Random.Range(0f, 360f));

        GameObject cp4 = Poner(pfCheckpoint, z3, new Vector3(0f, 6f, 175f));
        Checkpoint c4 = cp4.GetComponent<Checkpoint>();
        c4.mensaje = "¡CUIDADO! ALGO SE MUEVE EN LA NIEVE...";
        BoxCollider bc4 = cp4.GetComponent<BoxCollider>();
        bc4.size = new Vector3(26f, 3f, 1.5f);

        // Meta: el Árbol de la Luz
        GameObject arbol = ArbolDeLaLuz(z3, new Vector3(0f, 6f, 208f), false, out Renderer[] focos, out Renderer estrella, out Light luzArbol);
        SphereCollider meta = arbol.AddComponent<SphereCollider>();
        meta.isTrigger = true;
        meta.radius = 4.6f;
        meta.center = new Vector3(0f, 1.5f, 0f);
        Meta m = arbol.AddComponent<Meta>();
        m.luces = focos;
        m.estrella = estrella;
        m.luzArbol = luzArbol;

        PuntoDeLuz("LuzBosque1", z3, new Vector3(-8f, 11f, 190f), new Color(0.3f, 0.5f, 1f), 7f, 22f);
        PuntoDeLuz("LuzBosque2", z3, new Vector3(8f, 11f, 202f), new Color(0.6f, 0.25f, 1f), 7f, 22f);

        PonerRegalo(regalos, new Vector3(3f, 4.5f, 136f));     // en la rampa
        PonerRegalo(regalos, new Vector3(0f, 7.5f, 161.8f));   // sobre un hueco del puente
        PonerRegalo(regalos, new Vector3(-11f, 7f, 197f));
        PonerRegalo(regalos, new Vector3(11f, 7f, 193f));

        // Escarcha
        GameObject escarcha = Poner(pfEscarcha, z3, new Vector3(-6f, 6f, 186f), 90f);

        // ---------------- Paisaje lejano (se pierde en la niebla) ----------------
        Transform lejos = Vacio("PaisajeLejano", nivel, Vector3.zero).transform;
        Prim(PrimitiveType.Cube, "SueloLejano", lejos, new Vector3(0f, -30.5f, 100f), new Vector3(400f, 1f, 500f), mNieve);
        Random.InitState(7);
        for (int i = 0; i < 45; i++)
        {
            float lado = i % 2 == 0 ? -1f : 1f;
            Vector3 p = new Vector3(lado * Random.Range(18f, 60f), -30f, Random.Range(-30f, 240f));
            GameObject t = Poner(i % 3 == 0 ? pfArbolMuerto : pfPino3D, lejos, p, Random.Range(0f, 360f));
            t.transform.localScale = Vector3.one * Random.Range(2.5f, 4.5f);
        }

        // ---------------- Jugador, cámara y sistemas ----------------
        GameObject pino = Poner(pfPino, null, new Vector3(0f, 0.05f, -2f));
        Camera cam = CrearCamara(null, new Vector3(0f, 6f, -11f));
        cam.gameObject.AddComponent<CamaraSeguimiento>().objetivo = pino.transform;
        Nevada(cam.transform, new Vector3(0f, 12f, 12f), 45f);
        LucesFlotantes(cam.transform, 40f);

        escarcha.GetComponent<MunecoNieveIA>().jugador = pino.transform;

        GameObject sistemas = new GameObject("GameManager");
        GameManager gm = sistemas.AddComponent<GameManager>();
        gm.jugador = pino.GetComponent<VidaJugador>();
        gm.checkpointInicial = cp1.GetComponent<Checkpoint>();
        gm.numeroNivel = 1;
        gm.siguienteEscena = "Nivel2";
        AudioJuego audio = sistemas.AddComponent<AudioJuego>();
        audio.musicaIntensa = true;
        audio.tempo = 150f;

        CrearInterfazNivel();

        // ---------------- Guardar y hornear el NavMesh del bosque ----------------
        NavMeshSurface superficie = bosque.gameObject.AddComponent<NavMeshSurface>();
        superficie.collectObjects = CollectObjects.Children;
        superficie.useGeometry = UnityEngine.AI.NavMeshCollectGeometry.PhysicsColliders;
        superficie.agentTypeID = 0; // Humanoid

        EditorSceneManager.SaveScene(escena, EscenaNivel);
        superficie.BuildNavMesh();
        string carpetaNav = CarpetaEscenas + "/Nivel";
        if (!AssetDatabase.IsValidFolder(carpetaNav)) AssetDatabase.CreateFolder(CarpetaEscenas, "Nivel");
        string rutaNav = carpetaNav + "/NavMesh-Bosque.asset";
        AssetDatabase.DeleteAsset(rutaNav);
        AssetDatabase.CreateAsset(superficie.navMeshData, rutaNav);
        EditorUtility.SetDirty(superficie);
        EditorSceneManager.MarkSceneDirty(escena);
        EditorSceneManager.SaveScene(escena, EscenaNivel);
    }

    static void PonerRegalo(Transform padre, Vector3 pos)
    {
        GameObject r = Poner(pfRegalo, padre, pos, Random.Range(0f, 90f));
        r.transform.Find("Caja").GetComponent<Renderer>().sharedMaterial = coloresRegalo[padre.childCount % coloresRegalo.Length];
    }

    // Arco de entrada de cada zona, con su nombre y una guirnalda
    static void Arco(Transform padre, float z, float ancho, string nombre)
    {
        float x = ancho * 0.5f + 0.3f;
        Prim(PrimitiveType.Cube, "ArcoIzq", padre, new Vector3(-x, 2.25f, z), new Vector3(0.6f, 4.5f, 0.6f), mMadera, true);
        Prim(PrimitiveType.Cube, "ArcoDer", padre, new Vector3(x, 2.25f, z), new Vector3(0.6f, 4.5f, 0.6f), mMadera, true);
        Prim(PrimitiveType.Cube, "ArcoViga", padre, new Vector3(0f, 4.7f, z), new Vector3(ancho + 1.6f, 0.7f, 0.6f), mLetrero);
        Letrero(nombre, padre, new Vector3(0f, 4.7f, z - 0.35f), 0.07f, new Color(1f, 0.85f, 0.4f));
        Guirnalda("LucesArco", padre, new Vector3(-x, 4.2f, z - 0.35f), new Vector3(x, 4.2f, z - 0.35f), 12, 0.6f);
        Cono("PicoIzq", padre, new Vector3(-x, 4.5f, z), new Vector3(0.7f, 0.9f, 0.7f), mNieve);
        Cono("PicoDer", padre, new Vector3(x, 4.5f, z), new Vector3(0.7f, 0.9f, 0.7f), mNieve);
    }

    static void Rampa(Transform padre, float z0, float z1, float altura, float ancho)
    {
        float largo = z1 - z0;
        float angulo = Mathf.Atan2(altura, largo) * Mathf.Rad2Deg;
        float largoReal = Mathf.Sqrt(largo * largo + altura * altura);
        Quaternion rot = Quaternion.Euler(-angulo, 0f, 0f);
        Vector3 centroArriba = new Vector3(0f, altura * 0.5f, (z0 + z1) * 0.5f);

        GameObject rampa = Prim(PrimitiveType.Cube, "Rampa", padre, centroArriba + rot * Vector3.down * 0.5f,
                                new Vector3(ancho, 1f, largoReal), mNieve, true);
        rampa.transform.localRotation = rot;
        foreach (float lado in new[] { -1f, 1f })
        {
            GameObject pared = Prim(PrimitiveType.Cube, "ParedRampa", padre, centroArriba + rot * new Vector3(lado * (ancho * 0.5f + 0.2f), 0.1f, 0f),
                                    new Vector3(0.4f, 1.4f, largoReal), mMadera, true);
            pared.transform.localRotation = rot;
        }
    }

    // Árbol de Navidad grande con focos y estrella (meta del nivel y decoración del menú)
    static GameObject ArbolDeLaLuz(Transform padre, Vector3 pos, bool encendido, out Renderer[] focos, out Renderer estrella, out Light luz)
    {
        GameObject raiz = Vacio("ArbolDeLaLuz", padre, pos);
        Transform r = raiz.transform;
        Prim(PrimitiveType.Cylinder, "Tronco", r, new Vector3(0f, 1.2f, 0f), new Vector3(1f, 1.2f, 1f), mTronco, true);
        Cono("Copa1", r, new Vector3(0f, 1.6f, 0f), new Vector3(6f, 3f, 6f), mPinoOscuro);
        Cono("Copa2", r, new Vector3(0f, 3.3f, 0f), new Vector3(4.6f, 2.6f, 4.6f), mPinoOscuro);
        Cono("Copa3", r, new Vector3(0f, 4.9f, 0f), new Vector3(3.2f, 2.3f, 3.2f), mPinoOscuro);
        Cono("Copa4", r, new Vector3(0f, 6.4f, 0f), new Vector3(1.8f, 1.8f, 1.8f), mPinoOscuro);

        GameObject est = Vacio("Estrella", r, new Vector3(0f, 8.5f, 0f));
        Prim(PrimitiveType.Cube, "PuntaA", est.transform, Vector3.zero, new Vector3(0.9f, 0.9f, 0.25f), mEstrella);
        GameObject b = Prim(PrimitiveType.Cube, "PuntaB", est.transform, Vector3.zero, new Vector3(0.9f, 0.9f, 0.25f), mEstrella, false, new Vector3(0f, 0f, 45f));
        est.AddComponent<Rotador>().velocidad = new Vector3(0f, 45f, 0f);
        estrella = b.GetComponent<Renderer>();

        GameObject contenedor = Vacio("Focos", r, Vector3.zero);
        focos = new Renderer[26];
        for (int i = 0; i < focos.Length; i++)
        {
            float h = 1.9f + i * 0.24f;
            float radio = Mathf.Max(0.35f, 2.75f * (1f - (h - 1.6f) / 6.7f)) + 0.1f;
            float a = i * 1.1f;
            focos[i] = Prim(PrimitiveType.Sphere, "Foco" + i, contenedor.transform,
                            new Vector3(Mathf.Cos(a) * radio, h, Mathf.Sin(a) * radio), Vector3.one * 0.32f, mFoco).GetComponent<Renderer>();
        }
        if (encendido) contenedor.AddComponent<LucesNavidad>().probabilidadFalla = 0.03f;

        luz = PuntoDeLuz("LuzArbol", r, new Vector3(0f, 5f, -2f), new Color(1f, 0.8f, 0.5f), encendido ? 8f : 0f, 25f);
        return raiz;
    }
}
