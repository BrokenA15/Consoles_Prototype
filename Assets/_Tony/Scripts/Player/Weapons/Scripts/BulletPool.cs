using System.Collections.Generic;
using UnityEngine;


public class BulletPool : MonoBehaviour
{
    [System.Serializable]
    private class WeaponBulletPool
    {
        public WeaponData weapon;
        public List<Bullet> bullets = new List<Bullet>();
    }
    
    [Header("Pool")]
    [SerializeField] private int initialPoolSize = 10;

    [Header("Boss")]
    [SerializeField] private GameObject bossBulletPrefab;
    [SerializeField] private int bossInitialPoolSize = 20;
    private EelBossHealth eelBossHealth;
    private List<Bullet> bossBullets = new List<Bullet>();

    private List<WeaponBulletPool> weaponPools = new List<WeaponBulletPool>();
    private WeaponData currentWeapon;


    private void Awake()
    {
        CreateInitialBossPool();
    }

    public void SetEelBossHealth(EelBossHealth health)
    {
        eelBossHealth = health;
    }

    public EelBossHealth GetEelBossHealth()
    {
        return eelBossHealth;
    }

    private void CreateInitialBossPool()
    {
        for (int i = 0; i < bossInitialPoolSize; i++)
        {
            CreateBossBullet();
        }
    }

    private Bullet CreateBossBullet()
    {
        if (bossBulletPrefab == null)
        {
            Debug.LogError("No hay un Boss Bullet Prefab asignado en BulletPool.");
            return null;
        }

        GameObject bulletObject = Instantiate(
            bossBulletPrefab,
            transform
        );

        Bullet bullet = bulletObject.GetComponent<Bullet>();

        if (bullet == null)
        {
            Debug.LogError(
                "El Boss Bullet Prefab no tiene el componente Bullet."
            );

            Destroy(bulletObject);
            return null;
        }

        bullet.SetPool(this);

        bulletObject.SetActive(false);

        bossBullets.Add(bullet);

        return bullet;
    }

    public Bullet GetBossBullet()
    {
        foreach (Bullet bullet in bossBullets)
        {
            if (!bullet.gameObject.activeInHierarchy)
            {
                return bullet;
            }
        }

        return CreateBossBullet();
    }

    public void SetWeapon(WeaponData weapon)
    {
        if (weapon == null)
        {
            Debug.LogWarning("Se intentó asignar un WeaponData vacío.");
            return;
        }

        currentWeapon = weapon;

        GetOrCreateWeaponPool(weapon);
    }
    
    public Bullet GetBullet()
    {
        if (currentWeapon == null)
        {
            Debug.LogWarning("BulletPool no tiene un arma asignada.");
            return null;
        }

        WeaponBulletPool pool = GetOrCreateWeaponPool(currentWeapon);

      
        foreach (Bullet bullet in pool.bullets)
        {
            if (!bullet.gameObject.activeInHierarchy)
            {
                return bullet;
            }
        }
        return CreateBullet(pool);
    }

    private WeaponBulletPool GetOrCreateWeaponPool(WeaponData weapon)
    {
        foreach (WeaponBulletPool pool in weaponPools)
        {
            if (pool.weapon == weapon)
            {
                return pool;
            }
        }

        WeaponBulletPool newPool = new WeaponBulletPool();
        newPool.weapon = weapon;

        weaponPools.Add(newPool);
        
        CreateInitialPool(newPool);

        return newPool;
    }
    
    private void CreateInitialPool(WeaponBulletPool pool)
    {
        for (int i = 0; i < initialPoolSize; i++)
        {
            CreateBullet(pool);
        }
    }
    
    private Bullet CreateBullet(WeaponBulletPool pool)
    {
        if (pool.weapon.bulletPrefab == null)
        {
            Debug.LogError(
                "El WeaponData '" +
                pool.weapon.weaponName +
                "' no tiene un Bullet Prefab asignado."
            );

            return null;
        }

        GameObject bulletObject = Instantiate(
            pool.weapon.bulletPrefab,
            transform
        );

        Bullet bullet = bulletObject.GetComponent<Bullet>();

        if (bullet == null)
        {
            Debug.LogError(
                "El prefab de bala del arma '" +
                pool.weapon.weaponName +
                "' no tiene el componente Bullet."
            );

            Destroy(bulletObject);
            return null;
        }

        bullet.SetPool(this);
        bulletObject.SetActive(false);
        pool.bullets.Add(bullet);
        return bullet;
    }
    
    public void ReturnBullet(Bullet bullet)
    {
        bullet.gameObject.SetActive(false);
    }
}
