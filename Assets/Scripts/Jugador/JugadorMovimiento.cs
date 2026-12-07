using UnityEngine;
using UnityEngine.InputSystem;

// Movimiento de Pino: correr, saltar, gravedad, hielo, bandas transportadoras y empujones.
[RequireComponent(typeof(CharacterController))]
public class JugadorMovimiento : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocidad = 7f;
    public float aceleracion = 60f;        // qué tan rápido alcanza la velocidad (suelo normal)
    public float aceleracionHielo = 5f;    // en hielo cuesta arrancar y frenar
    public float alturaSalto = 1.8f;
    public float gravedad = -25f;
    public float tiempoCoyote = 0.12f;     // permite saltar un instante después de dejar el borde

    [Header("Modelo")]
    public Transform modelo;
    public float velocidadGiro = 720f;

    CharacterController controller;
    Vector3 velocidadHorizontal;
    float velocidadVertical;
    Vector3 empuje;
    Vector3 arrastre;
    float ultimoArrastre = -10f, ultimoHielo = -10f, ultimoSuelo = -10f;

    Transform plataforma;
    Vector3 ultimaPosPlataforma;
    bool pisoPlataforma;

    public bool EnHielo => Time.time - ultimoHielo < 0.15f;
    public Vector3 Velocidad => velocidadHorizontal;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        bool puedeMoverse = GameManager.Instancia == null || GameManager.Instancia.PuedeMoverse;
        Vector2 entrada = puedeMoverse ? LeerEntrada() : Vector2.zero;

        // La dirección depende de hacia dónde mira la cámara (W = hacia adelante de la cámara)
        Vector3 adelante = Vector3.forward, derecha = Vector3.right;
        if (Camera.main != null)
        {
            adelante = Camera.main.transform.forward;
            adelante.y = 0f;
            adelante.Normalize();
            derecha = new Vector3(adelante.z, 0f, -adelante.x);
        }

        // Velocidad horizontal con aceleración (en hielo se resbala)
        Vector3 deseada = (adelante * entrada.y + derecha * entrada.x) * velocidad;
        float acel = EnHielo ? aceleracionHielo : aceleracion;
        velocidadHorizontal = Vector3.MoveTowards(velocidadHorizontal, deseada, acel * Time.deltaTime);

        if (controller.isGrounded)
        {
            ultimoSuelo = Time.time;
            if (velocidadVertical < 0f) velocidadVertical = -2f;
        }

        if (puedeMoverse && SaltoPresionado() && Time.time - ultimoSuelo <= tiempoCoyote)
        {
            velocidadVertical = Mathf.Sqrt(alturaSalto * -2f * gravedad);
            ultimoSuelo = -10f;
            AudioJuego.Sonar(Sfx.Salto);
        }

        velocidadVertical += gravedad * Time.deltaTime;

        Vector3 movimiento = velocidadHorizontal + empuje;
        if (Time.time - ultimoArrastre < 0.1f) movimiento += arrastre; // banda transportadora
        movimiento.y = velocidadVertical;

        // Si está parado sobre un trineo que se mueve, el trineo lo lleva
        if (plataforma != null)
        {
            Vector3 delta = plataforma.position - ultimaPosPlataforma;
            if (delta.sqrMagnitude < 4f) controller.Move(delta);
            ultimaPosPlataforma = plataforma.position;
        }
        pisoPlataforma = false;
        controller.Move(movimiento * Time.deltaTime);
        if (!pisoPlataforma) plataforma = null;

        // El empujón se desvanece poco a poco
        empuje = Vector3.MoveTowards(empuje, Vector3.zero, 14f * Time.deltaTime);

        // El modelo mira hacia donde camina
        Vector3 mirar = velocidadHorizontal;
        mirar.y = 0f;
        if (modelo != null && mirar.sqrMagnitude > 0.5f)
        {
            Quaternion objetivo = Quaternion.LookRotation(mirar);
            modelo.rotation = Quaternion.RotateTowards(modelo.rotation, objetivo, velocidadGiro * Time.deltaTime);
        }
    }

    Vector2 LeerEntrada()
    {
        Vector2 v = Vector2.zero;
        Keyboard k = Keyboard.current;
        if (k != null)
        {
            if (k.aKey.isPressed || k.leftArrowKey.isPressed) v.x -= 1f;
            if (k.dKey.isPressed || k.rightArrowKey.isPressed) v.x += 1f;
            if (k.wKey.isPressed || k.upArrowKey.isPressed) v.y += 1f;
            if (k.sKey.isPressed || k.downArrowKey.isPressed) v.y -= 1f;
        }
        if (Gamepad.current != null) v += Gamepad.current.leftStick.ReadValue();
        return Vector2.ClampMagnitude(v, 1f);
    }

    bool SaltoPresionado()
    {
        bool teclado = Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;
        bool mando = Gamepad.current != null && Gamepad.current.buttonSouth.wasPressedThisFrame;
        return teclado || mando;
    }

    // ---------- Llamados por los obstáculos ----------
    public void Empujar(Vector3 fuerza)
    {
        empuje = new Vector3(fuerza.x, 0f, fuerza.z);
        if (fuerza.y > 0f) velocidadVertical = Mathf.Max(velocidadVertical, fuerza.y);
    }

    public void Arrastrar(Vector3 velocidadBanda)
    {
        arrastre = velocidadBanda;
        ultimoArrastre = Time.time;
    }

    public void MarcarHielo()
    {
        ultimoHielo = Time.time;
    }

    // Chimenea trampolín: lanza hacia arriba
    public void Impulsar(float velocidadArriba)
    {
        velocidadVertical = velocidadArriba;
        ultimoSuelo = -10f;
    }

    public void Teletransportar(Vector3 posicion)
    {
        // El CharacterController se apaga para poder mover al jugador manualmente
        controller.enabled = false;
        transform.position = posicion;
        controller.enabled = true;
        velocidadHorizontal = Vector3.zero;
        empuje = Vector3.zero;
        velocidadVertical = 0f;
        plataforma = null;
    }

    // Detecta lo que pisa: galletas que se caen y trineos que lo llevan
    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.normal.y < 0.5f) return;
        PlataformaQueCae galleta = hit.collider.GetComponentInParent<PlataformaQueCae>();
        if (galleta != null) galleta.Pisar();

        PlataformaMovil movil = hit.collider.GetComponentInParent<PlataformaMovil>();
        if (movil != null)
        {
            if (plataforma != movil.transform)
            {
                plataforma = movil.transform;
                ultimaPosPlataforma = plataforma.position;
            }
            pisoPlataforma = true;
        }
    }
}
