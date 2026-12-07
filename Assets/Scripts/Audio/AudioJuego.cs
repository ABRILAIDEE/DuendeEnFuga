using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public enum Sfx
{
    Salto, Regalo, Danio, Caida, Checkpoint, Victoria, Derrota, Boton,
    Aparicion, Golpe, Empujon, Crujido, Cuenta, Corre, Rebote, Lanzar
}

// Reproduce la música y los efectos de sonido (generados por el Sintetizador).
// La música se calcula en segundo plano para no congelar el juego, y se guarda para reusarla al reiniciar.
public class AudioJuego : MonoBehaviour
{
    public static AudioJuego Instancia { get; private set; }

    public bool reproducirMusica = true;
    public bool musicaIntensa = true;        // true = versión del nivel (con batería)
    public float tempo = 150f;
    [Range(0f, 1f)] public float volumenMusica = 0.35f;
    [Range(0f, 1f)] public float volumenEfectos = 0.8f;
    public int canales = 8;

    // Se generan una sola vez por partida (no al reiniciar el nivel)
    static Dictionary<Sfx, AudioClip> clips;
    static readonly Dictionary<string, AudioClip> musicas = new Dictionary<string, AudioClip>();

    AudioSource fuenteMusica;
    AudioSource[] fuentes;
    int siguiente;
    Task<float[]> generando;
    string claveMusica;
    bool musicaDetenida;

    void Awake()
    {
        Instancia = this;
        if (clips == null || !clips.ContainsKey(Sfx.Salto) || clips[Sfx.Salto] == null)
            clips = Sintetizador.CrearEfectos();

        fuentes = new AudioSource[canales];
        for (int i = 0; i < canales; i++)
        {
            fuentes[i] = gameObject.AddComponent<AudioSource>();
            fuentes[i].playOnAwake = false;
        }

        fuenteMusica = gameObject.AddComponent<AudioSource>();
        fuenteMusica.loop = true;
        fuenteMusica.playOnAwake = false;
        fuenteMusica.volume = volumenMusica;
        if (!reproducirMusica) return;

        claveMusica = (musicaIntensa ? "Nivel" : "Menu") + tempo;
        if (musicas.TryGetValue(claveMusica, out AudioClip guardada) && guardada != null)
        {
            Tocar(guardada);
        }
        else
        {
            float bpm = tempo;
            bool bateria = musicaIntensa;
            generando = Task.Run(() => Sintetizador.GenerarMusica(bpm, bateria));
        }
    }

    void Update()
    {
        if (generando == null || !generando.IsCompleted) return;
        if (generando.Status == TaskStatus.RanToCompletion)
        {
            AudioClip clip = Sintetizador.Crear("Musica" + claveMusica, generando.Result);
            musicas[claveMusica] = clip;
            if (!musicaDetenida) Tocar(clip);
        }
        else
        {
            Debug.LogWarning("No se pudo generar la música: " + generando.Exception);
        }
        generando = null;
    }

    void Tocar(AudioClip clip)
    {
        fuenteMusica.clip = clip;
        fuenteMusica.Play();
    }

    public static void Sonar(Sfx efecto)
    {
        if (Instancia == null || clips == null || !clips.TryGetValue(efecto, out AudioClip clip)) return;
        AudioSource s = Instancia.fuentes[Instancia.siguiente];
        Instancia.siguiente = (Instancia.siguiente + 1) % Instancia.fuentes.Length;
        s.pitch = Random.Range(0.95f, 1.05f); // variación para que no suene repetitivo
        s.PlayOneShot(clip, Instancia.volumenEfectos);
    }

    public static void DetenerMusica()
    {
        if (Instancia == null) return;
        Instancia.musicaDetenida = true;
        Instancia.fuenteMusica.Stop();
    }
}
