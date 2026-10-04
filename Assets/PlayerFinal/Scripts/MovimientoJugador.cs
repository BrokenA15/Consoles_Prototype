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
    
    private HabilidadesJugador habilidades;

    private Coroutine knockbackCoroutine;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        habilidades = GetComponent<HabilidadesJugador>();
    }

    void OnEnable()
    {
        if (accionMover != null && accionMover.action != null)
            accionMover.action.Enable();

        if (accionHabilidad != null && accionHabilidad.action != null)
        {
            accionHabilidad.action.Enable();
            accionHabilidad.action.started += EjecutarHabilidad;
        }
    }

    void OnDisable()
    {
        if (accionHabilidad != null && accionHabilidad.action != null)
        {
            accionHabilidad.action.started -= EjecutarHabilidad;
            accionHabilidad.action.Disable();
        }

        if (accionMover != null && accionMover.action != null)
        {
            accionMover.action.Disable();
        }
    }

    void Update()
    {
        if (IsPaused())
        {
            return;
        }
        if (accionMover != null && accionMover.action != null)
        {
            direccionMovimiento = accionMover.action.ReadValue<Vector2>();
        }
    }

    void FixedUpdate()
    {
        if (IsPaused())
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }
        if (puedeMoverse && rb != null)
        {
            rb.linearVelocity = direccionMovimiento * velocidadBase;
        }
    }

    public void ApplyKnockback(Vector2 direction, float force, float duration)
    {
        if (knockbackCoroutine != null)
        {
            StopCoroutine(knockbackCoroutine);
        }

        knockbackCoroutine = StartCoroutine(KnockbackRoutine(direction, force, duration));
    }

    private IEnumerator KnockbackRoutine(Vector2 direction, float force, float duration)
    {
        puedeMoverse = false;
        direction.Normalize();
        rb.linearVelocity = direction * force;

        float elapsed = 0f;

        while (elapsed < duration)
        {
            if (IsPaused())
            {
                rb.linearVelocity = Vector2.zero;

                yield return new WaitForFixedUpdate();
                continue;
            }
            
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
        if (IsPaused())
            return;
        if (habilidades != null)
        {
            habilidades.UsarHabilidad();
        }
    }
    
    private bool IsPaused()
    {
        return PauseManager.Instance != null && PauseManager.Instance.IsPaused;
    }
}