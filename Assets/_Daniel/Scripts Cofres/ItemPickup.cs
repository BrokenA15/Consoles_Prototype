using UnityEngine;

public class ItemPickup : MonoBehaviour
{
    [Header("Configuración")]
    public WeaponData weaponData;
    [Tooltip("Tiempo en segundos antes de que el jugador pueda recogerlo")]
    public float pickupDelay = 0.5f;

    private bool canBePickedUp = false;

    private void Start()
    {
        // Bloquea la recolección al nacer y activa la espera
        canBePickedUp = false;
        Invoke(nameof(EnablePickup), pickupDelay);
    }

    private void EnablePickup()
    {
        canBePickedUp = true;
    }

    public void Setup(WeaponData data)
    {
        weaponData = data;
    }

    // Evaluamos tanto si entra como si se queda parado encima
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
        // Si no ha pasado el medio segundo de inmunidad, no lo destruye ni lo recoge
        if (!canBePickedUp) return;

        if (collision.CompareTag("Player"))
        {
            PlayerWeaponManager playerWeapon = collision.GetComponent<PlayerWeaponManager>();

            if (playerWeapon != null && weaponData != null)
            {
                playerWeapon.EquipWeapon(weaponData);

                // Efecto visual o log para confirmar recolección
                Debug.Log($"¡Recogiste {weaponData.weaponName}!");
                Destroy(gameObject);
            }
        }
    }
}