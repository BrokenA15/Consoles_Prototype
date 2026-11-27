using UnityEngine;

public class LimpiadorDeBalas : MonoBehaviour
{
    [Tooltip("Selecciona la capa donde están las balas enemigas")]
    public LayerMask capaBalasEnemigas;

    private void OnTriggerEnter2D(Collider2D col)
    {
        
        if (((1 << col.gameObject.layer) & capaBalasEnemigas) != 0)
        {
            
            col.gameObject.SetActive(false);
        }
    }
}