using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Movimiento en tercera persona del Capitán Noah.
/// Las teclas se configuran en Assets/InputSystem_Actions (mapa Player)
/// y se asignan arrastrando cada acción a los campos de "Controles":
/// - Move: moverse (relativo a la cámara)
/// - Sprint: correr
/// - Attack: atacar (alterna Ataque1 y Ataque2)
/// - Defend: defenderse con el escudo (mantener)
/// Por ahora el ataque solo reproduce la animación; el daño se agrega en el paso de combate.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class ControladorNoah : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float velocidadCaminar = 2.5f;
    [SerializeField] private float velocidadCorrer = 5.5f;
    [Tooltip("Velocidad mientras se defiende con el escudo (0 = quieto).")]
    [SerializeField] private float velocidadDefendiendo = 0f;
    [Tooltip("Qué tan rápido acelera y frena (m/s por segundo).")]
    [SerializeField] private float aceleracion = 12f;
    [Tooltip("Tiempo que tarda en girar hacia la dirección de movimiento.")]
    [SerializeField] private float suavizadoGiro = 0.1f;
    [SerializeField] private float gravedad = -20f;

    [Header("Combate")]
    [Tooltip("Duración de cada ataque en segundos ")]
    [SerializeField] private float duracionAtaque = 0.8f;

    [Header("Controles")]
    [SerializeField] private InputActionReference accionMover;
    [SerializeField] private InputActionReference accionCorrer;
    [SerializeField] private InputActionReference accionAtacar;
    [SerializeField] private InputActionReference accionDefender;

    [Header("Referencias")]
    [SerializeField] private Animator animator;
    [SerializeField] private Transform camara;

    
    public bool ControlActivo { get; set; } = true;
    public bool Defendiendo { get; private set; }
    public bool Atacando => tiempoAtaque > 0f;
    public bool Muerto { get; private set; }

    private CharacterController controlador;
    private float velocidadActual;
    private float velocidadGiro;
    private float velocidadVertical;
    private float tiempoAtaque;
    private bool siguienteEsAtaque2;

    private static readonly int hashVelocidad = Animator.StringToHash("Velocidad");
    private static readonly int hashAtaque1 = Animator.StringToHash("Ataque1");
    private static readonly int hashAtaque2 = Animator.StringToHash("Ataque2");
    private static readonly int hashDefendiendo = Animator.StringToHash("Defendiendo");
    private static readonly int hashGolpe = Animator.StringToHash("Golpe");
    private static readonly int hashMuerto = Animator.StringToHash("Muerto");

    private void Awake()
    {
        controlador = GetComponent<CharacterController>();
        if (animator == null) animator = GetComponentInChildren<Animator>();
        if (animator != null) animator.applyRootMotion = false;
    }

    private void Start()
    {
        if (camara == null && Camera.main != null) camara = Camera.main.transform;
        BloquearCursor(true);
    }

    private void OnEnable()
    {
        Activar(accionMover, true);
        Activar(accionCorrer, true);
        Activar(accionAtacar, true);
        Activar(accionDefender, true);
    }

    // Las acciones se comparten con otros scripts, así que solo se activan (nunca se desactivan aquí).
    private static void Activar(InputActionReference referencia, bool activar)
    {
        if (activar && referencia != null && referencia.action != null) referencia.action.Enable();
    }

    private static bool Presionado(InputActionReference referencia)
    {
        return referencia != null && referencia.action != null && referencia.action.IsPressed();
    }

    private static bool RecienPresionado(InputActionReference referencia)
    {
        return referencia != null && referencia.action != null && referencia.action.WasPressedThisFrame();
    }

    private void Update()
    {
        // Esc libera el mouse (temporal, hasta tener menú de pausa).
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            BloquearCursor(false);
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame && Cursor.lockState != CursorLockMode.Locked)
            BloquearCursor(true);

        if (tiempoAtaque > 0f) tiempoAtaque -= Time.deltaTime;

        bool puedeActuar = ControlActivo && !Muerto;
        Vector2 entrada = puedeActuar && accionMover != null && accionMover.action != null
            ? accionMover.action.ReadValue<Vector2>()
            : Vector2.zero;
        Defendiendo = puedeActuar && !Atacando && Presionado(accionDefender);

        if (puedeActuar && !Defendiendo && !Atacando && RecienPresionado(accionAtacar))
            Atacar();

        Mover(entrada);
        ActualizarAnimator();
    }

    private void Mover(Vector2 entrada)
    {
        Vector3 direccion = DireccionRelativaACamara(entrada);
        float velocidadObjetivo = 0f;

        if (direccion.sqrMagnitude > 0.0001f && !Atacando)
        {
            if (Defendiendo) velocidadObjetivo = velocidadDefendiendo;
            else velocidadObjetivo = Presionado(accionCorrer) ? velocidadCorrer : velocidadCaminar;
            velocidadObjetivo *= Mathf.Clamp01(direccion.magnitude);

            float anguloObjetivo = Mathf.Atan2(direccion.x, direccion.z) * Mathf.Rad2Deg;
            float angulo = Mathf.SmoothDampAngle(transform.eulerAngles.y, anguloObjetivo, ref velocidadGiro, suavizadoGiro);
            transform.rotation = Quaternion.Euler(0f, angulo, 0f);
        }

        velocidadActual = Mathf.MoveTowards(velocidadActual, velocidadObjetivo, aceleracion * Time.deltaTime);

        if (controlador.isGrounded && velocidadVertical < 0f) velocidadVertical = -2f;
        else velocidadVertical += gravedad * Time.deltaTime;

        Vector3 movimiento = transform.forward * velocidadActual + Vector3.up * velocidadVertical;
        controlador.Move(movimiento * Time.deltaTime);
    }

    private Vector3 DireccionRelativaACamara(Vector2 entrada)
    {
        if (entrada.sqrMagnitude < 0.01f) return Vector3.zero;

        Vector3 adelante = camara != null ? camara.forward : Vector3.forward;
        Vector3 derecha = camara != null ? camara.right : Vector3.right;
        adelante.y = 0f;
        derecha.y = 0f;
        adelante.Normalize();
        derecha.Normalize();

        Vector3 direccion = adelante * entrada.y + derecha * entrada.x;
        return Vector3.ClampMagnitude(direccion, 1f);
    }

    private void ActualizarAnimator()
    {
        if (animator == null) return;

        // 0 = quieto, 1 = caminando, 2 = corriendo (umbrales del Blend Tree).
        float valor;
        if (velocidadActual <= velocidadCaminar)
            valor = velocidadCaminar > 0f ? velocidadActual / velocidadCaminar : 0f;
        else
            valor = 1f + (velocidadActual - velocidadCaminar) / Mathf.Max(0.01f, velocidadCorrer - velocidadCaminar);

        animator.SetFloat(hashVelocidad, valor, 0.1f, Time.deltaTime);
        animator.SetBool(hashDefendiendo, Defendiendo);
    }

    private void Atacar()
    {
        tiempoAtaque = duracionAtaque;
        velocidadActual = 0f;
        if (animator != null) animator.SetTrigger(siguienteEsAtaque2 ? hashAtaque2 : hashAtaque1);
        siguienteEsAtaque2 = !siguienteEsAtaque2;
    }

    
    public void RecibirGolpe()
    {
        if (Muerto || animator == null) return;
        animator.SetTrigger(hashGolpe);
    }

   
    public void Morir()
    {
        if (Muerto) return;
        Muerto = true;
        velocidadActual = 0f;
        if (animator != null) animator.SetBool(hashMuerto, true);
    }

    private static void BloquearCursor(bool bloquear)
    {
        Cursor.lockState = bloquear ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !bloquear;
    }
}