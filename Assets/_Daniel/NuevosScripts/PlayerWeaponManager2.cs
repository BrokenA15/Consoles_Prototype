using UnityEngine;

public class PlayerWeaponManager2 : MonoBehaviour
{
    [Header("Configuración")]
    [SerializeField] private WeaponData currentWeapon;

    private PlayerShoot2 playerShoot;

    public WeaponData CurrentWeapon => currentWeapon;
    public bool HasWeapon => currentWeapon != null;

    private void Awake()
    {
        playerShoot = GetComponent<PlayerShoot2>();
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
                playerShoot.enabled = true;
            }
        }
    }

    public void EquipWeapon(WeaponData newWeapon)
    {
        if (newWeapon == null) return;

        currentWeapon = newWeapon;
        Debug.Log("¡Arma equipada en mano!: " + currentWeapon.name);

        if (playerShoot != null)
        {
            playerShoot.enabled = true;
            playerShoot.SetWeapon(currentWeapon);
        }
    }

    // Método clave para la Habilidad 5: intercambia y retorna la que tenías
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