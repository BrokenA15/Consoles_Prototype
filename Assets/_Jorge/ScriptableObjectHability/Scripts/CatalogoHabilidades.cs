using System.Collections;
using UnityEngine;

// ==========================================
// 1. DASH FÍSICO
// ==========================================
[CreateAssetMenu(fileName = "DashFisico", menuName = "Habilidades/1. Dash Fisico")]
public class DashFisicoSO : HabilidadSO
{
    public float fuerzaDash = 25f;
    public float duracionDash = 0.15f;

    public override IEnumerator Ejecutar(HabilidadesJugador j)
    {
        if (j.movJugador != null) j.movJugador.puedeMoverse = false;
        Vector2 dirDash = (j.movJugador != null && j.movJugador.DireccionActual != Vector2.zero) ? j.movJugador.DireccionActual : Vector2.right;

        if (j.rb != null) j.rb.linearVelocity = dirDash.normalized * fuerzaDash;
        yield return new WaitForSeconds(duracionDash);

        if (j.movJugador != null) j.movJugador.puedeMoverse = true;
    }
}

// ==========================================
// 2. DASH SUAVE (TELEPORT)
// ==========================================
[CreateAssetMenu(fileName = "DashSuave", menuName = "Habilidades/2. Dash Suave")]
public class DashSuaveSO : HabilidadSO
{
    public float distanciaTeleport = 4f;
    public float duracionAnimacion = 0.15f;

    public override IEnumerator Ejecutar(HabilidadesJugador j)
    {
        if (j.movJugador != null) j.movJugador.puedeMoverse = false;
        Vector2 dirDash = (j.movJugador != null && j.movJugador.DireccionActual != Vector2.zero) ? j.movJugador.DireccionActual : Vector2.right;

        if (j.saludJugador != null) j.saludJugador.EstablecerInvulnerabilidad(true);
        if (j.colJugador != null) j.colJugador.enabled = false;

        Vector2 posInicial = j.transform.position;
        Vector2 posDestino = posInicial + (dirDash.normalized * distanciaTeleport);

        RaycastHit2D hit = Physics2D.Raycast(posInicial, dirDash.normalized, distanciaTeleport, j.capaObstaculos);
        if (hit.collider != null) posDestino = hit.point - (dirDash.normalized * 0.3f);

        float tiempo = 0f;
        while (tiempo < duracionAnimacion)
        {
            tiempo += Time.deltaTime;
            float curva = 1f - Mathf.Pow(1f - (tiempo / duracionAnimacion), 3f);
            j.transform.position = Vector2.Lerp(posInicial, posDestino, curva);
            yield return null;
        }

        j.transform.position = posDestino;
        yield return new WaitForSeconds(0.05f);

        if (j.saludJugador != null) j.saludJugador.EstablecerInvulnerabilidad(false);
        if (j.colJugador != null) j.colJugador.enabled = true;
        if (j.movJugador != null) j.movJugador.puedeMoverse = true;
    }
}

// ==========================================
// 3. POCIÓN CONSUMIBLE (Cantidades Limitadas)
// ==========================================
[CreateAssetMenu(fileName = "PocionConsumible", menuName = "Habilidades/3. Pocion Consumible")]
public class PocionConsumibleSO : HabilidadSO
{
    public float cura = 30f;

    public override IEnumerator Ejecutar(HabilidadesJugador j)
    {
        if (j.cantidadPociones > 0 && j.saludJugador != null)
        {
            j.saludJugador.Curar(cura);
            j.cantidadPociones--;
            if (j.cantidadPociones <= 0) j.habilidadEquipada = null; // Se desequipa si se acaban
        }
        yield break; // Termina instantáneo
    }
}

// ==========================================
// 4. POCIÓN CON COOLDOWN (Infinita)
// ==========================================
[CreateAssetMenu(fileName = "PocionCooldown", menuName = "Habilidades/4. Pocion Cooldown")]
public class PocionCooldownSO : HabilidadSO
{
    public float cura = 20f;

    public override IEnumerator Ejecutar(HabilidadesJugador j)
    {
        if (j.saludJugador != null) j.saludJugador.Curar(cura);
        yield break;
    }
}

// ==========================================
// 5. INTERCAMBIO DE ARMAS
// ==========================================
[CreateAssetMenu(fileName = "IntercambioArmas", menuName = "Habilidades/5. Intercambio Armas")]
public class IntercambioArmasSO : HabilidadSO
{
    public override IEnumerator Ejecutar(HabilidadesJugador j)
    {
        j.IntercambiarArma();
        yield break;
    }
}

// ==========================================
// 6. MELEE LIMPIADOR
// ==========================================
[CreateAssetMenu(fileName = "MeleeLimpiador", menuName = "Habilidades/6. Melee Limpiador")]
public class MeleeLimpiadorSO : HabilidadSO
{
    public GameObject prefabEfectoMelee;
    public float duracionSwing = 0.2f;

    public override IEnumerator Ejecutar(HabilidadesJugador j)
    {
        // Seguro: Si no hay arma equipada, se cancela la habilidad
        if (j.scriptDisparo == null || j.scriptDisparo.CurrentWeapon == null)
        {
            yield break;
        }

        if (prefabEfectoMelee == null) yield break;

        // Buscamos el punto de disparo directamente del script de disparo del jugador
        Transform puntoDisparo = j.scriptDisparo.transform.Find("ShootPoint");
        if (puntoDisparo == null) puntoDisparo = j.transform;

        GameObject efecto = Instantiate(prefabEfectoMelee, puntoDisparo.position, Quaternion.identity, j.transform);
        float tiempo = 0f;

        while (tiempo < duracionSwing)
        {
            if (efecto == null) break;
            tiempo += Time.deltaTime;
            float t = tiempo / duracionSwing;
            float anguloAnimado = Mathf.Lerp(90f, -90f, t);

            efecto.transform.position = puntoDisparo.position;
            efecto.transform.rotation = Quaternion.Euler(0, 0, puntoDisparo.eulerAngles.z + anguloAnimado + 180f);
            yield return null;
        }

        if (efecto != null) Destroy(efecto);
    }
}

// ==========================================
// 7. ESCUDO DE ÁREA
// ==========================================
[CreateAssetMenu(fileName = "EscudoArea", menuName = "Habilidades/7. Escudo Area")]
public class EscudoAreaSO : HabilidadSO
{
    public GameObject prefabEscudo;
    public float duracionEscudo = 5f;

    public override IEnumerator Ejecutar(HabilidadesJugador j)
    {
        if (prefabEscudo == null) yield break;

        GameObject escudo = Instantiate(prefabEscudo, j.transform.position, Quaternion.identity);
        Collider2D colEscudo = escudo.GetComponent<Collider2D>();

        if (colEscudo != null && j.colJugador != null) Physics2D.IgnoreCollision(j.colJugador, colEscudo, true);

        Destroy(escudo, duracionEscudo);
        yield break; // El tiempo de recarga se encarga del resto
    }
}

// ==========================================
// 8. BUFF DE DAÑO
// ==========================================
[CreateAssetMenu(fileName = "BuffDaño", menuName = "Habilidades/8. Buff Daño")]
public class BuffDañoSO : HabilidadSO
{
    public float multiplicador = 1.5f;
    public float duracion = 5f;

    public override IEnumerator Ejecutar(HabilidadesJugador j)
    {
        j.multiplicadorDañoActual = multiplicador;
        yield return new WaitForSeconds(duracion);
        j.multiplicadorDañoActual = 1f;
    }
}

// ==========================================
// 9. BUFF DE VELOCIDAD
// ==========================================
[CreateAssetMenu(fileName = "BuffVelocidad", menuName = "Habilidades/9. Buff Velocidad")]
public class BuffVelocidadSO : HabilidadSO
{
    public float multiplicador = 2f;
    public float duracion = 8f;

    public override IEnumerator Ejecutar(HabilidadesJugador j)
    {
        if (j.movJugador == null) yield break;

        j.movJugador.velocidadBase = j.velocidadOriginal * multiplicador;
        yield return new WaitForSeconds(duracion);
        j.movJugador.velocidadBase = j.velocidadOriginal;
    }
}