using UnityEngine;

public class ItemHabilidad : MonoBehaviour
{
    [Header("Configuración del Ítem")]
    [Tooltip("Arrastra aquí el ScriptableObject de la habilidad que otorgará este ítem")]
    public HabilidadSO habilidadQueOtorga; // <--- Cambiado de 'int' a 'HabilidadSO'

    [Tooltip("Tiempo en segundos antes de que el jugador pueda recogerlo")]
    public float pickupDelay = 0.5f;

    private bool canBePickedUp = false;

    private void Start()
    {
        canBePickedUp = false;
        Invoke(nameof(EnablePickup), pickupDelay);
    }

    private void EnablePickup()
    {
        canBePickedUp = true;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        TryPickup(collision);
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        TryPickup(collision);
    }

    private void TryPickup(Collider2D collision)
    {
        if (!canBePickedUp) return;

        if (collision.CompareTag("Player"))
        {
            HabilidadesJugador habilidades = collision.GetComponent<HabilidadesJugador>();

            if (habilidades == null)
            {
                habilidades = collision.GetComponentInParent<HabilidadesJugador>();
            }

            // Verificamos que el jugador tenga el script y que le hayamos asignado un ScriptableObject al ítem
            if (habilidades != null && habilidadQueOtorga != null)
            {
                // Le pasamos directamente el archivo ScriptableObject al jugador
                habilidades.EquiparHabilidad(habilidadQueOtorga);

                Debug.Log($"¡Habilidad {habilidadQueOtorga.nombreHabilidad} recogida!");
                Destroy(gameObject);
            }
            else if (habilidadQueOtorga == null)
            {
                Debug.LogWarning("Este ítem no tiene ninguna habilidad asignada en el Inspector.");
            }
        }
    }
}