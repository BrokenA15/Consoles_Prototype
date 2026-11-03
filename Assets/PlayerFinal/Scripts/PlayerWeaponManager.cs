using UnityEngine;

public class PlayerWeaponManager : MonoBehaviour
{
    [Header("Configuración")]
    [SerializeField] private WeaponData currentWeapon;

    private PlayerShoot playerShoot; //[cite: 7]

    public WeaponData CurrentWeapon => currentWeapon;
    public bool HasWeapon => currentWeapon != null;

    private void Awake()
    {
        playerShoot = GetComponent<PlayerShoot>(); //[cite: 7]
    }

    private void Start()
    {
        if (playerShoot != null) //[cite: 7]
        {
            if (currentWeapon == null)
            {
                playerShoot.enabled = false; //[cite: 7]
            }
            else
            {
                playerShoot.SetWeapon(currentWeapon); //[cite: 7]
                BestiaryManager.Instance?.DiscoverWeapon(currentWeapon);
                playerShoot.enabled = true; //[cite: 7]
            }
        }
    }

    public void EquipWeapon(WeaponData newWeapon)
    {
        if (newWeapon == null) return;

        currentWeapon = newWeapon;
        BestiaryManager.Instance?.DiscoverWeapon(currentWeapon);

        if (playerShoot != null) //[cite: 7]
        {
            playerShoot.enabled = true; //[cite: 7]
            playerShoot.SetWeapon(currentWeapon); //[cite: 7]
        }
    }

    public WeaponData IntercambiarConSecundaria(WeaponData armaEntrante)
    {
        if (armaEntrante == null) return currentWeapon;

        WeaponData armaSaliente = currentWeapon;
        currentWeapon = armaEntrante;

        if (playerShoot != null) //[cite: 7]
        {
            playerShoot.enabled = true; //[cite: 7]
            playerShoot.SetWeapon(currentWeapon); //[cite: 7]
        }

        Debug.Log($"<color=green>[SWAP] En mano: {currentWeapon.name} | Guardada en bolsillo: {(armaSaliente != null ? armaSaliente.name : "Ninguna")}</color>");
        return armaSaliente;
    }
}