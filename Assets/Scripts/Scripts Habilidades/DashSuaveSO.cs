using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName = "DashSuave", menuName = "Habilidades/2. Dash Suave")]
public class DashSuaveSO : HabilidadSO
{
    public float distanciaTeleport = 4f;
    public float duracionAnimacion = 0.15f;

    [Header("Configuración Fantasma")]
    public string nombreCapaDash = "JugadorDash";

    public override IEnumerator Ejecutar(HabilidadesJugador j)
    {
        if (j.movJugador != null) j.movJugador.puedeMoverse = false;
        Vector2 dirDash = (j.movJugador != null && j.movJugador.DireccionActual != Vector2.zero) ? j.movJugador.DireccionActual : Vector2.right;

        int capaOriginal = j.gameObject.layer;
        j.gameObject.layer = LayerMask.NameToLayer(nombreCapaDash);

        if (j.saludJugador != null) j.saludJugador.SetInvulnerable(true);

        float zJugador = j.transform.position.z;
        Vector2 posInicial = j.transform.position;
        Vector2 posDestino = posInicial + (dirDash.normalized * distanciaTeleport);

        RaycastHit2D hit = Physics2D.Raycast(posInicial, dirDash.normalized, distanciaTeleport, j.capaObstaculos);
        if (hit.collider != null) posDestino = hit.point - (dirDash.normalized * 0.3f);

        // Bomba de humo en la posición de salida
        LanzarParticulasEnPosicion(new Vector3(posInicial.x, posInicial.y, zJugador));

        float tiempo = 0f;
        while (tiempo < duracionAnimacion)
        {
            tiempo += Time.deltaTime;
            float curva = 1f - Mathf.Pow(1f - (tiempo / duracionAnimacion), 3f);

            if (j.rb != null)
            {
                j.rb.MovePosition(Vector2.Lerp(posInicial, posDestino, curva));
            }
            else
            {
                j.transform.position = Vector2.Lerp(posInicial, posDestino, curva);
            }

            yield return null;
        }

        if (j.rb != null) j.rb.MovePosition(posDestino);
        else j.transform.position = posDestino;

        // Bomba de humo en la posición de llegada
        LanzarParticulasEnPosicion(new Vector3(posDestino.x, posDestino.y, zJugador));

        yield return new WaitForSeconds(0.05f);

        j.gameObject.layer = capaOriginal;
        if (j.saludJugador != null) j.saludJugador.SetInvulnerable(false);
        if (j.movJugador != null) j.movJugador.puedeMoverse = true;
    }
}