using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class ControladorNoah : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float velocidadCaminar = 2.5f;
    [SerializeField] private float velocidadCorrer = 5.5f;
    [SerializeField] private float velocidadDefendiendo = 0f;
    [SerializeField] private float velocidadAtras = 1.5f;
    [SerializeField] private float velocidadLateral = 2f;
    [SerializeField] private float aceleracion = 12f;
    [SerializeField] private float gravedad = -20f;

    [Header("Combate")]
    [SerializeField] private float duracionAtaque = 0.6f;
    [SerializeField] private float ventanaCombo = 0.35f;
    [SerializeField] private bool girarAlAtacar = true;
    public Arma armaActual;
    public EstadisticasPersonaje estadisticas;

    public ObjetivoGolpe objetivoGolpe;
    public GameObject efectoMareo;
    public float inmunidadMareo = 2.5f;

    [Header("Eventos")]
    public UnityEvent alAtacar;

    [Header("Camara")]
    [SerializeField] private Transform objetivoCamara;
    [SerializeField] private float sensibilidadMouse = 0.15f;
    [SerializeField] private bool invertirY = false;
    [SerializeField] private float anguloMinimo = -25f;
    [SerializeField] private float anguloMaximo = 40f;

    [Header("Controles (arrastrar desde InputSystem_Actions → Player)")]
    [SerializeField] private InputActionReference accionMirar;
    [SerializeField] private InputActionReference accionMover;
    [SerializeField] private InputActionReference accionCorrer;
    [SerializeField] private InputActionReference accionAtacar;
    [SerializeField] private InputActionReference accionDefender;

    [Header("Referencias (se buscan solas si quedan vacías)")]
    [SerializeField] private Animator animator;

   
    public bool ControlActivo { get; set; } = true;
    public bool Defendiendo { get; private set; }
    public bool Atacando => tiempoAtaque > 0f;
    public bool Muerto { get; private set; }
    public bool Mareado { get; private set; }

    private CharacterController controlador;
    private float velocidadActual;
    private Vector3 direccionMovimiento;
    private float anguloVertical;
    private bool caminandoAtras;
    private float velocidadVertical;
    private float tiempoAtaque;
    private bool ataqueEnCola;
    private float ultimoAtaque = -10f;
    private bool siguienteEsAtaque2;

    private static readonly int hashVelocidad = Animator.StringToHash("Velocidad");
    private static readonly int hashDireccion = Animator.StringToHash("Direccion");
    private static readonly int hashAtaque1 = Animator.StringToHash("Ataque1");
    private static readonly int hashAtaque2 = Animator.StringToHash("Ataque2");
    private static readonly int hashDefendiendo = Animator.StringToHash("Defendiendo");
    private static readonly int hashGolpe = Animator.StringToHash("Golpe");
    private static readonly int hashMuerto = Animator.StringToHash("Muerto");
    private static readonly int hashMareado = Animator.StringToHash("Mareado");
    private Coroutine rutinaMareo;
    private float finInmunidadMareo = 0f;

    private void Awake()
    {
        controlador = GetComponent<CharacterController>();
        if (animator == null) animator = GetComponentInChildren<Animator>();
        if (animator != null) animator.applyRootMotion = false;
        if (estadisticas == null) estadisticas = GetComponent<EstadisticasPersonaje>();
        if (objetivoGolpe == null) objetivoGolpe = GetComponent<ObjetivoGolpe>();
    }

    private void Start()
    {
        BloquearCursor(true);
    }

    private void OnEnable()
    {
        Activar(accionMirar, true);
        Activar(accionMover, true);
        Activar(accionCorrer, true);
        Activar(accionAtacar, true);
        Activar(accionDefender, true);

        
        if (accionAtacar != null && accionAtacar.action != null)
            accionAtacar.action.started += AlPresionarAtacar;

         
        if (estadisticas != null)
        {
            estadisticas.eventos.alRecibirDanio.AddListener(RecibirGolpe);
            estadisticas.eventos.alMorir.AddListener(Morir);
        }
        if (objetivoGolpe != null)
            objetivoGolpe.alSerMareado.AddListener(Marear);
    }

    private void OnDisable()
    {
        if (accionAtacar != null && accionAtacar.action != null)
            accionAtacar.action.started -= AlPresionarAtacar;

        if (estadisticas != null)
        {
            estadisticas.eventos.alRecibirDanio.RemoveListener(RecibirGolpe);
            estadisticas.eventos.alMorir.RemoveListener(Morir);
        }
        if (objetivoGolpe != null)
            objetivoGolpe.alSerMareado.RemoveListener(Marear);
    }

    private void AlPresionarAtacar(InputAction.CallbackContext context)
    {
        if (!ControlActivo || Muerto || Mareado || Defendiendo) return;

        if (!Atacando) Atacar();
        // Clic durante el final del golpe, el siguiente queda "en cola" y sale apenas termine
        else if (tiempoAtaque <= ventanaCombo) ataqueEnCola = true;
    }

    // Las acciones se comparten con otros scripts, asi que solo se activan
    private static void Activar(InputActionReference referencia, bool activar)
    {
        if (activar && referencia != null && referencia.action != null) referencia.action.Enable();
    }

    private static bool Presionado(InputActionReference referencia)
    {
        return referencia != null && referencia.action != null && referencia.action.IsPressed();
    }

    private void Update()
    {
        if (tiempoAtaque > 0f)
        {
            tiempoAtaque -= Time.deltaTime;
            // si el ataque termino, la espada deja de hacer daño

            if (tiempoAtaque <= 0f)
            {
                DesactivaArma();
                if (ataqueEnCola && ControlActivo && !Muerto && !Mareado) Atacar();
                ataqueEnCola = false;
            }
        }

        bool puedeActuar = ControlActivo && !Muerto && !Mareado;
        Vector2 entrada = puedeActuar && accionMover != null && accionMover.action != null
            ? accionMover.action.ReadValue<Vector2>()
            : Vector2.zero;
        Defendiendo = puedeActuar && !Atacando && Presionado(accionDefender);
        if (estadisticas != null) estadisticas.defendiendo = Defendiendo;

        if (puedeActuar && (girarAlAtacar || !Atacando) && Cursor.lockState == CursorLockMode.Locked) Mirar();
        Mover(entrada);
        ActualizarAnimator();
    }

    private void Mirar()
    {
        if (accionMirar == null || accionMirar.action == null) return;
        Vector2 mirar = accionMirar.action.ReadValue<Vector2>() * sensibilidadMouse;

        // Mouse horizontal: gira Noah
        transform.Rotate(0f, mirar.x, 0f);

        // Mouse vertical: sube o baja la camara
        if (objetivoCamara != null)
        {
            anguloVertical += invertirY ? mirar.y : -mirar.y;
            anguloVertical = Mathf.Clamp(anguloVertical, anguloMinimo, anguloMaximo);
            objetivoCamara.localRotation = Quaternion.Euler(anguloVertical, 0f, 0f);
        }
    }

    private void Mover(Vector2 entrada)
    {
        float velocidadObjetivo = 0f;

        if (entrada.sqrMagnitude > 0.01f && !Atacando)
        {
            //  W adelante, S atras, A/D a los lados
            Vector3 direccion = transform.forward * entrada.y + transform.right * entrada.x;
            direccionMovimiento = Vector3.ClampMagnitude(direccion, 1f).normalized;
            caminandoAtras = entrada.y < -0.1f;

            if (Defendiendo) velocidadObjetivo = velocidadDefendiendo;
            else if (caminandoAtras) velocidadObjetivo = velocidadAtras;
            else if (entrada.y > 0.1f) velocidadObjetivo = Presionado(accionCorrer) ? velocidadCorrer : velocidadCaminar;
            else velocidadObjetivo = velocidadLateral;

            velocidadObjetivo *= Mathf.Clamp01(entrada.magnitude);
        }

        velocidadActual = Mathf.MoveTowards(velocidadActual, velocidadObjetivo, aceleracion * Time.deltaTime);

        if (controlador.isGrounded && velocidadVertical < 0f) velocidadVertical = -2f;
        else velocidadVertical += gravedad * Time.deltaTime;

        Vector3 movimiento = direccionMovimiento * velocidadActual + Vector3.up * velocidadVertical;
        controlador.Move(movimiento * Time.deltaTime);
    }

    private void ActualizarAnimator()
    {
        if (animator == null) return;

        // 0 = quieto, 1 = caminando, 2 = corriendo
        float valor;
        if (velocidadActual <= velocidadCaminar)
            valor = velocidadCaminar > 0f ? velocidadActual / velocidadCaminar : 0f;
        else
            valor = 1f + (velocidadActual - velocidadCaminar) / Mathf.Max(0.01f, velocidadCorrer - velocidadCaminar);

        animator.SetFloat(hashVelocidad, valor, 0.1f, Time.deltaTime);
        // Caminar hacia atras (misma animacion pero hacia atras)
        animator.SetFloat(hashDireccion, caminandoAtras && velocidadActual > 0.05f ? -1f : 1f);
        animator.SetBool(hashDefendiendo, Defendiendo);
    }

    private void Atacar()
    {
        // Si paso un rato desde el ultimo golpe, el combo parte de nuevo con Ataque1
        if (Time.time - ultimoAtaque > duracionAtaque + 0.5f) siguienteEsAtaque2 = false;
        ultimoAtaque = Time.time;

        tiempoAtaque = duracionAtaque;
        velocidadActual = 0f;
        if (animator != null) animator.SetTrigger(siguienteEsAtaque2 ? hashAtaque2 : hashAtaque1);
        siguienteEsAtaque2 = !siguienteEsAtaque2;
        alAtacar.Invoke();
    }

    // ANIMATION EVENTS 

    public void ActivaArma()
    {
        if (armaActual == null) return;
        armaActual.SetDanioActivo(true);
    }

    public void DesactivaArma()
    {
        if (armaActual == null) return;
        armaActual.SetDanioActivo(false);
    }

    // REACCIONES A LA VIDA 

    public void RecibirGolpe(float danio)
    {
        if (Muerto || animator == null) return;
        // Si se cubre con el escudo o ya esta mareado, no se interrumpe esa animacion
        if (Defendiendo || Mareado) return;

        tiempoAtaque = 0f;
        DesactivaArma();
        animator.SetTrigger(hashGolpe);
    }

    public void Marear(float duracion)
    {
        if (Muerto || duracion <= 0f) return;
        if (Mareado || Time.time < finInmunidadMareo) return; // ya mareado o recién recuperado
        if (rutinaMareo != null) StopCoroutine(rutinaMareo);
        rutinaMareo = StartCoroutine(_Marear(duracion));
    }

    IEnumerator _Marear(float duracion)
    {
        Mareado = true;
        if (efectoMareo != null) efectoMareo.SetActive(true);
        tiempoAtaque = 0f;
        DesactivaArma();
        if (animator != null)
        {
            animator.ResetTrigger(hashGolpe);
            animator.SetBool(hashMareado, true);
        }

        yield return new WaitForSeconds(duracion);

        finInmunidadMareo = Time.time + inmunidadMareo;
        Mareado = false;
        if (efectoMareo != null) efectoMareo.SetActive(false);
        if (animator != null) animator.SetBool(hashMareado, false);
        rutinaMareo = null;
    }

    public void Morir()
    {
        if (Muerto) return;
        if (rutinaMareo != null) StopCoroutine(rutinaMareo);
        Mareado = false;
        if (efectoMareo != null) efectoMareo.SetActive(false);
        if (animator != null) animator.SetBool(hashMareado, false);
        Muerto = true;
        velocidadActual = 0f;
        tiempoAtaque = 0f;
        Defendiendo = false;
        DesactivaArma();
        if (animator != null)
        {
            animator.SetBool(hashDefendiendo, false);
            animator.SetBool(hashMuerto, true);
        }
    }

    // Lo usan tambien MenuPausa y GestorJuego
    public static void BloquearCursor(bool bloquear)
    {
        Cursor.lockState = bloquear ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !bloquear;
    }
}