using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName = "PocionConsumible", menuName = "Habilidades/3. Pocion Consumible")]
public class PocionConsumibleSO : HabilidadSO
{
    public float cura = 30f;

    public override IEnumerator Ejecutar(HabilidadesJugador j)
    {
        if (j.cantidadPociones > 0 && j.saludJugador != null)
        {
            if (j.saludJugador.CurrentHealth >= j.saludJugador.MaxHealth)
            {
                Debug.Log("Vida al máximo. No se gasta la poción.");
                yield break;
            }

            j.saludJugador.Curar(cura);
            LanzarParticulas(j.transform, seguirJugador: true);
            j.cantidadPociones--;
            if (j.cantidadPociones <= 0) j.habilidadEquipada = null;
        }
        yield break;
    }
}