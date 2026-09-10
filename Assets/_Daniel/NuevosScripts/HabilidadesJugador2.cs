using System.Collections;
using UnityEngine;

public class HabilidadesJugador2 : MonoBehaviour
{
    [Header("Gestor de Habilidades")]
    [Tooltip("ID 0 = Sin Habilidad (Desarmado), 1 = Dash Físico, 2 = Dash Invulnerable Suave, 3 = Poción Consumible, 4 = Poción Cooldown")]
    public int idHabilidadEquipada = 0; 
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
        AsignarReferencias();
    }

    private void AsignarReferencias()
    {
        if (rb == null) rb = GetComponent<Rigidbody2D>();
        if (movJugador == null) movJugador = GetComponent<MovimientoJugador>();
        if (saludJugador == null) saludJugador = GetComponent<PlayerHealth>();
        if (colJugador == null) colJugador = GetComponent<Collider2D>();
    }

    public void UsarHabilidad()
    {
        AsignarReferencias(); // Asegurar referencias frescas

        Debug.Log($"<color=yellow>[Intentando usar habilidad] ID Actual: {idHabilidadEquipada} | En recarga: {enRecarga}</color>");

        if (idHabilidadEquipada <= 0)
        {
            Debug.LogWarning("El jugador NO puede usar la habilidad porque el ID es 0 (Sin habilidad equipada).");
            return;
        }

        if (enRecarga && idHabilidadEquipada != 3)
        {
            Debug.Log("La habilidad está en cooldown.");
            return;
        }

        switch (idHabilidadEquipada)
        {
            case 1: 
                Debug.Log(">>> Activando Dash Físico <<<");
                StartCoroutine(RutinaDashFisico()); 
                break;
            case 2: 
                Debug.Log(">>> Activando Dash Suave <<<");
                StartCoroutine(RutinaDashSuave()); 
                break;
            case 3: 
                UsarPocionConsumible(); 
                break;
            case 4: 
                StartCoroutine(RutinaPocionCooldown()); 
                break;
            default: 
                Debug.LogWarning("ID de habilidad desconocido: " + idHabilidadEquipada); 
                break;
        }
    }

    public void EquiparHabilidad(int nuevoID)
    {
        idHabilidadEquipada = nuevoID;
        enRecarga = false;
        Debug.Log($"<color=cyan>¡Habilidad ID {nuevoID} equipada con éxito!</color>");
    }

    // ==========================================
    // LÓGICA DE LAS HABILIDADES
    // ==========================================

    private IEnumerator RutinaDashFisico()
    {
        enRecarga = true;
        if (movJugador != null) movJugador.puedeMoverse = false;

        Vector2 dirDash = Vector2.right;
        if (movJugador != null && movJugador.DireccionActual != Vector2.zero)
        {
            dirDash = movJugador.DireccionActual;
        }

        if (rb != null)
        {
            rb.linearVelocity = dirDash.normalized * fuerzaDashFisico;
        }
        else
        {
            Debug.LogError("¡Falta el Rigidbody2D en el jugador para hacer el dash físico!");
        }

        yield return new WaitForSeconds(duracionDashFisico);
        
        if (movJugador != null) movJugador.puedeMoverse = true;

        yield return new WaitForSeconds(tiempoRecargaDashFisico);
        enRecarga = false;
    }

    private IEnumerator RutinaDashSuave()
    {
        enRecarga = true;
        if (movJugador != null) movJugador.puedeMoverse = false;

        Vector2 dirDash = Vector2.right;
        if (movJugador != null && movJugador.DireccionActual != Vector2.zero)
        {
            dirDash = movJugador.DireccionActual;
        }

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
        if (movJugador != null) movJugador.puedeMoverse = true;

        yield return new WaitForSeconds(tiempoRecargaTeleport);
        enRecarga = false;
    }

    private void UsarPocionConsumible()
    {
        if (cantidadPociones > 0)
        {
            if (saludJugador != null)
            {
                saludJugador.Curar(curaConsumible);
                cantidadPociones--;
                Debug.Log($"[Poción Consumible] Curación aplicada. Pociones restantes: {cantidadPociones}");
            }
            else
            {
                Debug.LogError("¡No se encontró el componente PlayerHealth en el jugador!");
            }
        }
        else
        {
            Debug.Log("¡Te quedaste sin pociones!");
        }
    }

    private IEnumerator RutinaPocionCooldown()
    {
        if (saludJugador == null)
        {
            Debug.LogError("¡No se encontró el componente PlayerHealth para curar!");
            yield break;
        }

        enRecarga = true;
        saludJugador.Curar(curaCooldown);

        Debug.Log("[Poción Cooldown] Curado. Iniciando tiempo de espera...");

        yield return new WaitForSeconds(tiempoRecargaPocion);
        enRecarga = false;

        Debug.Log("<color=green>¡Poción de cooldown lista de nuevo!</color>");
    }
}