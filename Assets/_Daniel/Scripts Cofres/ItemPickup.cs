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
          
            PlayerWeaponManager1 playerWeapon = collision.GetComponent<PlayerWeaponManager1>();

           
            if (playerWeapon == null)
            {
                playerWeapon = collision.GetComponentInParent<PlayerWeaponManager1>();
            }

            if (playerWeapon != null && weaponData != null)
            {
                playerWeapon.EquipWeapon(weaponData);

                Debug.Log($"¡Recogiste {weaponData.weaponName}!");
                Destroy(gameObject);
            }
        }
    }
}