using System.Collections;
using UnityEngine;

public class HabilidadesJugador2 : MonoBehaviour
{
    [Header("Gestor de Habilidades")]
    [Tooltip("ID 0 = Sin Habilidad, 1 = Dash Físico, 2 = Dash Suave, 3 = Poción Consumible, 4 = Poción Cooldown")]
    public int idHabilidadEquipada = 0;
    private bool enRecarga = false;

    private Rigidbody2D rb;
    private MovimientoJugador movJugador;
    private PlayerHealth2 saludJugador;
    private Collider2D colJugador;

    [Header("ID 1 - Dash Físico")]
    public float fuerzaDashFisico = 25f;
    public float duracionDashFisico = 0.15f;
    public float tiempoRecargaDashFisico = 1f;

    [Header("ID 2 - Dash Invulnerable Suave")]
    public float distanciaTeleport = 4f;
    public float duracionAnimacionDash = 0.15f;
    public float tiempoRecargaTeleport = 1f;
    public LayerMask capaObstaculos;

    [Header("ID 3 - Poción Consumible")]
    public float curaConsumible = 30f;
    public int cantidadPociones = 3;

    [Header("ID 4 - Poción con Cooldown")]
    public float curaCooldown = 20f;
    public float tiempoRecargaPocion = 8f;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        movJugador = GetComponent<MovimientoJugador>();
        saludJugador = GetComponent<PlayerHealth2>();
        colJugador = GetComponent<Collider2D>();
    }

    public void UsarHabilidad()
    {
        if (idHabilidadEquipada <= 0) return;

        if (enRecarga && idHabilidadEquipada != 3) return;

        switch (idHabilidadEquipada)
        {
            case 1: StartCoroutine(RutinaDashFisico()); break;
            case 2: StartCoroutine(RutinaDashSuave()); break;
            case 3: UsarPocionConsumible(); break;
            case 4: StartCoroutine(RutinaPocionCooldown()); break;
        }
    }

    public void EquiparHabilidad(int nuevoID)
    {
        idHabilidadEquipada = nuevoID;
        enRecarga = false;
        Debug.Log($"<color=cyan>¡Habilidad ID {nuevoID} equipada!</color>");
    }

    private IEnumerator RutinaDashFisico()
    {
        enRecarga = true;
        if (movJugador != null) movJugador.puedeMoverse = false;

        Vector2 dirDash = (movJugador != null && movJugador.DireccionActual != Vector2.zero)
                          ? movJugador.DireccionActual : Vector2.right;

        if (rb != null) rb.linearVelocity = dirDash.normalized * fuerzaDashFisico;

        yield return new WaitForSeconds(duracionDashFisico);

        if (movJugador != null) movJugador.puedeMoverse = true;
        yield return new WaitForSeconds(tiempoRecargaDashFisico);
        enRecarga = false;
    }

    private IEnumerator RutinaDashSuave()
    {
        enRecarga = true;
        if (movJugador != null) movJugador.puedeMoverse = false;

        Vector2 dirDash = (movJugador != null && movJugador.DireccionActual != Vector2.zero)
                          ? movJugador.DireccionActual : Vector2.right;

        if (saludJugador != null) saludJugador.EstablecerInvulnerabilidad(true);
        if (colJugador != null) colJugador.enabled = false;

        Vector2 posicionInicial = transform.position;
        Vector2 posicionDestino = posicionInicial + (dirDash.normalized * distanciaTeleport);

        RaycastHit2D hit = Physics2D.Raycast(posicionInicial, dirDash.normalized, distanciaTeleport, capaObstaculos);
        if (hit.collider != null) posicionDestino = hit.point - (dirDash.normalized * 0.3f);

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
        if (cantidadPociones > 0 && saludJugador != null)
        {
            saludJugador.Curar(curaConsumible);
            cantidadPociones--;
            if (cantidadPociones <= 0) idHabilidadEquipada = 0;
        }
    }

    private IEnumerator RutinaPocionCooldown()
    {
        if (saludJugador == null) yield break;

        enRecarga = true;
        saludJugador.Curar(curaCooldown);
        yield return new WaitForSeconds(tiempoRecargaPocion);
        enRecarga = false;
    }
}