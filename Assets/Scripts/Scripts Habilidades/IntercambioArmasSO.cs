using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName = "IntercambioArmas", menuName = "Habilidades/5. Intercambio Armas")]
public class IntercambioArmasSO : HabilidadSO
{
    public override IEnumerator Ejecutar(HabilidadesJugador j)
    {
        j.IntercambiarArma();
        LanzarParticulas(j.transform, seguirJugador: true);
        yield break;
    }
}