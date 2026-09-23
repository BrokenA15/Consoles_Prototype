using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
public class MovimientoJugador : MonoBehaviour
{
    [Header("Configuración de Velocidad")]
    public float velocidadBase = 8f;
    public bool puedeMoverse = true;

    [Header("Inputs (Arrastra aquí desde el asset)")]
    [SerializeField] private InputActionReference accionMover;
    [SerializeField] private InputActionReference accionHabilidad;

    [Header("Knockback")]
    [SerializeField] private float knockbackFriction = 10f;

    private Rigidbody2D rb;
    private Vector2 direccionMovimiento;
    public Vector2 DireccionActual => direccionMovimiento;
    private HabilidadesJugador2 habilidades;

    private Coroutine knockbackCoroutine;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        habilidades = GetComponent<HabilidadesJugador2>();
    }

    void OnEnable()
    {
        accionMover.action.Enable();
        accionHabilidad.action.Enable();
        accionHabilidad.action.started += EjecutarHabilidad;
    }

    void OnDisable()
    {
        accionHabilidad.action.started -= EjecutarHabilidad;

        accionMover.action.Disable();
        accionHabilidad.action.Disable();
    }

    void Update()
    {
        direccionMovimiento = accionMover.action.ReadValue<Vector2>();
    }

    void FixedUpdate()
    {
        if (puedeMoverse)
        {
            rb.linearVelocity = direccionMovimiento * velocidadBase;
        }
    }

    public void ApplyKnockback(
       Vector2 direction,
       float force,
       float duration)
    {
        if (knockbackCoroutine != null)
        {
            StopCoroutine(knockbackCoroutine);
        }

        knockbackCoroutine = StartCoroutine(
            KnockbackRoutine(direction, force, duration)
        );
    }

    private IEnumerator KnockbackRoutine(
       Vector2 direction,
       float force,
       float duration)
    {
        puedeMoverse = false;

        direction.Normalize();

        rb.linearVelocity = direction * force;

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.fixedDeltaTime;

            rb.linearVelocity = Vector2.Lerp(
                rb.linearVelocity,
                Vector2.zero,
                knockbackFriction * Time.fixedDeltaTime
            );

            yield return new WaitForFixedUpdate();
        }

        rb.linearVelocity = Vector2.zero;

        puedeMoverse = true;
        knockbackCoroutine = null;
    }


    private void EjecutarHabilidad(InputAction.CallbackContext ctx)
    {
        if (habilidades != null)
        {
            habilidades.UsarHabilidad();
        }
    }
}