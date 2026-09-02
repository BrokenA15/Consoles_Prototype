using System.Collections;
using UnityEngine;

public class HabilidadesJugador : MonoBehaviour
{
    [Header("Gestor de Habilidades")]
    [Tooltip("Elige un ID: 1 = Dash Físico, 2 = Dash Invulnerable Suave, 3 = Poción Consumible, 4 = Poción Cooldown")]
    public int idHabilidadEquipada = 1;
    private bool enRecarga = false;

    private Rigidbody2D rb;
    private MovimientoJugador movJugador;
    private PlayerHealth saludJugador;
    private Collider2D colJugador;

    [Header("ID 1 - Dash Físico (Con inercia)")]
    public float fuerzaDashFisico = 25f;
    public float duracionDashFisico = 0.15f;
    public float tiempoRecargaDashFisico = 1f;

    [Header("ID 2 - Dash Invulnerable Suave")]
    public float distanciaTeleport = 4f;
    public float duracionAnimacionDash = 0.15f;
    public float tiempoRecargaTeleport = 1f;
    public LayerMask capaObstaculos;

    [Header("ID 3 - Poción Consumible (Instantánea)")]
    public float curaConsumible = 30f;
    public int cantidadPociones = 3;

    [Header("ID 4 - Poción con Cooldown")]
    public float curaCooldown = 20f;
    public float tiempoRecargaPocion = 8f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        movJugador = GetComponent<MovimientoJugador>();
        saludJugador = GetComponent<PlayerHealth>();
        colJugador = GetComponent<Collider2D>();
    }

    public void UsarHabilidad()
    {
        if (enRecarga && idHabilidadEquipada != 3) return;

        switch (idHabilidadEquipada)
        {
            case 1: StartCoroutine(RutinaDashFisico()); break;
            case 2: StartCoroutine(RutinaDashSuave()); break;
            case 3: UsarPocionConsumible(); break;
            case 4: StartCoroutine(RutinaPocionCooldown()); break;
            default: Debug.LogWarning("ID de habilidad no válido."); break;
        }
    }

    public void EquiparHabilidad(int nuevoID)
    {
        idHabilidadEquipada = nuevoID;
        enRecarga = false;
        Debug.Log("Nueva habilidad equipada: ID " + nuevoID);
    }

    // ==========================================
    // LÓGICA DE LAS HABILIDADES
    // ==========================================

    private IEnumerator RutinaDashFisico()
    {
        enRecarga = true;
        movJugador.puedeMoverse = false;

        Vector2 dirDash = movJugador.DireccionActual;
        if (dirDash == Vector2.zero) dirDash = Vector2.right;

        rb.linearVelocity = dirDash.normalized * fuerzaDashFisico;

        yield return new WaitForSeconds(duracionDashFisico);
        movJugador.puedeMoverse = true;

        yield return new WaitForSeconds(tiempoRecargaDashFisico);
        enRecarga = false;
    }

    private IEnumerator RutinaDashSuave()
    {
        enRecarga = true;
        movJugador.puedeMoverse = false;

        Vector2 dirDash = movJugador.DireccionActual;
        if (dirDash == Vector2.zero) dirDash = Vector2.right;

        if (saludJugador != null) saludJugador.EstablecerInvulnerabilidad(true);
        if (colJugador != null) colJugador.enabled = false;

        Vector2 posicionInicial = transform.position;
        Vector2 posicionDestino = posicionInicial + (dirDash.normalized * distanciaTeleport);

        RaycastHit2D hit = Physics2D.Raycast(posicionInicial, dirDash.normalized, distanciaTeleport, capaObstaculos);
        if (hit.collider != null)
        {
            posicionDestino = hit.point - (dirDash.normalized * 0.3f);
        }

        float tiempoPasado = 0f;
        while (tiempoPasado < duracionAnimacionDash)
        {
            tiempoPasado += Time.deltaTime;
            float porcentaje = tiempoPasado / duracionAnimacionDash;

            float curvaSuave = 1f - Mathf.Pow(1f - porcentaje, 3f);

            transform.position = Vector2.Lerp(posicionInicial, posicionDestino, curvaSuave);
            yield return null;
        }

        transform.position = posicionDestino;
        yield return new WaitForSeconds(0.05f);

        if (saludJugador != null) saludJugador.EstablecerInvulnerabilidad(false);
        if (colJugador != null) colJugador.enabled = true;

        movJugador.puedeMoverse = true;

        yield return new WaitForSeconds(tiempoRecargaTeleport);
        enRecarga = false;
    }

    // --- LOGS AÑADIDOS AQUÍ ABAJO ---

    private void UsarPocionConsumible()
    {
        if (cantidadPociones > 0)
        {
            if (saludJugador != null && saludJugador.CurrentHealth < saludJugador.MaxHealth)
            {
                saludJugador.Curar(curaConsumible);
                cantidadPociones--;

                // Mensaje en consola de la vida restante y pociones
                Debug.Log($"[Poción Consumible] Te curaste. Vida actual: {saludJugador.CurrentHealth}/{saludJugador.MaxHealth}. Pociones restantes: {cantidadPociones}");
            }
            else
            {
                Debug.Log("Vida al máximo, poción conservada.");
            }
        }
        else
        {
            Debug.Log("¡Te quedaste sin pociones!");
        }
    }

    private IEnumerator RutinaPocionCooldown()
    {
        if (saludJugador == null || saludJugador.CurrentHealth >= saludJugador.MaxHealth)
        {
            Debug.Log("Vida al máximo. Cancelado.");
            yield break;
        }

        enRecarga = true;
        saludJugador.Curar(curaCooldown);

        // Mensaje de uso
        Debug.Log($"[Poción Cooldown] Te curaste. Vida actual: {saludJugador.CurrentHealth}/{saludJugador.MaxHealth}. Empezando tiempo de recarga...");

        yield return new WaitForSeconds(tiempoRecargaPocion);
        enRecarga = false;

        // Mensaje de que ya se puede usar de nuevo
        Debug.Log("<color=green>¡La poción de cooldown está lista para usarse de nuevo!</color>");
    }
}