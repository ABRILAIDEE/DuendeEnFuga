using System.Collections.Generic;
using UnityEngine;

// Genera por código todos los sonidos y la música del juego (sin archivos de audio externos).
// Cada sonido es una lista de muestras (números entre -1 y 1) que se convierte en un AudioClip.
public static class Sintetizador
{
    public const int Frecuencia = 44100;

    public enum Onda { Seno, Triangulo, Ruido }

    static float Nota(int midi) => 440f * Mathf.Pow(2f, (midi - 69) / 12f);

    static float Muestra(Onda onda, float fase)
    {
        float f = fase - Mathf.Floor(fase);
        switch (onda)
        {
            case Onda.Triangulo: return 1f - 4f * Mathf.Abs(f - 0.5f);
            case Onda.Ruido: return Azar();
            default: return Mathf.Sin(2f * Mathf.PI * f);
        }
    }

    // Agrega un tono a "datos" desde el segundo "inicio". La frecuencia puede deslizarse de f0 a f1.
    // "caida" > 0: se apaga poco a poco (campana). "suave" > 0: filtra los agudos (sonido más redondo).
    static void Tono(float[] datos, float inicio, float duracion, float f0, float f1, Onda onda, float volumen,
                     float ataque = 0.005f, float caida = 0f, float suave = 0f)
    {
        int desde = Mathf.Max(0, (int)(inicio * Frecuencia));
        int n = (int)(duracion * Frecuencia);
        float fase = 0f, filtrado = 0f;
        for (int i = 0; i < n && desde + i < datos.Length; i++)
        {
            float t = i / (float)Frecuencia;
            float k = i / (float)n;
            fase += Mathf.Lerp(f0, f1, k) / Frecuencia;
            float env = Mathf.Min(1f, t / ataque) * (caida > 0f ? Mathf.Exp(-t / caida) : 1f) * Mathf.Min(1f, (1f - k) * 12f);
            float s = Muestra(onda, fase);
            if (suave > 0f) { filtrado += (s - filtrado) * (1f - suave); s = filtrado; }
            datos[desde + i] += s * volumen * env;
        }
    }

    // Campana suave: fundamental + armónicos que se apagan rápido
    static void Campana(float[] datos, float inicio, float freq, float volumen, float duracion = 1.2f)
    {
        Tono(datos, inicio, duracion, freq, freq, Onda.Seno, volumen, 0.003f, 0.45f);
        Tono(datos, inicio, duracion * 0.5f, freq * 2f, freq * 2f, Onda.Seno, volumen * 0.25f, 0.003f, 0.12f);
        Tono(datos, inicio, duracion * 0.3f, freq * 4.01f, freq * 4.01f, Onda.Seno, volumen * 0.06f, 0.002f, 0.05f);
    }

    // Colchón de cuerdas: dos senos casi iguales (suena cálido) que entran despacio
    static void Colchon(float[] datos, float inicio, float duracion, float freq, float volumen)
    {
        Tono(datos, inicio, duracion, freq, freq, Onda.Seno, volumen, duracion * 0.35f);
        Tono(datos, inicio, duracion, freq * 1.004f, freq * 1.004f, Onda.Seno, volumen * 0.8f, duracion * 0.35f);
    }

    // Eco: da sensación de espacio (un bosque nevado)
    static void Eco(float[] datos, float retardo, float retroalimentacion)
    {
        int r = (int)(retardo * Frecuencia);
        for (int i = r; i < datos.Length; i++) datos[i] += datos[i - r] * retroalimentacion;
    }

    // Números al azar para el ruido (cascabeles, platillos). Uno por hilo, para poder generar en segundo plano.
    [System.ThreadStatic] static System.Random azar;
    static float Azar()
    {
        if (azar == null) azar = new System.Random(System.Threading.Thread.CurrentThread.ManagedThreadId * 7919);
        return (float)(azar.NextDouble() * 2.0 - 1.0);
    }

    // Baja el volumen si algo se pasa de 0.9 (para que no se escuche saturado)
    static void Normalizar(float[] datos)
    {
        float max = 0f;
        foreach (float d in datos) max = Mathf.Max(max, Mathf.Abs(d));
        if (max > 0.9f) for (int i = 0; i < datos.Length; i++) datos[i] *= 0.9f / max;
    }

    public static AudioClip Crear(string nombre, float[] datos)
    {
        Normalizar(datos);
        AudioClip clip = AudioClip.Create(nombre, datos.Length, 1, Frecuencia, false);
        clip.SetData(datos, 0);
        return clip;
    }

    static float[] Vacio(float segundos) => new float[(int)(segundos * Frecuencia)];

    // ---------- Efectos ----------
    public static Dictionary<Sfx, AudioClip> CrearEfectos()
    {
        var efectos = new Dictionary<Sfx, AudioClip>();
        float[] d;

        // Salto: un "boing" corto y redondo
        d = Vacio(0.22f);
        Tono(d, 0, 0.2f, 330f, 620f, Onda.Seno, 0.45f, 0.004f, 0.08f);
        Tono(d, 0, 0.12f, 660f, 1240f, Onda.Triangulo, 0.08f, 0.004f, 0.04f, 0.6f);
        efectos[Sfx.Salto] = Crear("Salto", d);

        d = Vacio(0.8f);
        int[] arpegio = { 84, 88, 91, 96 };
        for (int i = 0; i < arpegio.Length; i++) Campana(d, i * 0.06f, Nota(arpegio[i]), 0.35f, 0.6f);
        efectos[Sfx.Regalo] = Crear("Regalo", d);

        // Daño: golpe acolchado + un "uh-oh" de dos notas
        d = Vacio(0.45f);
        Tono(d, 0, 0.25f, 190f, 70f, Onda.Seno, 0.6f, 0.002f, 0.07f);
        Tono(d, 0, 0.12f, 0, 0, Onda.Ruido, 0.25f, 0.001f, 0.03f, 0.85f);
        Tono(d, 0.1f, 0.12f, Nota(76), Nota(76), Onda.Seno, 0.22f, 0.01f, 0.1f);
        Tono(d, 0.22f, 0.2f, Nota(72), Nota(71), Onda.Seno, 0.22f, 0.01f, 0.12f);
        efectos[Sfx.Danio] = Crear("Danio", d);

        // Caída al vacío: silbido que baja
        d = Vacio(0.8f);
        Tono(d, 0, 0.75f, 880f, 180f, Onda.Seno, 0.35f, 0.01f, 0.5f);
        efectos[Sfx.Caida] = Crear("Caida", d);

        d = Vacio(1.2f); Campana(d, 0, Nota(79), 0.45f); Campana(d, 0.12f, Nota(86), 0.45f);
        efectos[Sfx.Checkpoint] = Crear("Checkpoint", d);

        d = Vacio(2.4f);
        int[] fanfarria = { 72, 76, 79, 84, 79, 84 };
        float[] tiempos = { 0f, 0.15f, 0.3f, 0.45f, 0.7f, 0.85f };
        for (int i = 0; i < fanfarria.Length; i++) Campana(d, tiempos[i], Nota(fanfarria[i]), 0.4f, 1.4f);
        Colchon(d, 0.85f, 1.5f, Nota(60), 0.12f);
        Colchon(d, 0.85f, 1.5f, Nota(64), 0.1f);
        Colchon(d, 0.85f, 1.5f, Nota(67), 0.1f);
        efectos[Sfx.Victoria] = Crear("Victoria", d);

        d = Vacio(2.4f);
        int[] triste = { 67, 65, 63, 62 };
        for (int i = 0; i < triste.Length; i++) Campana(d, i * 0.4f, Nota(triste[i]), 0.4f, i == 3 ? 1.6f : 0.6f);
        Colchon(d, 1.2f, 1.2f, Nota(50), 0.12f);
        efectos[Sfx.Derrota] = Crear("Derrota", d);

        d = Vacio(0.08f); Tono(d, 0, 0.07f, 1500f, 1100f, Onda.Seno, 0.25f, 0.002f, 0.02f);
        efectos[Sfx.Boton] = Crear("Boton", d);

        d = Vacio(1.4f);
        Colchon(d, 0, 1.4f, 55f, 0.3f);
        Tono(d, 0.1f, 1.1f, 620f, 300f, Onda.Seno, 0.12f, 0.2f);
        efectos[Sfx.Aparicion] = Crear("Aparicion", d);

        d = Vacio(0.3f);
        Tono(d, 0, 0.25f, 0, 0, Onda.Ruido, 0.4f, 0.001f, 0.06f, 0.8f);
        Tono(d, 0, 0.3f, 90f, 40f, Onda.Seno, 0.6f, 0.001f, 0.1f);
        efectos[Sfx.Golpe] = Crear("Golpe", d);

        // Empujón: soplido + rebote
        d = Vacio(0.35f);
        Tono(d, 0, 0.3f, 0, 0, Onda.Ruido, 0.3f, 0.06f, 0.1f, 0.9f);
        Tono(d, 0.02f, 0.2f, 420f, 240f, Onda.Seno, 0.35f, 0.003f, 0.07f);
        efectos[Sfx.Empujon] = Crear("Empujon", d);

        d = Vacio(0.25f); Tono(d, 0, 0.25f, 0, 0, Onda.Ruido, 0.3f, 0.001f, 0.05f, 0.5f);
        efectos[Sfx.Crujido] = Crear("Crujido", d);

        d = Vacio(0.3f); Campana(d, 0, Nota(79), 0.35f, 0.3f);
        efectos[Sfx.Cuenta] = Crear("Cuenta", d);

        d = Vacio(0.8f); Campana(d, 0, Nota(84), 0.4f, 0.8f); Campana(d, 0, Nota(91), 0.25f, 0.8f);
        efectos[Sfx.Corre] = Crear("Corre", d);

        // Rebote en la chimenea: "boing" largo que sube
        d = Vacio(0.45f);
        Tono(d, 0, 0.4f, 180f, 720f, Onda.Seno, 0.45f, 0.004f, 0.18f);
        Tono(d, 0, 0.3f, 0, 0, Onda.Ruido, 0.15f, 0.02f, 0.1f, 0.9f);
        efectos[Sfx.Rebote] = Crear("Rebote", d);

        // Lanzamiento de bola de nieve: soplido corto
        d = Vacio(0.2f);
        Tono(d, 0, 0.18f, 0, 0, Onda.Ruido, 0.25f, 0.01f, 0.05f, 0.7f);
        Tono(d, 0, 0.12f, 500f, 300f, Onda.Seno, 0.15f, 0.003f, 0.04f);
        efectos[Sfx.Lanzar] = Crear("Lanzar", d);

        return efectos;
    }


    // ---------- Batería y percusión ----------
    static void Bombo(float[] d, float t, float vol)
    {
        Tono(d, t, 0.22f, 150f, 45f, Onda.Seno, vol, 0.001f, 0.08f);
    }

    static void Tarola(float[] d, float t, float vol)
    {
        Tono(d, t, 0.18f, 0, 0, Onda.Ruido, vol, 0.001f, 0.05f, 0.35f);
        Tono(d, t, 0.1f, 220f, 180f, Onda.Triangulo, vol * 0.5f, 0.001f, 0.04f);
    }

    // Platillo cerrado / cascabel: ruido agudo muy corto (se le quitan los graves)
    static void Agudo(float[] d, float t, float vol, float caida)
    {
        int desde = (int)(t * Frecuencia);
        int n = (int)(caida * 5f * Frecuencia);
        float grave = 0f;
        for (int i = 0; i < n && desde + i < d.Length; i++)
        {
            float r = Azar();
            grave += (r - grave) * 0.3f;
            d[desde + i] += (r - grave) * vol * Mathf.Exp(-(i / (float)Frecuencia) / caida);
        }
    }

    // Acorde corto tipo piano (en los tiempos 2 y 4: suena "movido")
    static void Acorde(float[] d, float t, int[] notas, float vol)
    {
        foreach (int n in notas)
        {
            Tono(d, t, 0.35f, Nota(n), Nota(n), Onda.Triangulo, vol, 0.003f, 0.12f, 0.5f);
            Tono(d, t, 0.35f, Nota(n) * 2f, Nota(n) * 2f, Onda.Seno, vol * 0.3f, 0.003f, 0.08f);
        }
    }

    // Melodía: campana brillante + un poco de cuerpo
    static void Melodia(float[] d, float t, int nota, float dur, float vol)
    {
        Campana(d, t, Nota(nota), vol, Mathf.Min(1.2f, dur + 0.3f));
        Tono(d, t, dur * 0.95f, Nota(nota), Nota(nota), Onda.Triangulo, vol * 0.35f, 0.01f, dur * 0.8f, 0.6f);
    }

    // ---------- Música: "Jingle Bells" (J. Pierpont, 1857, dominio público) en versión movida ----------
    // Estrofa + coro en Do mayor, compás de 4/4, con batería, bajo saltarín, acordes y cascabeles.
    // conBateria = versión del nivel; sin ella = versión del menú (más ligera).
    // Solo calcula las muestras (no usa nada de Unity), así se puede generar en segundo plano sin congelar el juego.
    public static float[] GenerarMusica(float bpm, bool conBateria)
    {
        (int nota, float dur)[] estrofa =
        {
            (67,1),(76,1),(74,1),(72,1),(67,3),(67,0.5f),(67,0.5f),
            (67,1),(76,1),(74,1),(72,1),(69,4),
            (69,1),(77,1),(76,1),(74,1),(71,4),
            (79,1),(79,1),(77,1),(74,1),(76,4),
            (67,1),(76,1),(74,1),(72,1),(67,4),
            (67,1),(76,1),(74,1),(72,1),(69,3),(69,1),
            (69,1),(77,1),(76,1),(74,1),(79,1),(79,1),(79,1),(79,1),
            (81,1),(79,1),(77,1),(74,1),(72,2),(79,2)
        };
        (int nota, float dur)[] coro =
        {
            (76,1),(76,1),(76,2),(76,1),(76,1),(76,2),
            (76,1),(79,1),(72,1.5f),(74,0.5f),(76,4),
            (77,1),(77,1),(77,1.5f),(77,0.5f),(77,1),(76,1),(76,1),(76,0.5f),(76,0.5f),
            (76,1),(74,1),(74,1),(76,1),(74,2),(79,2),
            (76,1),(76,1),(76,2),(76,1),(76,1),(76,2),
            (76,1),(79,1),(72,1.5f),(74,0.5f),(76,4),
            (77,1),(77,1),(77,1.5f),(77,0.5f),(77,1),(76,1),(76,1),(76,0.5f),(76,0.5f),
            (79,1),(79,1),(77,1),(74,1),(72,4)
        };

        // Acorde de cada compás (16 de estrofa + 16 de coro)
        int[] C = { 60, 64, 67 }, F = { 60, 65, 69 }, G = { 59, 62, 67 }, G7 = { 59, 62, 65 }, Dm = { 62, 65, 69 }, D7 = { 60, 62, 66 };
        int[][] acordes =
        {
            C, C, C, F, Dm, G, G7, C,   C, C, C, F, Dm, G, G7, C,
            C, C, C, C, F, C, D7, G,    C, C, C, C, F, C, G7, C
        };
        int[] raices = { 36, 36, 36, 41, 38, 43, 43, 36, 36, 36, 36, 41, 38, 43, 43, 36,
                         36, 36, 36, 36, 41, 36, 38, 43, 36, 36, 36, 36, 41, 36, 43, 36 };

        float beat = 60f / bpm;
        float compas = beat * 4f;
        int compases = acordes.Length;
        float[] d = Vacio(compases * compas);

        // Melodía
        float vol = conBateria ? 0.26f : 0.22f;
        float t = 0f;
        foreach (var m in estrofa) { Melodia(d, t * beat, m.nota, m.dur * beat, vol); t += m.dur; }
        foreach (var m in coro) { Melodia(d, t * beat, m.nota, m.dur * beat, vol); t += m.dur; }

        for (int c = 0; c < compases; c++)
        {
            float tc = c * compas;
            bool esCoro = c >= 16;
            int raiz = raices[c];

            // Bajo saltarín: raíz, quinta, raíz, quinta (con una corchea de impulso)
            int[] patronBajo = { raiz, raiz + 7, raiz + 12, raiz + 7 };
            for (int b = 0; b < 4; b++)
                Tono(d, tc + b * beat, beat * 0.9f, Nota(patronBajo[b]), Nota(patronBajo[b]), Onda.Triangulo, 0.22f, 0.005f, beat * 0.6f, 0.4f);
            Tono(d, tc + 3.5f * beat, beat * 0.45f, Nota(raiz + 9), Nota(raiz + 9), Onda.Triangulo, 0.14f, 0.005f, beat * 0.3f, 0.4f);

            // Acordes en los tiempos 2 y 4
            Acorde(d, tc + beat, acordes[c], 0.06f);
            Acorde(d, tc + 3f * beat, acordes[c], 0.06f);

            // Cascabeles en cada corchea (en el coro, en cada semicorchea)
            int golpes = esCoro ? 16 : 8;
            for (int k = 0; k < golpes; k++)
                Agudo(d, tc + k * compas / golpes, (k % 2 == 0 ? 0.07f : 0.045f) * (conBateria ? 1f : 0.7f), 0.03f);

            if (!conBateria) continue;

            // Batería: bombo en 1 y 3, tarola en 2 y 4, platillo en corcheas
            Bombo(d, tc, 0.55f);
            Bombo(d, tc + 2f * beat, 0.5f);
            if (esCoro) Bombo(d, tc + 2.5f * beat, 0.35f);
            Tarola(d, tc + beat, 0.22f);
            Tarola(d, tc + 3f * beat, 0.22f);
            for (int k = 0; k < 8; k++) Agudo(d, tc + k * beat * 0.5f, k % 2 == 0 ? 0.05f : 0.08f, 0.015f);
        }

        Eco(d, beat * 0.75f, 0.15f);
        Normalizar(d);
        return d;
    }
}
