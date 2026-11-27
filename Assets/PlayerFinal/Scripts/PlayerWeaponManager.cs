using UnityEngine;

public class PlayerWeaponManager : MonoBehaviour
{
    [Header("Configuración")]
    [SerializeField] private WeaponData currentWeapon;

    private PlayerShoot playerShoot; 

    public WeaponData CurrentWeapon => currentWeapon;
    public bool HasWeapon => currentWeapon != null;

    private void Awake()
    {
        playerShoot = GetComponent<PlayerShoot>(); 
    }

    private void Start()
    {
        if (playerShoot != null) 
        {
            if (currentWeapon == null)
            {
                playerShoot.enabled = false; 
            }
            else
            {
                playerShoot.SetWeapon(currentWeapon); 
                BestiaryManager.Instance?.DiscoverWeapon(currentWeapon);
                playerShoot.enabled = true; 
            }
        }
    }

    public void EquipWeapon(WeaponData newWeapon)
    {
        if (newWeapon == null) return;

        currentWeapon = newWeapon;
        BestiaryManager.Instance?.DiscoverWeapon(currentWeapon);

        if (playerShoot != null) 
        {
            playerShoot.enabled = true; 
            playerShoot.SetWeapon(currentWeapon); 
        }
    }

    public WeaponData IntercambiarConSecundaria(WeaponData armaEntrante)
    {
        if (armaEntrante == null) return currentWeapon;

        WeaponData armaSaliente = currentWeapon;
        currentWeapon = armaEntrante;

        if (playerShoot != null) 
        {
            playerShoot.enabled = true; 
            playerShoot.SetWeapon(currentWeapon); 
        }

        Debug.Log($"<color=green>[SWAP] En mano: {currentWeapon.name} | Guardada en bolsillo: {(armaSaliente != null ? armaSaliente.name : "Ninguna")}</color>");
        return armaSaliente;
    }
}