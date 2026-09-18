using UnityEngine;

public class PlayerWeaponManager2 : MonoBehaviour
{
    [Header("Configuración")]
    [SerializeField] private WeaponData currentWeapon;
    
    // Referencia al script de disparos que también actualizaremos con el sufijo 2
    private PlayerShoot2 playerShoot;

    public WeaponData CurrentWeapon => currentWeapon;
    public bool HasWeapon => currentWeapon != null;

    private void Awake()
    {
        playerShoot = GetComponent<PlayerShoot2>();
    }

    private void Start()
    {
        // Al iniciar el juego, el jugador no tiene arma, por lo que desactivamos el disparo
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
        Debug.Log("¡Nueva arma equipada!: " + currentWeapon.weaponName);

        if (playerShoot != null)
        {
            playerShoot.SetWeapon(currentWeapon);
            playerShoot.enabled = true; // Habilita el disparo al recoger la primera arma
        }
    }
}