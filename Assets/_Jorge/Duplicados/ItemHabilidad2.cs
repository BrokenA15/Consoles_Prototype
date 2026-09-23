using UnityEngine;

public class ItemHabilidad2 : MonoBehaviour
{
    [Header("Configuración del Ítem")]
    [Tooltip("¿Qué ID de habilidad dará este objeto? (1 = Dash Físico, 2 = Dash Invulnerable Suave, 3 = Poción Consumible, 4 = Poción Cooldown)")]
    public int idQueOtorga = 1;

    [Tooltip("Tiempo en segundos antes de que el jugador pueda recogerlo (evita que se recoja instantáneamente al salir del cofre)")]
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

        // 1. Verificamos si el objeto que nos tocó tiene la etiqueta "Player"
        if (collision.CompareTag("Player"))
        {
            // 2. Buscamos el script HabilidadesJugador2 en el jugador (o en su padre)
            HabilidadesJugador2 habilidades = collision.GetComponent<HabilidadesJugador2>();

            if (habilidades == null)
            {
                habilidades = collision.GetComponentInParent<HabilidadesJugador2>();
            }

            if (habilidades != null)
            {
                // 3. Le ordenamos al jugador que se equipe este nuevo ID
                habilidades.EquiparHabilidad(idQueOtorga);

                Debug.Log($"¡Habilidad ID {idQueOtorga} recogida!");

                // 4. Destruimos el objeto recolectable del piso
                Destroy(gameObject);
            }
        }
    }
}