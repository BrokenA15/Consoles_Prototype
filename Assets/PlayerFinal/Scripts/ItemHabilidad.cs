using UnityEngine;

public class ItemHabilidad : MonoBehaviour
{
    [Header("Configuración del Ítem")]
    public HabilidadSO habilidadQueOtorga;
    public float pickupDelay = 0.5f;
    private bool canBePickedUp = false;

    private void Start()
    {
        canBePickedUp = false;
        Invoke(nameof(EnablePickup), pickupDelay);
    }

    private void EnablePickup() { canBePickedUp = true; }

    private void OnTriggerEnter2D(Collider2D collision) { TryPickup(collision); }
    private void OnTriggerStay2D(Collider2D collision) { TryPickup(collision); }

    private void TryPickup(Collider2D collision)
    {
        if (!canBePickedUp) return;

        if (collision.CompareTag("Player"))
        {
            HabilidadesJugador habilidades = collision.GetComponent<HabilidadesJugador>();
            if (habilidades == null) habilidades = collision.GetComponentInParent<HabilidadesJugador>();

            if (habilidades != null && habilidadQueOtorga != null)
            {
                habilidades.EquiparHabilidad(habilidadQueOtorga);
                Debug.Log($"¡Habilidad {habilidadQueOtorga.nombreHabilidad} recogida!");

                // ELIMINAMOS LA LLAMADA AL NPC AQUÍ. AHORA SOLO HABLARÁ EL COFRE.
                Destroy(gameObject);
            }
        }
    }
}

