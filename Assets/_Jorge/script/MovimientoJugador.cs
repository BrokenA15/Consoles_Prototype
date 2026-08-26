using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class MovimientoJugador : MonoBehaviour
{
    [Header("Configuración de Velocidad")]
    public float velocidadBase = 8f;

    // Lo hacemos público para que las habilidades puedan pausar el movimiento
    public bool puedeMoverse = true;

    private Rigidbody2D rb;
    private Vector2 direccionMovimiento;

    // Expone la dirección para que el dash sepa hacia dónde empujarte
    public Vector2 DireccionActual => direccionMovimiento;

    private InputAction accionMover;
    private InputAction accionHabilidad;

    // Referencia a tu nuevo script único de habilidades
    private HabilidadesJugador habilidades;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        habilidades = GetComponent<HabilidadesJugador>();

        // 1. Configurar Movimiento
        accionMover = new InputAction("Mover", binding: "<Gamepad>/leftStick");
        accionMover.AddCompositeBinding("Dpad")
            .With("Up", "<Keyboard>/w").With("Up", "<Keyboard>/upArrow")
            .With("Down", "<Keyboard>/s").With("Down", "<Keyboard>/downArrow")
            .With("Left", "<Keyboard>/a").With("Left", "<Keyboard>/leftArrow")
            .With("Right", "<Keyboard>/d").With("Right", "<Keyboard>/rightArrow");

        // 2. Configurar Bumper Derecho (y tecla Espacio como alternativa)
        accionHabilidad = new InputAction("Habilidad", binding: "<Gamepad>/rightShoulder");
        accionHabilidad.AddBinding("<Keyboard>/space");

        // 3. Avisar al script de habilidades cuando se presione el botón
        accionHabilidad.started += ctx => EjecutarHabilidad();
    }

    void OnEnable()
    {
        accionMover.Enable();
        accionHabilidad.Enable();
    }

    void OnDisable()
    {
        accionMover.Disable();
        accionHabilidad.Disable();
    }

    void Update()
    {
        direccionMovimiento = accionMover.ReadValue<Vector2>();
    }

    void FixedUpdate()
    {
        if (puedeMoverse)
        {
            rb.linearVelocity = direccionMovimiento * velocidadBase;
        }
    }

    private void EjecutarHabilidad()
    {
        if (habilidades != null)
        {
            habilidades.UsarHabilidad();
        }
    }
}