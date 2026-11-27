using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName = "BuffDaño", menuName = "Habilidades/8. Buff Daño")]
public class BuffDanoSO : HabilidadSO
{
    public float multiplicador = 1.5f;
    public float duracion = 5f;

    public override IEnumerator Ejecutar(HabilidadesJugador j)
    {
        j.multiplicadorDanoActual = multiplicador;
        ParticleSystem aura = LanzarParticulas(j.transform, seguirJugador: true);

        yield return new WaitForSeconds(duracion);

        j.multiplicadorDanoActual = 1f;
        DetenerParticulas(aura);
    }
}