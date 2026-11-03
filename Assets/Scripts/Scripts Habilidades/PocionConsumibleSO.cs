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
            // VERIFICAMOS: Si la vida ya está al máximo, cancelamos el uso de la poción.
            if (j.saludJugador.CurrentHealth >= j.saludJugador.MaxHealth)
            {
                Debug.Log("Vida al máximo. No se gasta la poción.");
                yield break;
            }

            // Si le falta vida, curamos y restamos 1 poción.
            j.saludJugador.Curar(cura);
            j.cantidadPociones--;
            if (j.cantidadPociones <= 0) j.habilidadEquipada = null;
        }
        yield break;
    }
}