using UnityEngine;

public class EscudoLimpiaBalas : MonoBehaviour
{
    [Tooltip("Selecciona la capa donde están las balas enemigas")]
    public LayerMask capaBalasEnemigas;

    private void OnTriggerEnter2D(Collider2D col)
    {
        // Comprueba si el objeto que acaba de tocar está en la capa de las balas
        if (((1 << col.gameObject.layer) & capaBalasEnemigas) != 0)
        {
            // Destruye la bala al entrar en contacto con el escudo
            Destroy(col.gameObject);
        }
    }
}