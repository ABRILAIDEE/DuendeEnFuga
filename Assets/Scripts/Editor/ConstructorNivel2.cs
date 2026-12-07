using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// NIVEL 2: "Los Tejados del Pueblo".
// Inicio → Zona 1 (Tejados) → Zona 2 (Calle de los Adornos) → Zona 3 (Plaza Congelada) → Trineo de Santa.
// El recorrido avanza hacia +Z. La calle está muy abajo (y = -16): caer entre las casas cuesta una vida.
public static partial class ConstructorJuego
{
    static GameObject pfChimenea, pfCarambano, pfPendulo, pfTrineo, pfLanzador, pfProyectil;
    const float AlturaCalle = -16f;

    // =====================================================================
    // Prefabs del Nivel 2
    // =====================================================================
    static void CrearPrefabsNivel2()
    {
        pfProyectil = Guardar(CrearProyectil(), "BolaLanzada");
        pfChimenea = Guardar(CrearChimenea(), "ChimeneaTrampolin");
        pfCarambano = Guardar(CrearCarambano(), "Carambano");
        pfPendulo = Guardar(CrearPendulo(), "EsferaPendulo");
        pfTrineo = Guardar(CrearTrineo(), "TrineoMovil");
        pfLanzador = Guardar(CrearLanzador(), "MunecoLanzador");
    }

    static GameObject CrearProyectil()
    {
        GameObject raiz = Prim(PrimitiveType.Sphere, "BolaLanzada", null, Vector3.zero, Vector3.one * 0.45f, mNieve);
        Rigidbody rb = raiz.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        SphereCollider sc = raiz.AddComponent<SphereCollider>();
        sc.isTrigger = true;
        sc.radius = 0.9f;
        raiz.AddComponent<ProyectilNieve>();
        Trampa t = raiz.AddComponent<Trampa>();
        t.tipo = TipoTrampa.Empujar;
        t.fuerzaEmpuje = 8f;
        t.fuerzaVertical = 4f;
        t.espera = 0.2f;
        return raiz;
    }

    static GameObject CrearChimenea()
    {
        GameObject raiz = new GameObject("ChimeneaTrampolin");
        Prim(PrimitiveType.Cube, "Cuerpo", raiz.transform, new Vector3(0f, 0.7f, 0f), new Vector3(1.6f, 1.4f, 1.6f), mLadrillo, true);
        Prim(PrimitiveType.Cube, "Borde", raiz.transform, new Vector3(0f, 1.45f, 0f), new Vector3(1.85f, 0.2f, 1.85f), mLadrillo, true);
        Prim(PrimitiveType.Cube, "Hollin", raiz.transform, new Vector3(0f, 1.56f, 0f), new Vector3(1.2f, 0.02f, 1.2f), mNegro);

        // Humo: un poco siempre, y una bocanada grande al rebotar
        GameObject humoGo = Vacio("Humo", raiz.transform, new Vector3(0f, 1.6f, 0f));
        ParticleSystem humo = humoGo.AddComponent<ParticleSystem>();
        ParticleSystem.MainModule main = humo.main;
        main.startLifetime = 1.8f;
        main.startSpeed = new ParticleSystem.MinMaxCurve(1.5f, 4f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.5f, 1.1f);
        main.startColor = new Color(0.75f, 0.72f, 0.85f, 0.6f);
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        ParticleSystem.EmissionModule em = humo.emission;
        em.rateOverTime = 4f;
        ParticleSystem.ShapeModule sh = humo.shape;
        sh.shapeType = ParticleSystemShapeType.Cone;
        sh.angle = 12f;
        sh.radius = 0.4f;
        sh.rotation = new Vector3(-90f, 0f, 0f); // hacia arriba
        humo.GetComponent<ParticleSystemRenderer>().sharedMaterial = mCopo;

        GameObject zona = Vacio("Rebote", raiz.transform, new Vector3(0f, 1.9f, 0f));
        BoxCollider bc = zona.AddComponent<BoxCollider>();
        bc.isTrigger = true;
        bc.size = new Vector3(1.6f, 0.8f, 1.6f);
        Trampolin tr = zona.AddComponent<Trampolin>();
        tr.humo = humo;
        return raiz;
    }

    static GameObject CrearCarambano()
    {
        GameObject raiz = new GameObject("Carambano");
        Rigidbody rb = raiz.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        CapsuleCollider cc = raiz.AddComponent<CapsuleCollider>();
        cc.isTrigger = true;
        cc.center = new Vector3(0f, -0.6f, 0f);
        cc.height = 1.3f;
        cc.radius = 0.35f;
        Cono("Hielo", raiz.transform, Vector3.zero, new Vector3(0.5f, 1.25f, 0.5f), mCarambano, new Vector3(180f, 0f, 0f));
        Cono("Hielo2", raiz.transform, new Vector3(0.2f, 0f, 0.1f), new Vector3(0.25f, 0.6f, 0.25f), mCarambano, new Vector3(180f, 0f, 0f));
        raiz.AddComponent<Carambano>();
        return raiz;
    }

    static GameObject CrearPendulo()
    {
        GameObject raiz = new GameObject("EsferaPendulo");
        Rigidbody rb = raiz.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        raiz.AddComponent<Pendulo>().amplitud = 45f;
        Prim(PrimitiveType.Sphere, "Gancho", raiz.transform, Vector3.zero, Vector3.one * 0.35f, mDorado);
        Prim(PrimitiveType.Cylinder, "Cuerda", raiz.transform, new Vector3(0f, -3.05f, 0f), new Vector3(0.08f, 3.05f, 0.08f), mDorado);
        Prim(PrimitiveType.Cylinder, "Tapa", raiz.transform, new Vector3(0f, -6.1f, 0f), new Vector3(0.6f, 0.15f, 0.6f), mDorado);
        GameObject bola = Prim(PrimitiveType.Sphere, "Esfera", raiz.transform, new Vector3(0f, -7.2f, 0f), Vector3.one * 2.2f, mRojo, true);
        bola.GetComponent<Collider>().isTrigger = true;
        Trampa t = bola.AddComponent<Trampa>();
        t.tipo = TipoTrampa.Empujar;
        t.fuerzaEmpuje = 13f;
        t.fuerzaVertical = 5f;
        Prim(PrimitiveType.Cylinder, "Franja", bola.transform, Vector3.zero, new Vector3(1.02f, 0.06f, 1.02f), mDorado);
        return raiz;
    }

    // Trineo que va y viene y lleva a Pino encima. El origen es la superficie donde se para.
    static GameObject CrearTrineo()
    {
        GameObject raiz = new GameObject("TrineoMovil");
        Rigidbody rb = raiz.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        raiz.AddComponent<PlataformaMovil>();
        raiz.AddComponent<ObstaculoMovil>().modo = ModoMovimiento.IdaVuelta;

        Prim(PrimitiveType.Cube, "Base", raiz.transform, new Vector3(0f, -0.25f, 0f), new Vector3(2.8f, 0.5f, 4f), mRojo, true);
        Prim(PrimitiveType.Cube, "LadoIzq", raiz.transform, new Vector3(-1.45f, 0.15f, 0f), new Vector3(0.12f, 0.35f, 4f), mDorado);
        Prim(PrimitiveType.Cube, "LadoDer", raiz.transform, new Vector3(1.45f, 0.15f, 0f), new Vector3(0.12f, 0.35f, 4f), mDorado);
        foreach (float x in new[] { -1.1f, 1.1f })
        {
            Prim(PrimitiveType.Cylinder, "Patin", raiz.transform, new Vector3(x, -0.75f, 0f), new Vector3(0.14f, 2.1f, 0.14f), mDorado, false, new Vector3(90f, 0f, 0f));
            Prim(PrimitiveType.Sphere, "Rizo", raiz.transform, new Vector3(x, -0.55f, 2.15f), Vector3.one * 0.35f, mDorado);
        }
        Guirnalda("Luces", raiz.transform, new Vector3(-1.45f, 0.38f, -1.9f), new Vector3(-1.45f, 0.38f, 1.9f), 6);
        return raiz;
    }

    static GameObject CrearLanzador()
    {
        GameObject raiz = new GameObject("MunecoLanzador");
        CapsuleCollider cc = raiz.AddComponent<CapsuleCollider>();
        cc.center = new Vector3(0f, 1f, 0f);
        cc.height = 2f;
        cc.radius = 0.55f;
        Prim(PrimitiveType.Sphere, "Base", raiz.transform, new Vector3(0f, 0.45f, 0f), Vector3.one * 0.95f, mNieve);
        Prim(PrimitiveType.Sphere, "Torso", raiz.transform, new Vector3(0f, 1.15f, 0f), Vector3.one * 0.7f, mNieve);
        Prim(PrimitiveType.Sphere, "Cabeza", raiz.transform, new Vector3(0f, 1.68f, 0f), Vector3.one * 0.52f, mNieve);
        Prim(PrimitiveType.Sphere, "OjoIzq", raiz.transform, new Vector3(-0.1f, 1.74f, 0.22f), new Vector3(0.1f, 0.07f, 0.06f), mOjos);
        Prim(PrimitiveType.Sphere, "OjoDer", raiz.transform, new Vector3(0.1f, 1.74f, 0.22f), new Vector3(0.1f, 0.07f, 0.06f), mOjos);
        Cono("Nariz", raiz.transform, new Vector3(0f, 1.66f, 0.24f), new Vector3(0.09f, 0.3f, 0.09f), mZanahoria, new Vector3(90f, 0f, 0f));
        Prim(PrimitiveType.Cylinder, "Bufanda", raiz.transform, new Vector3(0f, 1.42f, 0f), new Vector3(0.55f, 0.06f, 0.55f), mRegaloAzul);
        Prim(PrimitiveType.Cylinder, "Gorro", raiz.transform, new Vector3(0f, 1.98f, 0f), new Vector3(0.34f, 0.12f, 0.34f), mRegaloAzul);
        Prim(PrimitiveType.Cylinder, "Brazo", raiz.transform, new Vector3(0.45f, 1.45f, 0.1f), new Vector3(0.06f, 0.35f, 0.06f), mTroncoMuerto, false, new Vector3(-30f, 0f, -35f));
        Prim(PrimitiveType.Sphere, "BolaEnMano", raiz.transform, new Vector3(0.62f, 1.75f, 0.25f), Vector3.one * 0.3f, mNieve);
        Transform punto = Vacio("PuntoLanzamiento", raiz.transform, new Vector3(0.62f, 1.8f, 0.6f)).transform;

        MunecoLanzador ml = raiz.AddComponent<MunecoLanzador>();
        ml.prefabProyectil = pfProyectil;
        ml.puntoLanzamiento = punto;
        return raiz;
    }

    // =====================================================================
    // Casas y tejados
    // =====================================================================
    static readonly Material[] coloresPared = new Material[3];

    // Casa con techo plano (la azotea está a la altura "arriba")
    static void CasaPlana(Transform padre, string nombre, float z0, float z1, float ancho, float arriba, Material pared, bool resbaloso = false)
    {
        float zc = (z0 + z1) * 0.5f, largo = z1 - z0;
        Cuerpo(padre, nombre, zc, largo, ancho, arriba - 0.4f, pared);
        Bloque(nombre + "_Azotea", padre, 0f, zc, ancho + 0.4f, largo, arriba, resbaloso ? mHielo : mNieve, 0.4f);
        if (resbaloso) ZonaHielo(padre, new Vector3(0f, arriba + 0.3f, zc), new Vector3(ancho, 0.6f, largo), Quaternion.identity);
    }

    // Casa con techo de dos aguas: se sube desde z0 hasta la cumbre (a la mitad) y se baja hasta z1
    static void CasaDosAguas(Transform padre, string nombre, float z0, float z1, float ancho, float base_, float cumbre, Material pared, bool resbaloso)
    {
        float zc = (z0 + z1) * 0.5f, largo = z1 - z0;
        Cuerpo(padre, nombre, zc, largo, ancho, base_, pared);

        // Ático: rellena el triángulo bajo el techo
        float h = cumbre - base_;
        Prim(PrimitiveType.Cube, nombre + "_Atico", padre, new Vector3(0f, base_ + h * 0.25f, zc), new Vector3(ancho, h * 0.5f, largo * 0.5f), pared);

        Material techo = resbaloso ? mHielo : mNieve;
        Pendiente(padre, nombre + "_TechoA", z0, base_, zc, cumbre, ancho + 0.6f, techo, resbaloso);
        Pendiente(padre, nombre + "_TechoB", zc, cumbre, z1, base_, ancho + 0.6f, techo, resbaloso);
        Prim(PrimitiveType.Cylinder, nombre + "_Cumbre", padre, new Vector3(0f, cumbre + 0.05f, zc), new Vector3(0.35f, ancho * 0.5f + 0.35f, 0.35f), mTejado, false, new Vector3(0f, 0f, 90f));
    }

    static void Cuerpo(Transform padre, string nombre, float zc, float largo, float ancho, float arriba, Material pared)
    {
        float alto = arriba - AlturaCalle;
        Prim(PrimitiveType.Cube, nombre, padre, new Vector3(0f, AlturaCalle + alto * 0.5f, zc), new Vector3(ancho, alto, largo), pared, true);
        Ventanas(padre, 0f, zc, ancho, largo, arriba);
    }

    // Ventanas iluminadas en las fachadas
    static void Ventanas(Transform padre, float x, float zc, float ancho, float largo, float arriba)
    {
        for (float y = arriba - 2.2f; y > arriba - 12f; y -= 3.2f)
        {
            for (float dx = -ancho * 0.5f + 1.5f; dx <= ancho * 0.5f - 1.4f; dx += 2.6f)
                Prim(PrimitiveType.Cube, "Ventana", padre, new Vector3(x + dx, y, zc - largo * 0.5f - 0.03f), new Vector3(0.9f, 1.2f, 0.06f), mVentana);
            foreach (float lado in new[] { -1f, 1f })
                for (float dz = -largo * 0.5f + 1.5f; dz <= largo * 0.5f - 1.4f; dz += 3f)
                    Prim(PrimitiveType.Cube, "Ventana", padre, new Vector3(x + lado * (ancho * 0.5f + 0.03f), y, zc + dz), new Vector3(0.06f, 1.2f, 0.9f), mVentana);
        }
    }

    // Pendiente de techo de (z0, y0) a (z1, y1); la cara de arriba es la que se pisa
    static void Pendiente(Transform padre, string nombre, float z0, float y0, float z1, float y1, float ancho, Material mat, bool resbaloso)
    {
        float dz = z1 - z0, dy = y1 - y0;
        float largo = Mathf.Sqrt(dz * dz + dy * dy) + 0.1f;
        Quaternion rot = Quaternion.Euler(-Mathf.Atan2(dy, dz) * Mathf.Rad2Deg, 0f, 0f);
        Vector3 centroArriba = new Vector3(0f, (y0 + y1) * 0.5f, (z0 + z1) * 0.5f);
        GameObject p = Prim(PrimitiveType.Cube, nombre, padre, centroArriba + rot * Vector3.down * 0.2f, new Vector3(ancho, 0.4f, largo), mat, true);
        p.transform.localRotation = rot;
        if (resbaloso) ZonaHielo(padre, centroArriba + rot * Vector3.up * 0.3f, new Vector3(ancho, 0.6f, largo), rot);
    }

    static void ZonaHielo(Transform padre, Vector3 pos, Vector3 tam, Quaternion rot)
    {
        GameObject z = Vacio("ZonaHielo", padre, pos);
        z.transform.localRotation = rot;
        BoxCollider bc = z.AddComponent<BoxCollider>();
        bc.isTrigger = true;
        bc.size = tam;
        z.AddComponent<PisoHielo>();
    }

    // Casas de fondo a los lados (decoración)
    static void CasaFondo(Transform padre, float x, float z, float ancho, float largo, float arriba, Material pared)
    {
        GameObject g = Vacio("CasaFondo", padre, new Vector3(x, 0f, 0f));
        float alto = arriba - AlturaCalle;
        Prim(PrimitiveType.Cube, "Cuerpo", g.transform, new Vector3(0f, AlturaCalle + alto * 0.5f, z), new Vector3(ancho, alto, largo), pared);
        Ventanas(g.transform, 0f, z, ancho, largo, arriba);
        float h = Mathf.Min(ancho, largo) * 0.35f;
        Cono("Techo", g.transform, new Vector3(0f, arriba, z), new Vector3(ancho * 1.25f, h, largo * 1.25f), mNieve, new Vector3(0f, 45f, 0f));
        Prim(PrimitiveType.Cube, "Chimenea", g.transform, new Vector3(ancho * 0.25f, arriba + h * 0.6f, z), new Vector3(0.8f, 1.6f, 0.8f), mLadrillo);
    }

    // =====================================================================
    // Escena del Nivel 2
    // =====================================================================
    static void ConstruirNivel2()
    {
        Scene escena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        CrearPrefabsNivel2();
        coloresRegalo = new[] { mRegaloRojo, mRegaloMorado, mRegaloVerde, mRegaloAzul };
        coloresPared[0] = mParedA; coloresPared[1] = mParedB; coloresPared[2] = mParedC;

        Transform ambiente = new GameObject("Ambiente").transform;
        Ambiente(ambiente, 0.011f);
        Transform nivel = new GameObject("Nivel").transform;
        Transform regalos = new GameObject("Regalos").transform;

        // ---------------- INICIO: azotea ----------------
        Transform inicio = Vacio("Inicio", nivel, Vector3.zero).transform;
        CasaPlana(inicio, "CasaInicio", -6f, 6f, 10f, 0f, mParedA);
        GameObject cp1 = Poner(pfCheckpoint, inicio, new Vector3(0f, 0f, -2f));
        cp1.GetComponent<Checkpoint>().mensaje = "¡PUNTO DE CONTROL!";
        Arco(inicio, 5.5f, 10f, "LOS TEJADOS DEL PUEBLO");

        // ---------------- ZONA 1: LOS TEJADOS ----------------
        Transform z1 = Vacio("Zona1_Tejados", nivel, Vector3.zero).transform;
        CasaDosAguas(z1, "Casa1", 8f, 18f, 8f, 0f, 2f, mParedB, false);
        CasaDosAguas(z1, "Casa2_Resbalosa", 20f, 30f, 8f, 0.5f, 2.5f, mParedC, true);
        Letrero("¡CUIDADO, RESBALA!", z1, new Vector3(0f, 4.2f, 20.5f), 0.06f, new Color(0.6f, 0.9f, 1f));
        CasaPlana(z1, "Casa3", 32f, 41.5f, 8f, 0f, mParedA);
        Poner(pfChimenea, z1, new Vector3(0f, 0f, 37.5f));
        Letrero("¡SALTA EN LA CHIMENEA!", z1, new Vector3(0f, 3.5f, 41.4f), 0.07f, new Color(1f, 0.8f, 0.4f));

        // Azotea alta con carámbanos colgando de vigas
        CasaPlana(z1, "Casa4_Alta", 41.5f, 55f, 8f, 6f, mParedB);
        foreach (float zv in new[] { 44.5f, 48.5f, 52.5f })
        {
            Prim(PrimitiveType.Cylinder, "Poste", z1, new Vector3(-4.3f, 8.5f, zv), new Vector3(0.3f, 2.5f, 0.3f), mMadera, true);
            Prim(PrimitiveType.Cylinder, "Poste", z1, new Vector3(4.3f, 8.5f, zv), new Vector3(0.3f, 2.5f, 0.3f), mMadera, true);
            Prim(PrimitiveType.Cube, "Viga", z1, new Vector3(0f, 11.2f, zv), new Vector3(9f, 0.4f, 0.5f), mMadera);
            Guirnalda("LucesViga", z1, new Vector3(-4f, 10.9f, zv - 0.3f), new Vector3(4f, 10.9f, zv - 0.3f), 9, 0.4f);
            foreach (float xc in new[] { -2.6f, 0f, 2.6f })
            {
                GameObject c = Poner(pfCarambano, z1, new Vector3(xc, 11f, zv));
                c.GetComponent<Carambano>().alturaSuelo = 6.1f;
            }
        }

        PuntoDeLuz("LuzTejados1", z1, new Vector3(0f, 7f, 14f), new Color(1f, 0.7f, 0.4f), 6f, 18f);
        PuntoDeLuz("LuzTejados2", z1, new Vector3(0f, 7f, 34f), new Color(0.6f, 0.4f, 1f), 6f, 18f);
        PuntoDeLuz("LuzCarambanos", z1, new Vector3(0f, 12f, 48f), new Color(0.4f, 0.7f, 1f), 7f, 18f);

        PonerRegalo(regalos, new Vector3(0f, 3f, 13f));        // sobre la cumbre
        PonerRegalo(regalos, new Vector3(3f, 2.6f, 25f));      // en el techo resbaloso
        PonerRegalo(regalos, new Vector3(-3f, 1f, 35f));
        PonerRegalo(regalos, new Vector3(0f, 7f, 48.5f));      // bajo los carámbanos
        PonerRegalo(regalos, new Vector3(3f, 7f, 54f));

        // ---------------- ZONA 2: LA CALLE DE LOS ADORNOS ----------------
        Transform z2 = Vacio("Zona2_Adornos", nivel, Vector3.zero).transform;
        CasaPlana(z2, "Casa5", 57f, 66f, 8f, 3f, mParedC);
        GameObject cp2 = Poner(pfCheckpoint, z2, new Vector3(0f, 3f, 61f));
        cp2.GetComponent<Checkpoint>().mensaje = "ZONA 2: LA CALLE DE LOS ADORNOS";
        Arco(z2, 65.5f, 8f, "LA CALLE DE LOS ADORNOS");

        // Puente angosto con esferas gigantes que se balancean
        Bloque("PuenteGuirnaldas", z2, 0f, 76f, 3f, 20f, 3f, mMadera, 0.4f);
        float[] zEsferas = { 70f, 75.5f, 81f };
        Material[] coloresEsfera = { mRojo, mDorado, mRegaloAzul };
        for (int i = 0; i < zEsferas.Length; i++)
        {
            float ze = zEsferas[i];
            Prim(PrimitiveType.Cylinder, "PosteIzq", z2, new Vector3(-6.6f, -2f, ze), new Vector3(0.35f, 14f, 0.35f), mMetalOscuro, true);
            Prim(PrimitiveType.Cylinder, "PosteDer", z2, new Vector3(6.6f, -2f, ze), new Vector3(0.35f, 14f, 0.35f), mMetalOscuro, true);
            Prim(PrimitiveType.Cube, "Barra", z2, new Vector3(0f, 11.8f, ze), new Vector3(13.6f, 0.35f, 0.35f), mMetalOscuro);
            GameObject p = Poner(pfPendulo, z2, new Vector3(0f, 11.5f, ze));
            p.GetComponent<Pendulo>().desfase = i * 1.3f;
            p.transform.Find("Esfera").GetComponent<Renderer>().sharedMaterial = coloresEsfera[i];
        }

        // Trineos: uno cruza el hueco y otro sube a la plaza como elevador
        CasaPlana(z2, "Casa6", 86f, 92f, 8f, 3f, mParedA);
        GameObject t1 = Poner(pfTrineo, z2, new Vector3(0f, 3.15f, 101f));
        ObstaculoMovil m1 = t1.GetComponent<ObstaculoMovil>();
        m1.desplazamiento = new Vector3(0f, 0f, 6.8f);
        m1.velocidad = 0.7f;
        CasaPlana(z2, "Casa7", 110f, 116f, 8f, 3f, mParedB);
        GameObject t2 = Poner(pfTrineo, z2, new Vector3(0f, 4.6f, 118f));
        ObstaculoMovil m2 = t2.GetComponent<ObstaculoMovil>();
        m2.desplazamiento = new Vector3(0f, 1.6f, 0f);
        m2.velocidad = 0.9f;

        PuntoDeLuz("LuzAdornos1", z2, new Vector3(0f, 8f, 76f), new Color(1f, 0.5f, 0.4f), 7f, 20f);
        PuntoDeLuz("LuzAdornos2", z2, new Vector3(0f, 8f, 101f), new Color(0.6f, 0.4f, 1f), 7f, 20f);

        PonerRegalo(regalos, new Vector3(0f, 4.2f, 72.8f));    // entre esferas
        PonerRegalo(regalos, new Vector3(0f, 4.2f, 78.2f));
        PonerRegalo(regalos, new Vector3(0f, 5.4f, 101f));     // sobre el camino del trineo
        PonerRegalo(regalos, new Vector3(3f, 4f, 114f));

        // ---------------- ZONA 3: LA PLAZA CONGELADA ----------------
        Transform z3 = Vacio("Zona3_Plaza", nivel, Vector3.zero).transform;
        Transform plaza = Vacio("PlazaNavMesh", z3, Vector3.zero).transform;
        Bloque("Plaza", plaza, 0f, 145f, 30f, 50f, 6f, mNieve);
        Prim(PrimitiveType.Cube, "BasePlaza", z3, new Vector3(0f, (6f + AlturaCalle) * 0.5f - 0.5f, 145f), new Vector3(29f, 6f - AlturaCalle - 1f, 49f), mMetalOscuro);

        // Fuente congelada al centro
        GameObject fuente = Prim(PrimitiveType.Cylinder, "Fuente", plaza, new Vector3(0f, 6.4f, 140f), new Vector3(5f, 0.4f, 5f), mMetal, true);
        ColliderDeMalla(fuente);
        Prim(PrimitiveType.Cylinder, "AguaCongelada", plaza, new Vector3(0f, 6.82f, 140f), new Vector3(4.4f, 0.03f, 4.4f), mHielo);
        Prim(PrimitiveType.Cylinder, "Pilar", plaza, new Vector3(0f, 7.4f, 140f), new Vector3(0.7f, 1f, 0.7f), mCarambano, true);

        // Puestos del mercado navideño (sirven para cubrirse de las bolas)
        Vector3[] puestos = { new Vector3(-9f, 6f, 129f), new Vector3(9f, 6f, 133f), new Vector3(-10f, 6f, 145f), new Vector3(10f, 6f, 150f), new Vector3(-5f, 6f, 157f), new Vector3(6f, 6f, 160f) };
        for (int i = 0; i < puestos.Length; i++)
        {
            Vector3 p = puestos[i];
            Prim(PrimitiveType.Cube, "Puesto", plaza, p + new Vector3(0f, 0.6f, 0f), new Vector3(3f, 1.2f, 2f), mMadera, true);
            Prim(PrimitiveType.Cube, "Techito", plaza, p + new Vector3(0f, 2.3f, 0f), new Vector3(3.4f, 0.25f, 2.4f), coloresRegalo[i % coloresRegalo.Length]);
            Prim(PrimitiveType.Cylinder, "Palo", plaza, p + new Vector3(-1.4f, 1.6f, 0.9f), new Vector3(0.1f, 0.7f, 0.1f), mMadera);
            Prim(PrimitiveType.Cylinder, "Palo", plaza, p + new Vector3(1.4f, 1.6f, 0.9f), new Vector3(0.1f, 0.7f, 0.1f), mMadera);
            Guirnalda("LucesPuesto", plaza, p + new Vector3(-1.6f, 2.1f, 1.15f), p + new Vector3(1.6f, 2.1f, 1.15f), 6, 0.2f);
        }
        foreach (Vector3 p in new[] { new Vector3(-13f, 6f, 125f), new Vector3(13f, 6f, 126f), new Vector3(-13.5f, 6f, 165f), new Vector3(13.5f, 6f, 166f) })
            Poner(pfPino3D, plaza, p, Random.Range(0f, 360f));

        GameObject cp3 = Poner(pfCheckpoint, z3, new Vector3(0f, 6f, 123f));
        Checkpoint c3 = cp3.GetComponent<Checkpoint>();
        c3.mensaje = "ZONA 3: LA PLAZA CONGELADA";
        cp3.GetComponent<BoxCollider>().size = new Vector3(30f, 3f, 1.5f);

        // Muñequitos que lanzan bolas de nieve
        GameObject l1 = Poner(pfLanzador, z3, new Vector3(-12.5f, 6f, 137f), 90f);
        GameObject l2 = Poner(pfLanzador, z3, new Vector3(12.5f, 6f, 142f), -90f);
        GameObject l3 = Poner(pfLanzador, z3, new Vector3(-12.5f, 6f, 153f), 90f);

        // Meta: el trineo de Santa con dos renos
        GameObject trineo = TrineoSanta(z3, new Vector3(0f, 6f, 166f), out Renderer[] focos, out Light luz);
        SphereCollider meta = trineo.AddComponent<SphereCollider>();
        meta.isTrigger = true;
        meta.radius = 4.2f;
        meta.center = new Vector3(0f, 1.5f, 0f);
        Meta m = trineo.AddComponent<Meta>();
        m.luces = focos;
        m.luzArbol = luz;
        m.despegar = trineo.transform;

        PuntoDeLuz("LuzPlaza1", z3, new Vector3(-8f, 12f, 135f), new Color(1f, 0.7f, 0.4f), 8f, 24f);
        PuntoDeLuz("LuzPlaza2", z3, new Vector3(8f, 12f, 155f), new Color(0.6f, 0.4f, 1f), 8f, 24f);

        PonerRegalo(regalos, new Vector3(-13f, 7f, 129f));
        PonerRegalo(regalos, new Vector3(13f, 7f, 156f));
        PonerRegalo(regalos, new Vector3(0f, 8.8f, 140f));     // encima de la fuente

        GameObject escarcha = Poner(pfEscarcha, z3, new Vector3(-6f, 6f, 150f), 180f);

        // ---------------- Pueblo de fondo y calle ----------------
        Transform pueblo = Vacio("PuebloFondo", nivel, Vector3.zero).transform;
        Prim(PrimitiveType.Cube, "Calle", pueblo, new Vector3(0f, AlturaCalle - 0.5f, 90f), new Vector3(300f, 1f, 400f), mNieve);
        Random.InitState(11);
        for (float z = -10f; z < 190f; z += Random.Range(9f, 14f))
        {
            foreach (float lado in new[] { -1f, 1f })
            {
                float ancho = Random.Range(7f, 10f), largo = Random.Range(7f, 10f);
                float x = lado * Random.Range(17f, 26f);
                CasaFondo(pueblo, x, z + Random.Range(-2f, 2f), ancho, largo, Random.Range(-2f, 9f), coloresPared[Random.Range(0, 3)]);
            }
        }
        for (float z = 0f; z < 180f; z += 22f)
            Guirnalda("GuirnaldaCalle", pueblo, new Vector3(-17f, 9f, z), new Vector3(17f, 9f, z + 4f), 22, 2.5f);

        // ---------------- Jugador, cámara y sistemas ----------------
        GameObject duende = Poner(pfPino, null, new Vector3(0f, 0.05f, -2f));
        Camera cam = CrearCamara(null, new Vector3(0f, 6f, -11f));
        cam.gameObject.AddComponent<CamaraSeguimiento>().objetivo = duende.transform;
        Nevada(cam.transform, new Vector3(0f, 12f, 12f), 45f);
        LucesFlotantes(cam.transform, 40f);

        escarcha.GetComponent<MunecoNieveIA>().jugador = duende.transform;

        GameObject sistemas = new GameObject("GameManager");
        GameManager gm = sistemas.AddComponent<GameManager>();
        gm.jugador = duende.GetComponent<VidaJugador>();
        gm.checkpointInicial = cp1.GetComponent<Checkpoint>();
        gm.numeroNivel = 2;
        gm.siguienteEscena = "";
        gm.tiempoLimite = 200f;
        gm.mensajeInicio = "ZONA 1: LOS TEJADOS";
        gm.mensajeMeta = "¡LLEGASTE AL TRINEO DE SANTA!";
        gm.mensajeVictoria = "¡Santa salvó la Navidad gracias a ti!";
        AudioJuego audio = sistemas.AddComponent<AudioJuego>();
        audio.musicaIntensa = true;
        audio.tempo = 150f;

        CrearInterfazNivel();

        // ---------------- Guardar y hornear el NavMesh de la plaza ----------------
        NavMeshSurface superficie = plaza.gameObject.AddComponent<NavMeshSurface>();
        superficie.collectObjects = CollectObjects.Children;
        superficie.useGeometry = UnityEngine.AI.NavMeshCollectGeometry.PhysicsColliders;
        superficie.agentTypeID = 0;

        EditorSceneManager.SaveScene(escena, EscenaNivel2);
        superficie.BuildNavMesh();
        string carpetaNav = CarpetaEscenas + "/Nivel2";
        if (!AssetDatabase.IsValidFolder(carpetaNav)) AssetDatabase.CreateFolder(CarpetaEscenas, "Nivel2");
        string rutaNav = carpetaNav + "/NavMesh-Plaza.asset";
        AssetDatabase.DeleteAsset(rutaNav);
        AssetDatabase.CreateAsset(superficie.navMeshData, rutaNav);
        EditorUtility.SetDirty(superficie);
        EditorSceneManager.MarkSceneDirty(escena);
        EditorSceneManager.SaveScene(escena, EscenaNivel2);
    }

    // Trineo de Santa con renos (meta del Nivel 2)
    static GameObject TrineoSanta(Transform padre, Vector3 pos, out Renderer[] focos, out Light luz)
    {
        GameObject raiz = Vacio("TrineoDeSanta", padre, pos);
        Transform r = raiz.transform;
        Prim(PrimitiveType.Cube, "Caja", r, new Vector3(0f, 1.2f, 0f), new Vector3(3.6f, 1.4f, 4.6f), mRojo, true);
        Prim(PrimitiveType.Cube, "Respaldo", r, new Vector3(0f, 2.3f, -1.9f), new Vector3(3.6f, 1.6f, 0.8f), mRojo);
        Prim(PrimitiveType.Cube, "Frente", r, new Vector3(0f, 1.9f, 2.4f), new Vector3(3.6f, 0.8f, 0.5f), mRojo);
        Prim(PrimitiveType.Cube, "BordeIzq", r, new Vector3(-1.85f, 1.95f, 0f), new Vector3(0.15f, 0.15f, 4.8f), mDorado);
        Prim(PrimitiveType.Cube, "BordeDer", r, new Vector3(1.85f, 1.95f, 0f), new Vector3(0.15f, 0.15f, 4.8f), mDorado);
        foreach (float x in new[] { -1.4f, 1.4f })
        {
            Prim(PrimitiveType.Cylinder, "Patin", r, new Vector3(x, 0.2f, 0.3f), new Vector3(0.2f, 2.8f, 0.2f), mDorado, false, new Vector3(90f, 0f, 0f));
            Prim(PrimitiveType.Sphere, "Rizo", r, new Vector3(x, 0.55f, 3.1f), Vector3.one * 0.6f, mDorado);
        }
        Prim(PrimitiveType.Sphere, "Costal", r, new Vector3(0f, 2.4f, -0.6f), new Vector3(2f, 1.6f, 1.6f), mMarron);
        Prim(PrimitiveType.Cube, "RegaloA", r, new Vector3(-0.8f, 2.2f, 0.7f), Vector3.one * 0.7f, mRegaloVerde);
        Prim(PrimitiveType.Cube, "RegaloB", r, new Vector3(0.8f, 2.15f, 0.8f), Vector3.one * 0.6f, mRegaloMorado);

        // Dos renos al frente
        foreach (float x in new[] { -1.3f, 1.3f })
        {
            Transform reno = Vacio("Reno", r, new Vector3(x, 0f, 6f)).transform;
            Prim(PrimitiveType.Capsule, "Cuerpo", reno, new Vector3(0f, 1.3f, 0f), new Vector3(0.8f, 0.9f, 0.8f), mMarron, false, new Vector3(90f, 0f, 0f));
            foreach (Vector2 pata in new[] { new Vector2(-0.25f, 0.6f), new Vector2(0.25f, 0.6f), new Vector2(-0.25f, -0.6f), new Vector2(0.25f, -0.6f) })
                Prim(PrimitiveType.Cylinder, "Pata", reno, new Vector3(pata.x, 0.45f, pata.y), new Vector3(0.15f, 0.45f, 0.15f), mMarron);
            Prim(PrimitiveType.Sphere, "Cabeza", reno, new Vector3(0f, 2.05f, 0.95f), Vector3.one * 0.6f, mMarron);
            Prim(PrimitiveType.Sphere, "Nariz", reno, new Vector3(0f, 2f, 1.27f), Vector3.one * 0.18f, x < 0f ? mOjos : mNegro);
            Prim(PrimitiveType.Cylinder, "CuernoIzq", reno, new Vector3(-0.2f, 2.5f, 0.85f), new Vector3(0.06f, 0.3f, 0.06f), mTronco, false, new Vector3(0f, 0f, 25f));
            Prim(PrimitiveType.Cylinder, "CuernoDer", reno, new Vector3(0.2f, 2.5f, 0.85f), new Vector3(0.06f, 0.3f, 0.06f), mTronco, false, new Vector3(0f, 0f, -25f));
            Prim(PrimitiveType.Cylinder, "Rienda", r, new Vector3(x * 0.8f, 1.6f, 3.8f), new Vector3(0.04f, 1.6f, 0.04f), mDorado, false, new Vector3(90f, 0f, 0f));
        }

        // Focos alrededor (se encienden al ganar)
        GameObject contenedor = Vacio("Focos", r, Vector3.zero);
        focos = new Renderer[16];
        for (int i = 0; i < focos.Length; i++)
        {
            float lado = i < 8 ? -1.95f : 1.95f;
            float z = -2.1f + (i % 8) * 0.6f;
            focos[i] = Prim(PrimitiveType.Sphere, "Foco" + i, contenedor.transform, new Vector3(lado, 2.15f, z), Vector3.one * 0.25f, mFoco).GetComponent<Renderer>();
        }
        luz = PuntoDeLuz("LuzTrineo", r, new Vector3(0f, 4f, -2f), new Color(1f, 0.8f, 0.5f), 0f, 22f);
        return raiz;
    }
}
