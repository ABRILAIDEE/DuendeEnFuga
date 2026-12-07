using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Interfaz (Canvas): HUD, pausa, pantalla final y el menú de inicio con su escenario.
public static partial class ConstructorJuego
{
    static readonly Color Dorado = new Color(1f, 0.82f, 0.3f);
    static readonly Color Lavanda = new Color(0.78f, 0.65f, 1f);
    static readonly Color Crema = new Color(1f, 0.96f, 0.88f);
    static readonly Color FondoVentana = new Color(0.09f, 0.05f, 0.15f, 0.96f);

    static Font fuente;
    static Sprite spUI;

    static void CargarRecursosUI()
    {
        fuente = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        spUI = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
    }

    // ---------- Utilidades ----------
    static GameObject CrearCanvas(string nombre)
    {
        GameObject go = new GameObject(nombre);
        go.layer = LayerMask.NameToLayer("UI");
        Canvas c = go.AddComponent<Canvas>();
        c.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler cs = go.AddComponent<CanvasScaler>();
        cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        cs.referenceResolution = new Vector2(1920f, 1080f);
        cs.matchWidthOrHeight = 0.5f;
        go.AddComponent<GraphicRaycaster>();
        return go;
    }

    static void CrearEventSystem()
    {
        GameObject es = new GameObject("EventSystem");
        es.AddComponent<EventSystem>();
        es.AddComponent<InputSystemUIInputModule>();
    }

    static RectTransform Caja(string nombre, Transform padre, Vector2 ancla, Vector2 pos, Vector2 tamaño)
    {
        GameObject go = new GameObject(nombre, typeof(RectTransform));
        go.layer = LayerMask.NameToLayer("UI");
        go.transform.SetParent(padre, false);
        RectTransform rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = ancla;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = tamaño;
        return rt;
    }

    static Text Texto(Transform padre, string nombre, string contenido, int tamaño, Color color, Vector2 ancla, Vector2 pos,
                      Vector2 caja, TextAnchor alineacion = TextAnchor.MiddleCenter)
    {
        RectTransform rt = Caja(nombre, padre, ancla, pos, caja);
        Text t = rt.gameObject.AddComponent<Text>();
        t.font = fuente;
        t.text = contenido;
        t.fontSize = tamaño;
        t.fontStyle = FontStyle.Bold;
        t.color = color;
        t.alignment = alineacion;
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        t.raycastTarget = false;
        Outline o = rt.gameObject.AddComponent<Outline>();
        o.effectColor = new Color(0.05f, 0f, 0.1f, 0.9f);
        o.effectDistance = new Vector2(3f, -3f);
        return t;
    }

    static Image Imagen(Transform padre, string nombre, Sprite sp, Color color, Vector2 ancla, Vector2 pos, Vector2 tamaño)
    {
        RectTransform rt = Caja(nombre, padre, ancla, pos, tamaño);
        Image img = rt.gameObject.AddComponent<Image>();
        img.sprite = sp;
        img.color = color;
        img.raycastTarget = false;
        if (sp == spUI) img.type = Image.Type.Sliced;
        return img;
    }

    static Image PanelCompleto(Transform padre, string nombre, Color color)
    {
        RectTransform rt = Caja(nombre, padre, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        Image img = rt.gameObject.AddComponent<Image>();
        img.color = color;
        img.raycastTarget = true; // bloquea clics al juego
        return img;
    }

    static Button Boton(Transform padre, string nombre, string texto, Vector2 pos, Vector2 tamaño, int tamañoTexto = 42)
    {
        Image img = Imagen(padre, nombre, spUI, Color.white, new Vector2(0.5f, 0.5f), pos, tamaño);
        img.raycastTarget = true;
        Button b = img.gameObject.AddComponent<Button>();
        b.targetGraphic = img;
        ColorBlock cb = b.colors;
        cb.normalColor = new Color(0.38f, 0.16f, 0.6f);
        cb.highlightedColor = new Color(0.95f, 0.58f, 0.15f);
        cb.selectedColor = new Color(0.95f, 0.58f, 0.15f);
        cb.pressedColor = new Color(0.7f, 0.38f, 0.1f);
        cb.disabledColor = new Color(0.22f, 0.18f, 0.28f);
        cb.fadeDuration = 0.08f;
        b.colors = cb;
        img.gameObject.AddComponent<SeleccionarAlPasar>();
        Texto(img.transform, "Texto", texto, tamañoTexto, Crema, new Vector2(0.5f, 0.5f), Vector2.zero, tamaño);
        return b;
    }

    // =====================================================================
    // HUD + pausa + pantalla final (escena Nivel)
    // =====================================================================
    static void CrearInterfazNivel()
    {
        CargarRecursosUI();
        GameObject canvas = CrearCanvas("Interfaz");
        Transform c = canvas.transform;

        // Vidas
        Image[] corazones = new Image[3];
        for (int i = 0; i < 3; i++)
            corazones[i] = Imagen(c, "Corazon" + (i + 1), spCorazon, new Color(1f, 0.25f, 0.35f), new Vector2(0f, 1f), new Vector2(75f + i * 85f, -70f), new Vector2(72f, 72f));

        // Tiempo
        Texto(c, "EtiquetaTiempo", "MEDIANOCHE EN", 28, Lavanda, new Vector2(0.5f, 1f), new Vector2(0f, -38f), new Vector2(600f, 40f));
        Text tiempo = Texto(c, "TextoTiempo", "03:00", 72, Crema, new Vector2(0.5f, 1f), new Vector2(0f, -95f), new Vector2(400f, 90f));

        // Regalos
        Texto(c, "EtiquetaRegalos", "REGALOS", 28, Lavanda, new Vector2(1f, 1f), new Vector2(-180f, -38f), new Vector2(320f, 40f));
        Text regalos = Texto(c, "TextoRegalos", "0 / 14", 60, Dorado, new Vector2(1f, 1f), new Vector2(-180f, -95f), new Vector2(320f, 80f));

        // Centro
        Text cuenta = Texto(c, "TextoCuenta", "3", 220, Dorado, new Vector2(0.5f, 0.5f), new Vector2(0f, 40f), new Vector2(600f, 300f));
        Text aviso = Texto(c, "TextoAviso", "", 54, Dorado, new Vector2(0.5f, 0.5f), new Vector2(0f, 250f), new Vector2(1700f, 90f));
        Texto(c, "Ayuda", "WASD: MOVER   ·   MOUSE: GIRAR CÁMARA   ·   ESPACIO: SALTAR   ·   ESC: PAUSA", 22, new Color(1f, 1f, 1f, 0.6f),
              new Vector2(0.5f, 0f), new Vector2(0f, 32f), new Vector2(1600f, 40f));

        HUD hud = canvas.AddComponent<HUD>();
        hud.corazones = corazones;
        hud.textoTiempo = tiempo;
        hud.textoRegalos = regalos;
        hud.textoCuenta = cuenta;
        hud.textoAviso = aviso;

        // Pausa
        Image fondoPausa = PanelCompleto(c, "PanelPausa", new Color(0f, 0f, 0f, 0.6f));
        Image ventanaPausa = Imagen(fondoPausa.transform, "Ventana", spUI, FondoVentana, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(700f, 580f));
        Texto(ventanaPausa.transform, "Titulo", "PAUSA", 96, Dorado, new Vector2(0.5f, 0.5f), new Vector2(0f, 190f), new Vector2(600f, 120f));
        Button reanudar = Boton(ventanaPausa.transform, "BotonReanudar", "REANUDAR", new Vector2(0f, 60f), new Vector2(460f, 90f));
        Button reiniciar = Boton(ventanaPausa.transform, "BotonReiniciar", "REINICIAR", new Vector2(0f, -50f), new Vector2(460f, 90f));
        Button menu = Boton(ventanaPausa.transform, "BotonMenu", "MENÚ", new Vector2(0f, -160f), new Vector2(460f, 90f));
        MenuPausa mp = canvas.AddComponent<MenuPausa>();
        mp.panel = fondoPausa.gameObject;
        mp.botonReanudar = reanudar;
        mp.botonReiniciar = reiniciar;
        mp.botonMenu = menu;

        // Pantalla final (victoria / game over)
        Image fondoFinal = PanelCompleto(c, "PanelFinal", new Color(0f, 0f, 0f, 0.7f));
        Image ventanaFinal = Imagen(fondoFinal.transform, "Ventana", spUI, FondoVentana, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(960f, 800f));
        Text titulo = Texto(ventanaFinal.transform, "Titulo", "¡VICTORIA!", 110, Dorado, new Vector2(0.5f, 0.5f), new Vector2(0f, 300f), new Vector2(900f, 140f));
        Text motivo = Texto(ventanaFinal.transform, "Motivo", "", 42, Lavanda, new Vector2(0.5f, 0.5f), new Vector2(0f, 205f), new Vector2(900f, 60f));
        Text detalle = Texto(ventanaFinal.transform, "Detalle", "", 36, Crema, new Vector2(0.5f, 0.5f), new Vector2(0f, 10f), new Vector2(850f, 300f));
        Button reintentar = Boton(ventanaFinal.transform, "BotonReintentar", "REINTENTAR", new Vector2(-300f, -300f), new Vector2(280f, 95f), 36);
        Button siguiente = Boton(ventanaFinal.transform, "BotonSiguiente", "SIGUIENTE NIVEL", new Vector2(0f, -300f), new Vector2(280f, 95f), 30);
        Button menuFinal = Boton(ventanaFinal.transform, "BotonMenu", "MENÚ", new Vector2(300f, -300f), new Vector2(280f, 95f), 36);
        PantallaFinal pf = canvas.AddComponent<PantallaFinal>();
        pf.panel = fondoFinal.gameObject;
        pf.textoTitulo = titulo;
        pf.textoMotivo = motivo;
        pf.textoDetalle = detalle;
        pf.botonReintentar = reintentar;
        pf.botonMenu = menuFinal;
        pf.botonSiguiente = siguiente;

        CrearEventSystem();
    }

    // =====================================================================
    // Menú de inicio: escenario navideño con cámara que gira + botones
    // =====================================================================
    static void ConstruirMenu()
    {
        CargarRecursosUI();
        Scene escena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        coloresRegalo = new[] { mRegaloRojo, mRegaloMorado, mRegaloVerde, mRegaloAzul };

        Transform ambiente = new GameObject("Ambiente").transform;
        Ambiente(ambiente, 0.02f);

        Transform escenario = new GameObject("Escenario").transform;
        Prim(PrimitiveType.Cylinder, "Suelo", escenario, new Vector3(0f, -0.25f, 0f), new Vector3(60f, 0.25f, 60f), mNieve);
        ArbolDeLaLuz(escenario, new Vector3(0f, 0f, 5f), true, out _, out Renderer estrella, out _);
        estrella.sharedMaterial = mEstrella;

        // Los dos duendes (Pino y Canela), quietos en el menú
        PersonajeMenu[] duendes = new PersonajeMenu[2];
        Vector3[] posDuendes = { new Vector3(-6.2f, 0f, 1.5f), new Vector3(-4.2f, 0f, 0.6f) };
        for (int i = 0; i < 2; i++)
        {
            GameObject d = Poner(pfPino, escenario, posDuendes[i], 165f);
            d.name = i == 0 ? "Pino" : "Canela";
            d.GetComponent<AparienciaJugador>().indiceForzado = i;
            d.GetComponent<JugadorMovimiento>().enabled = false;
            d.GetComponent<VidaJugador>().enabled = false;
            d.GetComponent<CharacterController>().enabled = false;
            duendes[i] = d.AddComponent<PersonajeMenu>();
        }

        GameObject escarcha = Poner(pfEscarcha, escenario, new Vector3(5.8f, 0f, 3.5f), -140f);
        escarcha.GetComponent<MunecoNieveIA>().enabled = false;
        escarcha.GetComponent<UnityEngine.AI.NavMeshAgent>().enabled = false;

        Transform regalos = Vacio("Regalos", escenario, Vector3.zero).transform;
        Vector3[] posRegalos = { new Vector3(-1.2f, 0.45f, 2.6f), new Vector3(1.4f, 0.45f, 2.4f), new Vector3(0.2f, 0.45f, 2.1f), new Vector3(-2.4f, 0.45f, 4.2f) };
        foreach (Vector3 p in posRegalos) PonerRegalo(regalos, p);

        Random.InitState(3);
        for (int i = 0; i < 26; i++)
        {
            float a = i / 26f * Mathf.PI * 2f + Random.Range(-0.1f, 0.1f);
            float radio = Random.Range(11f, 19f);
            Vector3 p = new Vector3(Mathf.Cos(a) * radio, 0f, 5f + Mathf.Sin(a) * radio);
            Poner(i % 3 == 0 ? pfArbolMuerto : pfPino3D, escenario, p, Random.Range(0f, 360f)).transform.localScale = Vector3.one * Random.Range(1f, 1.6f);
        }
        Guirnalda("Guirnalda1", escenario, new Vector3(-7f, 0.2f, -1f), new Vector3(7f, 0.2f, -1f), 16, 0f);
        PuntoDeLuz("LuzMorada", escenario, new Vector3(-5f, 5f, 0f), new Color(0.6f, 0.3f, 1f), 6f, 18f);
        PuntoDeLuz("LuzAzul", escenario, new Vector3(6f, 5f, 2f), new Color(0.3f, 0.5f, 1f), 6f, 18f);

        // Cámara que gira lentamente alrededor del árbol
        GameObject pivote = Vacio("PivoteCamara", null, new Vector3(0f, 0f, 5f));
        Rotador rotador = pivote.AddComponent<Rotador>();
        rotador.velocidad = new Vector3(0f, 6f, 0f);
        Camera cam = CrearCamara(pivote.transform, new Vector3(0f, 3.4f, -13f));
        cam.transform.LookAt(new Vector3(0f, 3.2f, 5f));
        Nevada(pivote.transform, new Vector3(0f, 14f, 0f), 40f);
        LucesFlotantes(pivote.transform, 30f);

        GameObject sistemas = new GameObject("Audio");
        AudioJuego audio = sistemas.AddComponent<AudioJuego>();
        audio.musicaIntensa = false;
        audio.tempo = 128f;

        // ---------- Interfaz del menú ----------
        GameObject canvas = CrearCanvas("InterfazMenu");
        Transform c = canvas.transform;
        Texto(c, "Titulo", "DUENDE EN FUGA", 150, Dorado, new Vector2(0.5f, 1f), new Vector2(0f, -150f), new Vector2(1700f, 190f));
        Texto(c, "Subtitulo", "EL TALLER MALDITO", 56, Lavanda, new Vector2(0.5f, 1f), new Vector2(0f, -265f), new Vector2(1200f, 70f));
        Texto(c, "Pie", "Mini Game Jam · Una Navidad diferente", 24, new Color(1f, 1f, 1f, 0.6f), new Vector2(0.5f, 0f), new Vector2(0f, 30f), new Vector2(1200f, 40f));

        RectTransform principal = Caja("PanelPrincipal", c, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1920f, 1080f));
        Button jugar = Boton(principal, "BotonJugar", "JUGAR", new Vector2(0f, -70f), new Vector2(480f, 100f), 52);
        Button controles = Boton(principal, "BotonControles", "CÓMO JUGAR", new Vector2(0f, -185f), new Vector2(480f, 100f), 44);
        Button salir = Boton(principal, "BotonSalir", "SALIR", new Vector2(0f, -300f), new Vector2(480f, 100f), 44);
        Text record = Texto(principal, "Record", "", 32, Dorado, new Vector2(0.5f, 0.5f), new Vector2(0f, -395f), new Vector2(800f, 50f));

        Image panelControles = PanelCompleto(c, "PanelControles", new Color(0f, 0f, 0f, 0.55f));
        Image ventana = Imagen(panelControles.transform, "Ventana", spUI, FondoVentana, new Vector2(0.5f, 0.5f), new Vector2(0f, -30f), new Vector2(1200f, 800f));
        Texto(ventana.transform, "Titulo", "CÓMO JUGAR", 72, Dorado, new Vector2(0.5f, 0.5f), new Vector2(0f, 320f), new Vector2(1100f, 90f));
        Texto(ventana.transform, "Historia",
            "Una maldición congeló el taller de Santa y despertó a Escarcha,\n" +
            "un muñeco de nieve malvado. Ayuda a Pino o a Canela a llevar el último regalo\n" +
            "al Árbol de la Luz antes de medianoche.",
            30, Lavanda, new Vector2(0.5f, 0.5f), new Vector2(0f, 200f), new Vector2(1100f, 130f));
        Texto(ventana.transform, "Controles",
            "W A S D  /  FLECHAS  ......  Mover\n" +
            "MOUSE  ......  Girar la cámara\n" +
            "ESPACIO  ......  Saltar\n" +
            "ESC  ......  Pausa\n\n" +
            "• Tienes 3 vidas y 3 minutos.\n" +
            "• Los faroles son puntos de control.\n" +
            "• Junta los 14 regalos para ganar más puntos.\n" +
            "• En el hielo resbalas y las galletas se caen.",
            30, Crema, new Vector2(0.5f, 0.5f), new Vector2(0f, -60f), new Vector2(1000f, 340f), TextAnchor.MiddleLeft);
        Button volver = Boton(ventana.transform, "BotonVolver", "VOLVER", new Vector2(0f, -320f), new Vector2(400f, 90f));

        // ELIGE TU DUENDE
        RectTransform seleccion = Caja("PanelSeleccion", c, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1920f, 1080f));
        // La ventana va a la derecha para que se vean los duendes (que están a la izquierda)
        Image franja = Imagen(seleccion, "Franja", spUI, new Color(0.05f, 0.02f, 0.1f, 0.88f), new Vector2(0.5f, 0.5f), new Vector2(430f, -150f), new Vector2(900f, 540f));
        Texto(franja.transform, "Titulo", "ELIGE TU DUENDE", 64, Dorado, new Vector2(0.5f, 0.5f), new Vector2(0f, 200f), new Vector2(860f, 80f));
        Button bPino = Boton(franja.transform, "BotonPino", "PINO", new Vector2(-210f, 85f), new Vector2(370f, 100f), 52);
        Button bCanela = Boton(franja.transform, "BotonCanela", "CANELA", new Vector2(210f, 85f), new Vector2(370f, 100f), 52);
        Text descripcion = Texto(franja.transform, "Descripcion", "", 30, Crema, new Vector2(0.5f, 0.5f), new Vector2(0f, -45f), new Vector2(800f, 110f));
        descripcion.horizontalOverflow = HorizontalWrapMode.Wrap;
        Button volverSeleccion = Boton(franja.transform, "BotonVolver", "VOLVER", new Vector2(0f, -190f), new Vector2(320f, 80f), 36);

        // ELIGE NIVEL
        RectTransform niveles = Caja("PanelNiveles", c, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1920f, 1080f));
        Image ventanaNiveles = Imagen(niveles, "Ventana", spUI, new Color(0.05f, 0.02f, 0.1f, 0.88f), new Vector2(0.5f, 0.5f), new Vector2(0f, -170f), new Vector2(1180f, 520f));
        Texto(ventanaNiveles.transform, "Titulo", "ELIGE NIVEL", 64, Dorado, new Vector2(0.5f, 0.5f), new Vector2(0f, 190f), new Vector2(1100f, 80f));
        Button bNivel1 = Boton(ventanaNiveles.transform, "BotonNivel1", "NIVEL 1", new Vector2(0f, 70f), new Vector2(1050f, 100f), 40);
        Button bNivel2 = Boton(ventanaNiveles.transform, "BotonNivel2", "NIVEL 2", new Vector2(0f, -50f), new Vector2(1050f, 100f), 40);
        Button volverNiveles = Boton(ventanaNiveles.transform, "BotonVolver", "VOLVER", new Vector2(0f, -180f), new Vector2(320f, 80f), 36);

        MenuInicio mi = canvas.AddComponent<MenuInicio>();
        mi.panelNiveles = niveles.gameObject;
        mi.botonesNivel = new[] { bNivel1, bNivel2 };
        mi.botonVolverNiveles = volverNiveles;
        mi.panelSeleccion = seleccion.gameObject;
        mi.botonesPersonaje = new[] { bPino, bCanela };
        mi.botonVolverSeleccion = volverSeleccion;
        mi.personajes = duendes;
        mi.descripciones = new[]
        {
            "Pino: el duende más veloz del taller. Nunca deja un regalo atrás.",
            "Canela: la repostera estrella del taller. Valiente y muy saltarina."
        };
        mi.textoDescripcion = descripcion;
        mi.pivoteCamara = pivote.transform;
        mi.rotadorCamara = rotador;
        mi.panelPrincipal = principal.gameObject;
        mi.panelControles = panelControles.gameObject;
        mi.botonJugar = jugar;
        mi.botonControles = controles;
        mi.botonSalir = salir;
        mi.botonVolver = volver;
        mi.textoRecord = record;

        CrearEventSystem();
        EditorSceneManager.SaveScene(escena, EscenaMenu);
    }
}
