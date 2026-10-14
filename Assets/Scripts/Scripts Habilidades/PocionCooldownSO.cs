using System.Collections;
using UnityEngine;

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