using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName = "EscudoArea", menuName = "Habilidades/7. Escudo Area")]
public class EscudoAreaSO : HabilidadSO
{
    public GameObject prefabEscudo;
    public float duracionEscudo = 5f;

    public override IEnumerator Ejecutar(HabilidadesJugador j)
    {
        if (prefabEscudo == null) yield break;

        GameObject escudo = Instantiate(prefabEscudo, j.transform.position, Quaternion.identity);
        Collider2D colEscudo = escudo.GetComponent<Collider2D>();

        if (colEscudo != null && j.colJugador != null) Physics2D.IgnoreCollision(j.colJugador, colEscudo, true);

        Destroy(escudo, duracionEscudo);
        yield break;
    }
}