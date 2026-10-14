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
            j.saludJugador.Curar(cura);
            j.cantidadPociones--;
            if (j.cantidadPociones <= 0) j.habilidadEquipada = null;
        }
        yield break;
    }
}