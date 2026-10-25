using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "NewWeapon", menuName = "Weapons/Weapon Data")]
public class WeaponData : ScriptableObject
{
    [Header("General")]
    public string localizationKey;
    public string weaponName;
    public Sprite weaponIcon; 
    public float fireRate = 0.2f;
    public float bulletSpeed = 10f;
    public float bulletLifetime = 3.5f;
    public float damage = 10f;
    public AudioClip shootSound;

    [Header("Loot")]
    public GameObject itemDropPrefab;

    [Header("Bullet")]
    public GameObject bulletPrefab;

    [Header("Shoot Pattern")]
    public ShootPattern shootPattern;

    [Header("Bullet Behaviors")]
    public List<BulletBehaviorData> bulletBehaviors = new List<BulletBehaviorData>();
}
