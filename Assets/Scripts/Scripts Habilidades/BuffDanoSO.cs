using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName = "BuffDa�o", menuName = "Habilidades/8. Buff Da�o")]
public class BuffDanoSO : HabilidadSO
{
    public float multiplicador = 1.5f;
    public float duracion = 5f;

    public override IEnumerator Ejecutar(HabilidadesJugador j)
    {
        j.multiplicadorDanoActual = multiplicador;
        yield return new WaitForSeconds(duracion);
        j.multiplicadorDanoActual = 1f;
    }
}