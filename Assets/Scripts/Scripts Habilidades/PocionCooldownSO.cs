using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName = "PocionCooldown", menuName = "Habilidades/4. Pocion Cooldown")]
public class PocionCooldownSO : HabilidadSO
{
    public float cura = 20f;

    public override IEnumerator Ejecutar(HabilidadesJugador j)
    {
        if (j.saludJugador != null)
        {
            // VERIFICAMOS: Si la vida ya está al máximo, cancelamos la curación.
            if (j.saludJugador.CurrentHealth >= j.saludJugador.MaxHealth)
            {
                Debug.Log("Vida al máximo. Habilidad cancelada.");
                yield break;
            }

            // Si le falta vida, curamos.
            j.saludJugador.Curar(cura);
        }
        yield break;
    }
}