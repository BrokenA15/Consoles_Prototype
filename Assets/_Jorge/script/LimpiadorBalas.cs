using UnityEngine;

public class LimpiadorDeBalas : MonoBehaviour
{
    [Tooltip("Selecciona la capa donde están las balas enemigas")]
    public LayerMask capaBalasEnemigas;

    private void OnTriggerEnter2D(Collider2D col)
    {
        // Comprueba si el objeto que acaba de tocar está en la capa de las balas
        if (((1 << col.gameObject.layer) & capaBalasEnemigas) != 0)
        {
            // Apagamos la bala para que regrese al Object Pool en lugar de destruirla
            col.gameObject.SetActive(false);
        }
    }
}