using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName = "BuffVelocidad", menuName = "Habilidades/9. Buff Velocidad")]
public class BuffVelocidadSO : HabilidadSO
{
    public float multiplicador = 2f;
    public float duracion = 8f;

    public override IEnumerator Ejecutar(HabilidadesJugador j)
    {
        if (j.movJugador == null) yield break;

        j.movJugador.velocidadBase = j.velocidadOriginal * multiplicador;
        ParticleSystem estela = LanzarParticulas(j.transform, seguirJugador: true);

        yield return new WaitForSeconds(duracion);

        j.movJugador.velocidadBase = j.velocidadOriginal;
        DetenerParticulas(estela);
    }
}