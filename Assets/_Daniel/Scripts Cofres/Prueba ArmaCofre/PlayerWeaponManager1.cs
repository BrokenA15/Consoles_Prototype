using UnityEngine;

[RequireComponent(typeof(PlayerShoot1))]
public class PlayerWeaponManager1 : MonoBehaviour
{
    private PlayerShoot1 playerShoot;

    private void Awake()
    {
        playerShoot = GetComponent<PlayerShoot1>();
    }

    public void EquipWeapon(WeaponData newWeapon)
    {
        if (newWeapon == null) return;

        if (playerShoot != null)
        {
            playerShoot.SetWeapon(newWeapon);
        }
    }

   
    public WeaponData CurrentWeapon => playerShoot != null ? playerShoot.CurrentWeapon : null;
}