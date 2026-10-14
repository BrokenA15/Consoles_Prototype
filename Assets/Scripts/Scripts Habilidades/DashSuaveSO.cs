using System.Collections;
using UnityEngine;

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