using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName = "DashFisico", menuName = "Habilidades/1. Dash Fisico")]
public class DashFisicoSO : HabilidadSO
{
    public float fuerzaDash = 25f;
    public float duracionDash = 0.15f;

    public override IEnumerator Ejecutar(HabilidadesJugador j)
    {
        if (j.movJugador != null) j.movJugador.puedeMoverse = false;
        Vector2 dirDash = (j.movJugador != null && j.movJugador.DireccionActual != Vector2.zero) ? j.movJugador.DireccionActual : Vector2.right;

        float anguloOpuesto = Mathf.Atan2(-dirDash.y, -dirDash.x) * Mathf.Rad2Deg;
        Quaternion rotacionPolvo = Quaternion.Euler(0f, 0f, anguloOpuesto);
        ParticleSystem polvo = LanzarParticulas(j.transform, seguirJugador: true, rotacion: rotacionPolvo);

        if (j.rb != null) j.rb.linearVelocity = dirDash.normalized * fuerzaDash;
        yield return new WaitForSeconds(duracionDash);

        DetenerParticulas(polvo);
        if (j.movJugador != null) j.movJugador.puedeMoverse = true;
    }
}