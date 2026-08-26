using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class MovimientoJugador : MonoBehaviour
{
    [Header("Configuración de Velocidad")]
    public float velocidadBase = 8f;
    public bool puedeMoverse = true;

    [Header("Inputs (Arrastra aquí desde el asset)")]
    [SerializeField] private InputActionReference accionMover;
    [SerializeField] private InputActionReference accionHabilidad;

    private Rigidbody2D rb;
    private Vector2 direccionMovimiento;
    public Vector2 DireccionActual => direccionMovimiento;

    private HabilidadesJugador habilidades;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        habilidades = GetComponent<HabilidadesJugador>();

        // Fíjate que eliminamos todo el bloque largo de configuración.
        // Ahora Unity leerá todo directamente de tu archivo visual.
    }

    void OnEnable()
    {
        accionMover.action.Enable();
        accionHabilidad.action.Enable();

        // Suscribimos el evento al presionar el botón de la habilidad
        accionHabilidad.action.started += EjecutarHabilidad;
    }

    void OnDisable()
    {
        // Es importante desuscribir el evento para evitar errores
        accionHabilidad.action.started -= EjecutarHabilidad;

        accionMover.action.Disable();
        accionHabilidad.action.Disable();
    }

    void Update()
    {
        // Leemos el valor del Vector2 (Move) de tu Action Map
        direccionMovimiento = accionMover.action.ReadValue<Vector2>();
    }

    void FixedUpdate()
    {
        if (puedeMoverse)
        {
            rb.linearVelocity = direccionMovimiento * velocidadBase;
        }
    }

    // El evento ahora recibe el contexto (ctx) que manda el Input System
    private void EjecutarHabilidad(InputAction.CallbackContext ctx)
    {
        if (habilidades != null)
        {
            habilidades.UsarHabilidad();
        }
    }
}