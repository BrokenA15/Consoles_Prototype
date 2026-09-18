using UnityEngine;

public class MeleeLimpiaBalas : MonoBehaviour
{
    [Tooltip("Selecciona la capa donde están las balas enemigas")]
    public LayerMask capaBalasEnemigas;

    // Esta función usa la forma exacta de tu BoxCollider2D
    private void OnTriggerEnter2D(Collider2D col)
    {
        // Comprueba si el objeto que acaba de tocar está en la capa de balas
        if (((1 << col.gameObject.layer) & capaBalasEnemigas) != 0)
        {
            Destroy(col.gameObject);
        }
    }
}