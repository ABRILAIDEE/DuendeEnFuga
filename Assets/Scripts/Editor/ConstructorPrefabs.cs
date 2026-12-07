using UnityEditor;
using UnityEngine;
using UnityEngine.AI;

// Prefabs del juego, armados solo con formas básicas.
public static partial class ConstructorJuego
{
    static GameObject pfPino, pfEscarcha, pfRegalo, pfCheckpoint, pfCaja, pfMartillo, pfBarredora, pfGalleta,
        pfBola, pfPino3D, pfArbolMuerto;

    static void CrearPrefabs()
    {
        AssetDatabase.DeleteAsset(CarpetaPrefabs + "/Pino.prefab"); // versión anterior (solo Pino)
        pfPino = Guardar(CrearDuende(), "Duende");
        pfEscarcha = Guardar(CrearEscarcha(), "Escarcha");
        pfRegalo = Guardar(CrearRegalo(), "Regalo");
        pfCheckpoint = Guardar(CrearCheckpoint(), "Checkpoint");
        pfCaja = Guardar(CrearCajaMovil(), "CajaMovil");
        pfMartillo = Guardar(CrearMartillo(), "Martillo");
        pfBarredora = Guardar(CrearBarredora(), "Barredora");
        pfGalleta = Guardar(CrearGalleta(), "Galleta");
        pfBola = Guardar(CrearBolaNieve(), "BolaNieve");
        pfPino3D = Guardar(CrearArbolPino(), "ArbolPino");
        pfArbolMuerto = Guardar(CrearArbolMuerto(), "ArbolMuerto");
    }

    static GameObject Guardar(GameObject go, string nombre)
    {
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, CarpetaPrefabs + "/" + nombre + ".prefab");
        Object.DestroyImmediate(go);
        return prefab;
    }

    // ---------- El duende jugable: lleva los dos modelos (Pino y Canela) y muestra el elegido ----------
    static GameObject CrearDuende()
    {
        GameObject raiz = new GameObject("Duende");
        raiz.tag = "Player";
        CharacterController cc = raiz.AddComponent<CharacterController>();
        cc.height = 1.7f;
        cc.radius = 0.4f;
        cc.center = new Vector3(0f, 0.85f, 0f);
        cc.slopeLimit = 50f;
        cc.stepOffset = 0.35f;
        cc.skinWidth = 0.05f;

        Transform pino = ModeloPino(raiz.transform);
        Transform canela = ModeloCanela(raiz.transform);

        AparienciaJugador apariencia = raiz.AddComponent<AparienciaJugador>();
        apariencia.modelos = new[] { pino, canela };
        JugadorMovimiento mov = raiz.AddComponent<JugadorMovimiento>();
        mov.modelo = pino;
        raiz.AddComponent<VidaJugador>();
        return raiz;
    }

    // Canela: vestido, trenzas y gorro verde con moño
    static Transform ModeloCanela(Transform padre)
    {
        Transform m = Vacio("Modelo_Canela", padre, Vector3.zero).transform;
        Cono("Vestido", m, new Vector3(0f, 0.05f, 0f), new Vector3(0.95f, 0.9f, 0.95f), mVestido);
        Prim(PrimitiveType.Capsule, "Cuerpo", m, new Vector3(0f, 0.78f, 0f), new Vector3(0.58f, 0.42f, 0.58f), mVestido);
        Prim(PrimitiveType.Cylinder, "Cinta", m, new Vector3(0f, 0.62f, 0f), new Vector3(0.66f, 0.05f, 0.66f), mBlanco);
        Prim(PrimitiveType.Cylinder, "Cuello", m, new Vector3(0f, 1.06f, 0f), new Vector3(0.58f, 0.06f, 0.58f), mBlanco);
        Prim(PrimitiveType.Sphere, "Cabeza", m, new Vector3(0f, 1.35f, 0f), new Vector3(0.6f, 0.6f, 0.6f), mPiel);
        Prim(PrimitiveType.Sphere, "Cabello", m, new Vector3(0f, 1.4f, -0.1f), new Vector3(0.64f, 0.62f, 0.46f), mCabello);
        Prim(PrimitiveType.Sphere, "Fleco", m, new Vector3(0f, 1.56f, 0.17f), new Vector3(0.48f, 0.14f, 0.2f), mCabello);
        Prim(PrimitiveType.Sphere, "OjoIzq", m, new Vector3(-0.12f, 1.4f, 0.26f), new Vector3(0.09f, 0.13f, 0.06f), mNegro);
        Prim(PrimitiveType.Sphere, "OjoDer", m, new Vector3(0.12f, 1.4f, 0.26f), new Vector3(0.09f, 0.13f, 0.06f), mNegro);
        Prim(PrimitiveType.Cube, "PestanaIzq", m, new Vector3(-0.14f, 1.475f, 0.265f), new Vector3(0.1f, 0.022f, 0.03f), mNegro, false, new Vector3(0f, 0f, 15f));
        Prim(PrimitiveType.Cube, "PestanaDer", m, new Vector3(0.14f, 1.475f, 0.265f), new Vector3(0.1f, 0.022f, 0.03f), mNegro, false, new Vector3(0f, 0f, -15f));
        Prim(PrimitiveType.Sphere, "MejillaIzq", m, new Vector3(-0.17f, 1.3f, 0.24f), new Vector3(0.1f, 0.06f, 0.04f), mMejilla);
        Prim(PrimitiveType.Sphere, "MejillaDer", m, new Vector3(0.17f, 1.3f, 0.24f), new Vector3(0.1f, 0.06f, 0.04f), mMejilla);
        Prim(PrimitiveType.Sphere, "Nariz", m, new Vector3(0f, 1.32f, 0.3f), Vector3.one * 0.07f, mMejilla);
        Cono("OrejaIzq", m, new Vector3(-0.29f, 1.38f, 0f), new Vector3(0.14f, 0.32f, 0.14f), mPiel, new Vector3(0f, 0f, 90f));
        Cono("OrejaDer", m, new Vector3(0.29f, 1.38f, 0f), new Vector3(0.14f, 0.32f, 0.14f), mPiel, new Vector3(0f, 0f, -90f));
        foreach (float lado in new[] { -1f, 1f })
        {
            Prim(PrimitiveType.Sphere, "Trenza1", m, new Vector3(lado * 0.28f, 1.22f, -0.08f), Vector3.one * 0.2f, mCabello);
            Prim(PrimitiveType.Sphere, "Trenza2", m, new Vector3(lado * 0.31f, 1.06f, -0.06f), Vector3.one * 0.18f, mCabello);
            Prim(PrimitiveType.Sphere, "Trenza3", m, new Vector3(lado * 0.33f, 0.92f, -0.04f), Vector3.one * 0.15f, mCabello);
            Prim(PrimitiveType.Sphere, "MonoTrenza", m, new Vector3(lado * 0.34f, 0.82f, -0.04f), new Vector3(0.16f, 0.09f, 0.09f), mRojo);
        }
        Prim(PrimitiveType.Cylinder, "BordeGorro", m, new Vector3(0f, 1.6f, 0f), new Vector3(0.66f, 0.05f, 0.66f), mBlanco);
        Cono("Gorro", m, new Vector3(0f, 1.6f, 0f), new Vector3(0.6f, 0.72f, 0.6f), mVerdePino, new Vector3(-20f, 0f, 0f));
        Prim(PrimitiveType.Sphere, "Pompon", m, new Vector3(0f, 2.28f, -0.25f), Vector3.one * 0.2f, mBlanco);
        Prim(PrimitiveType.Sphere, "MonoIzq", m, new Vector3(-0.1f, 1.66f, 0.29f), new Vector3(0.17f, 0.11f, 0.08f), mRojo);
        Prim(PrimitiveType.Sphere, "MonoDer", m, new Vector3(0.1f, 1.66f, 0.29f), new Vector3(0.17f, 0.11f, 0.08f), mRojo);
        Prim(PrimitiveType.Sphere, "PieIzq", m, new Vector3(-0.15f, 0.06f, 0.08f), new Vector3(0.2f, 0.12f, 0.3f), mRojo);
        Prim(PrimitiveType.Sphere, "PieDer", m, new Vector3(0.15f, 0.06f, 0.08f), new Vector3(0.2f, 0.12f, 0.3f), mRojo);
        return m;
    }

    // Pino: traje verde, cinturón y gorro rojo
    static Transform ModeloPino(Transform padre)
    {
        Transform m = Vacio("Modelo_Pino", padre, Vector3.zero).transform;
        Prim(PrimitiveType.Capsule, "Cuerpo", m, new Vector3(0f, 0.55f, 0f), new Vector3(0.75f, 0.55f, 0.75f), mVerdePino);
        Prim(PrimitiveType.Cylinder, "Cinturon", m, new Vector3(0f, 0.5f, 0f), new Vector3(0.78f, 0.04f, 0.78f), mNegro);
        Prim(PrimitiveType.Cube, "Hebilla", m, new Vector3(0f, 0.5f, 0.38f), new Vector3(0.16f, 0.12f, 0.04f), mDorado);
        Prim(PrimitiveType.Cylinder, "Bufanda", m, new Vector3(0f, 1.05f, 0f), new Vector3(0.66f, 0.07f, 0.66f), mRojo);
        Prim(PrimitiveType.Cube, "PuntaBufanda", m, new Vector3(0.16f, 0.88f, 0.3f), new Vector3(0.14f, 0.3f, 0.05f), mRojo, false, new Vector3(0f, 0f, 15f));
        Prim(PrimitiveType.Sphere, "Cabeza", m, new Vector3(0f, 1.35f, 0f), new Vector3(0.6f, 0.6f, 0.6f), mPiel);
        Prim(PrimitiveType.Sphere, "OjoIzq", m, new Vector3(-0.12f, 1.4f, 0.26f), new Vector3(0.09f, 0.12f, 0.06f), mNegro);
        Prim(PrimitiveType.Sphere, "OjoDer", m, new Vector3(0.12f, 1.4f, 0.26f), new Vector3(0.09f, 0.12f, 0.06f), mNegro);
        Prim(PrimitiveType.Sphere, "Nariz", m, new Vector3(0f, 1.31f, 0.3f), new Vector3(0.09f, 0.09f, 0.09f), mRojo);
        Cono("OrejaIzq", m, new Vector3(-0.27f, 1.38f, 0f), new Vector3(0.14f, 0.32f, 0.14f), mPiel, new Vector3(0f, 0f, 90f));
        Cono("OrejaDer", m, new Vector3(0.27f, 1.38f, 0f), new Vector3(0.14f, 0.32f, 0.14f), mPiel, new Vector3(0f, 0f, -90f));
        Prim(PrimitiveType.Cylinder, "BordeGorro", m, new Vector3(0f, 1.57f, 0f), new Vector3(0.66f, 0.05f, 0.66f), mBlanco);
        Cono("Gorro", m, new Vector3(0f, 1.57f, 0f), new Vector3(0.62f, 0.75f, 0.62f), mRojo, new Vector3(-20f, 0f, 0f));
        Prim(PrimitiveType.Sphere, "Pompon", m, new Vector3(0f, 2.27f, -0.26f), Vector3.one * 0.2f, mBlanco);
        Prim(PrimitiveType.Sphere, "PieIzq", m, new Vector3(-0.15f, 0.06f, 0.08f), new Vector3(0.2f, 0.12f, 0.3f), mNegro);
        Prim(PrimitiveType.Sphere, "PieDer", m, new Vector3(0.15f, 0.06f, 0.08f), new Vector3(0.2f, 0.12f, 0.3f), mNegro);
        return m;
    }

    // ---------- Escarcha, el muñeco de nieve malvado ----------
    static GameObject CrearEscarcha()
    {
        GameObject raiz = new GameObject("Escarcha");
        NavMeshAgent agente = raiz.AddComponent<NavMeshAgent>();
        agente.speed = 5.5f;
        agente.angularSpeed = 540f;
        agente.acceleration = 20f;
        agente.stoppingDistance = 0.8f;
        agente.radius = 0.5f;
        agente.height = 3f;
        agente.baseOffset = 0f;

        Transform m = Vacio("Modelo", raiz.transform, Vector3.zero).transform;
        Prim(PrimitiveType.Sphere, "Base", m, new Vector3(0f, 0.7f, 0f), Vector3.one * 1.5f, mEscarcha);
        Prim(PrimitiveType.Sphere, "Torso", m, new Vector3(0f, 1.75f, 0f), Vector3.one * 1.1f, mEscarcha);
        Prim(PrimitiveType.Sphere, "Cabeza", m, new Vector3(0f, 2.5f, 0f), Vector3.one * 0.8f, mEscarcha);
        Prim(PrimitiveType.Sphere, "OjoIzq", m, new Vector3(-0.15f, 2.6f, 0.33f), new Vector3(0.17f, 0.12f, 0.1f), mOjos, false, new Vector3(0f, 0f, -20f));
        Prim(PrimitiveType.Sphere, "OjoDer", m, new Vector3(0.15f, 2.6f, 0.33f), new Vector3(0.17f, 0.12f, 0.1f), mOjos, false, new Vector3(0f, 0f, 20f));
        Cono("Nariz", m, new Vector3(0f, 2.48f, 0.36f), new Vector3(0.13f, 0.45f, 0.13f), mZanahoria, new Vector3(90f, 0f, 0f));
        for (int i = 0; i < 5; i++)
        {
            float x = (i - 2) * 0.1f;
            float y = 2.3f + Mathf.Abs(i - 2) * -0.03f + 0.02f;
            Prim(PrimitiveType.Sphere, "Boca" + i, m, new Vector3(x, y, 0.35f), Vector3.one * 0.06f, mNegro);
        }
        Prim(PrimitiveType.Sphere, "Boton1", m, new Vector3(0f, 1.95f, 0.5f), Vector3.one * 0.12f, mNegro);
        Prim(PrimitiveType.Sphere, "Boton2", m, new Vector3(0f, 1.6f, 0.54f), Vector3.one * 0.12f, mNegro);
        Prim(PrimitiveType.Cylinder, "Ala", m, new Vector3(0f, 2.85f, 0f), new Vector3(0.95f, 0.03f, 0.95f), mNegro);
        Prim(PrimitiveType.Cylinder, "Copa", m, new Vector3(0f, 3.15f, 0f), new Vector3(0.55f, 0.3f, 0.55f), mNegro);
        Prim(PrimitiveType.Cylinder, "Cinta", m, new Vector3(0f, 2.93f, 0f), new Vector3(0.57f, 0.05f, 0.57f), mOjos);
        Prim(PrimitiveType.Cylinder, "BrazoIzq", m, new Vector3(-0.85f, 2f, 0f), new Vector3(0.08f, 0.5f, 0.08f), mTroncoMuerto, false, new Vector3(0f, 0f, 55f));
        Prim(PrimitiveType.Cylinder, "BrazoDer", m, new Vector3(0.85f, 2f, 0f), new Vector3(0.08f, 0.5f, 0.08f), mTroncoMuerto, false, new Vector3(0f, 0f, -55f));
        Prim(PrimitiveType.Cylinder, "DedoIzq", m, new Vector3(-1.2f, 2.35f, 0f), new Vector3(0.05f, 0.18f, 0.05f), mTroncoMuerto, false, new Vector3(0f, 0f, 10f));
        Prim(PrimitiveType.Cylinder, "DedoDer", m, new Vector3(1.2f, 2.35f, 0f), new Vector3(0.05f, 0.18f, 0.05f), mTroncoMuerto, false, new Vector3(0f, 0f, -10f));
        PuntoDeLuz("LuzOjos", m, new Vector3(0f, 2.6f, 0.8f), new Color(1f, 0.1f, 0.05f), 3f, 5f);

        MunecoNieveIA ia = raiz.AddComponent<MunecoNieveIA>();
        ia.modelo = m;
        return raiz;
    }

    // ---------- Regalo coleccionable ----------
    static GameObject CrearRegalo()
    {
        GameObject raiz = new GameObject("Regalo");
        SphereCollider sc = raiz.AddComponent<SphereCollider>();
        sc.isTrigger = true;
        sc.radius = 0.9f;
        Prim(PrimitiveType.Cube, "Caja", raiz.transform, Vector3.zero, Vector3.one * 0.7f, mRegaloRojo);
        Prim(PrimitiveType.Cube, "CintaA", raiz.transform, Vector3.zero, new Vector3(0.72f, 0.72f, 0.14f), mDorado);
        Prim(PrimitiveType.Cube, "CintaB", raiz.transform, Vector3.zero, new Vector3(0.14f, 0.72f, 0.72f), mDorado);
        Prim(PrimitiveType.Sphere, "MonoIzq", raiz.transform, new Vector3(-0.1f, 0.42f, 0f), new Vector3(0.22f, 0.14f, 0.22f), mDorado);
        Prim(PrimitiveType.Sphere, "MonoDer", raiz.transform, new Vector3(0.1f, 0.42f, 0f), new Vector3(0.22f, 0.14f, 0.22f), mDorado);
        raiz.AddComponent<Regalo>();
        return raiz;
    }

    // ---------- Checkpoint: dos faroles con una guirnalda ----------
    static GameObject CrearCheckpoint()
    {
        GameObject raiz = new GameObject("Checkpoint");
        BoxCollider bc = raiz.AddComponent<BoxCollider>();
        bc.isTrigger = true;
        bc.size = new Vector3(8f, 3f, 1.5f);
        bc.center = new Vector3(0f, 1.5f, 0f);

        Transform reaparicion = Vacio("Reaparicion", raiz.transform, Vector3.zero).transform;
        Prim(PrimitiveType.Cylinder, "PosteIzq", raiz.transform, new Vector3(-3.6f, 1.2f, 0f), new Vector3(0.18f, 1.2f, 0.18f), mMetalOscuro);
        Prim(PrimitiveType.Cylinder, "PosteDer", raiz.transform, new Vector3(3.6f, 1.2f, 0f), new Vector3(0.18f, 1.2f, 0.18f), mMetalOscuro);
        GameObject farolIzq = Prim(PrimitiveType.Sphere, "FarolIzq", raiz.transform, new Vector3(-3.6f, 2.6f, 0f), Vector3.one * 0.55f, mFarol);
        GameObject farolDer = Prim(PrimitiveType.Sphere, "FarolDer", raiz.transform, new Vector3(3.6f, 2.6f, 0f), Vector3.one * 0.55f, mFarol);
        Guirnalda("Guirnalda", raiz.transform, new Vector3(-3.4f, 2.6f, 0f), new Vector3(3.4f, 2.6f, 0f), 9, 0.5f);
        Light luz = PuntoDeLuz("Luz", raiz.transform, new Vector3(0f, 3f, 0f), new Color(0.45f, 0.2f, 0.8f), 2f, 9f);

        Checkpoint cp = raiz.AddComponent<Checkpoint>();
        cp.puntoReaparicion = reaparicion;
        cp.faroles = new[] { farolIzq.GetComponent<Renderer>(), farolDer.GetComponent<Renderer>() };
        cp.luz = luz;
        return raiz;
    }

    // ---------- Caja de regalo gigante que va y viene (empuja) ----------
    static GameObject CrearCajaMovil()
    {
        GameObject raiz = new GameObject("CajaMovil");
        Rigidbody rb = raiz.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        BoxCollider bc = raiz.AddComponent<BoxCollider>();
        bc.isTrigger = true;
        bc.size = Vector3.one * 2.3f;
        bc.center = new Vector3(0f, 1.15f, 0f);

        Prim(PrimitiveType.Cube, "Caja", raiz.transform, new Vector3(0f, 1.1f, 0f), Vector3.one * 2.2f, mRegaloMorado);
        Prim(PrimitiveType.Cube, "CintaA", raiz.transform, new Vector3(0f, 1.1f, 0f), new Vector3(2.24f, 2.24f, 0.35f), mDorado);
        Prim(PrimitiveType.Cube, "CintaB", raiz.transform, new Vector3(0f, 1.1f, 0f), new Vector3(0.35f, 2.24f, 2.24f), mDorado);
        Prim(PrimitiveType.Sphere, "MonoIzq", raiz.transform, new Vector3(-0.3f, 2.35f, 0f), new Vector3(0.6f, 0.35f, 0.6f), mDorado);
        Prim(PrimitiveType.Sphere, "MonoDer", raiz.transform, new Vector3(0.3f, 2.35f, 0f), new Vector3(0.6f, 0.35f, 0.6f), mDorado);

        ObstaculoMovil om = raiz.AddComponent<ObstaculoMovil>();
        om.modo = ModoMovimiento.IdaVuelta;
        om.desplazamiento = new Vector3(4.5f, 0f, 0f);
        Trampa t = raiz.AddComponent<Trampa>();
        t.tipo = TipoTrampa.Empujar;
        t.fuerzaEmpuje = 11f;
        t.fuerzaVertical = 5f;
        return raiz;
    }

    // ---------- Martillo de la fábrica (quita vida) ----------
    static GameObject CrearMartillo()
    {
        GameObject raiz = new GameObject("Martillo");
        Rigidbody rb = raiz.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        BoxCollider bc = raiz.AddComponent<BoxCollider>();
        bc.isTrigger = true;
        bc.size = new Vector3(3.2f, 1f, 2.5f);

        Prim(PrimitiveType.Cube, "Cabeza", raiz.transform, Vector3.zero, new Vector3(3.8f, 1f, 3f), mMetalOscuro);
        Prim(PrimitiveType.Cube, "Franja", raiz.transform, new Vector3(0f, -0.42f, 0f), new Vector3(3.86f, 0.18f, 3.06f), mPeligro);
        Prim(PrimitiveType.Cylinder, "Mango", raiz.transform, new Vector3(0f, 3.5f, 0f), new Vector3(0.5f, 3f, 0.5f), mMetal);

        ObstaculoMovil om = raiz.AddComponent<ObstaculoMovil>();
        om.modo = ModoMovimiento.Golpe;
        om.desplazamiento = new Vector3(0f, -4.4f, 0f);
        om.tiempoArriba = 1.8f;
        om.tiempoBajada = 0.2f;
        om.tiempoAbajo = 0.4f;
        om.tiempoSubida = 0.6f;
        Trampa t = raiz.AddComponent<Trampa>();
        t.tipo = TipoTrampa.Danio;
        return raiz;
    }

    // ---------- Bastón de caramelo giratorio (empuja) ----------
    static GameObject CrearBarredora()
    {
        GameObject raiz = new GameObject("Barredora");
        Rigidbody rb = raiz.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        raiz.AddComponent<ObstaculoGiratorio>();

        GameObject poste = Prim(PrimitiveType.Cylinder, "Poste", raiz.transform, new Vector3(0f, 0.6f, 0f), new Vector3(1.2f, 0.6f, 1.2f), mCaramelo, true);
        ColliderDeMalla(poste);
        Prim(PrimitiveType.Sphere, "Tope", raiz.transform, new Vector3(0f, 1.25f, 0f), Vector3.one * 0.9f, mBlanco);

        GameObject brazo = Prim(PrimitiveType.Cylinder, "Brazo", raiz.transform, new Vector3(0f, 0.75f, 0f), new Vector3(0.5f, 6f, 0.5f), mCaramelo, true, new Vector3(0f, 0f, 90f));
        brazo.GetComponent<Collider>().isTrigger = true;
        Trampa t = brazo.AddComponent<Trampa>();
        t.tipo = TipoTrampa.Empujar;
        t.fuerzaEmpuje = 13f;
        t.fuerzaVertical = 6f;
        Prim(PrimitiveType.Sphere, "PuntaA", raiz.transform, new Vector3(6f, 0.75f, 0f), Vector3.one * 0.65f, mRojo);
        Prim(PrimitiveType.Sphere, "PuntaB", raiz.transform, new Vector3(-6f, 0.75f, 0f), Vector3.one * 0.65f, mRojo);
        return raiz;
    }

    // ---------- Galleta de jengibre que se cae ----------
    static GameObject CrearGalleta()
    {
        GameObject raiz = new GameObject("Galleta");
        Rigidbody rb = raiz.AddComponent<Rigidbody>();
        rb.isKinematic = true;

        GameObject disco = Prim(PrimitiveType.Cylinder, "Disco", raiz.transform, new Vector3(0f, -0.2f, 0f), new Vector3(3f, 0.2f, 3f), mGalleta, true);
        ColliderDeMalla(disco);
        Prim(PrimitiveType.Cylinder, "Glaseado", raiz.transform, new Vector3(0f, 0.005f, 0f), new Vector3(2.6f, 0.01f, 2.6f), mBlanco);
        Prim(PrimitiveType.Cylinder, "Centro", raiz.transform, new Vector3(0f, 0.01f, 0f), new Vector3(2.4f, 0.012f, 2.4f), mGalleta);
        Vector2[] chispas = { new Vector2(0.6f, 0.3f), new Vector2(-0.5f, 0.6f), new Vector2(-0.3f, -0.6f), new Vector2(0.4f, -0.5f), new Vector2(0f, 0f), new Vector2(-0.8f, -0.1f) };
        foreach (Vector2 c in chispas)
            Prim(PrimitiveType.Sphere, "Chispa", raiz.transform, new Vector3(c.x, 0.03f, c.y), new Vector3(0.25f, 0.1f, 0.25f), mChispa);

        raiz.AddComponent<PlataformaQueCae>();
        return raiz;
    }

    // ---------- Bola de nieve gigante (quita vida) ----------
    static GameObject CrearBolaNieve()
    {
        GameObject raiz = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        raiz.name = "BolaNieve";
        raiz.transform.localScale = Vector3.one * 2.2f;
        raiz.GetComponent<Renderer>().sharedMaterial = mNieve;
        Rigidbody rb = raiz.AddComponent<Rigidbody>();
        rb.mass = 30f;
        rb.angularDamping = 0.05f;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        raiz.AddComponent<BolaNieve>();

        GameObject peligro = Vacio("Peligro", raiz.transform, Vector3.zero);
        SphereCollider sc = peligro.AddComponent<SphereCollider>();
        sc.isTrigger = true;
        sc.radius = 0.56f;
        Trampa t = peligro.AddComponent<Trampa>();
        t.tipo = TipoTrampa.Danio;
        return raiz;
    }

    // ---------- Árboles ----------
    static GameObject CrearArbolPino()
    {
        GameObject raiz = new GameObject("ArbolPino");
        Prim(PrimitiveType.Cylinder, "Tronco", raiz.transform, new Vector3(0f, 0.8f, 0f), new Vector3(0.5f, 0.8f, 0.5f), mTronco, true);
        Cono("Copa1", raiz.transform, new Vector3(0f, 1.1f, 0f), new Vector3(3f, 1.9f, 3f), mPinoOscuro);
        Cono("Copa2", raiz.transform, new Vector3(0f, 2.2f, 0f), new Vector3(2.3f, 1.7f, 2.3f), mPinoOscuro);
        Cono("Copa3", raiz.transform, new Vector3(0f, 3.2f, 0f), new Vector3(1.5f, 1.5f, 1.5f), mPinoOscuro);
        Cono("Nieve", raiz.transform, new Vector3(0f, 4.1f, 0f), new Vector3(0.6f, 0.6f, 0.6f), mNieve);
        return raiz;
    }

    static GameObject CrearArbolMuerto()
    {
        GameObject raiz = new GameObject("ArbolMuerto");
        Prim(PrimitiveType.Cylinder, "Tronco", raiz.transform, new Vector3(0f, 2.2f, 0f), new Vector3(0.45f, 2.2f, 0.45f), mTroncoMuerto, true);
        Prim(PrimitiveType.Cylinder, "Rama1", raiz.transform, new Vector3(0.45f, 3f, 0f), new Vector3(0.14f, 0.9f, 0.14f), mTroncoMuerto, false, new Vector3(0f, 0f, -45f));
        Prim(PrimitiveType.Cylinder, "Rama2", raiz.transform, new Vector3(-0.4f, 2.4f, 0f), new Vector3(0.14f, 0.8f, 0.14f), mTroncoMuerto, false, new Vector3(0f, 0f, 50f));
        Prim(PrimitiveType.Cylinder, "Rama3", raiz.transform, new Vector3(0f, 3.6f, 0.35f), new Vector3(0.12f, 0.7f, 0.12f), mTroncoMuerto, false, new Vector3(40f, 0f, 0f));
        Prim(PrimitiveType.Cylinder, "Rama4", raiz.transform, new Vector3(0.2f, 4.1f, -0.2f), new Vector3(0.1f, 0.6f, 0.1f), mTroncoMuerto, false, new Vector3(-30f, 0f, -25f));
        return raiz;
    }
}
