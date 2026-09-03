using UnityEngine;

public class PlayerWeaponManager : MonoBehaviour
{
    [Header("Arma Equipada")]
    public WeaponData currentWeapon;

    public void EquipWeapon(WeaponData newWeapon)
    {
        currentWeapon = newWeapon;
        Debug.Log("¡Nueva arma equipada!: " + currentWeapon.weaponName);

        // Aquí conectarás tu sistema de disparo para actualizar el daño, cadencia y patrones
    }
}