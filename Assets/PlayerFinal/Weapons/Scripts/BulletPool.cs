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
    private EelBossHealth _eelBossHealth;
    private List<Bullet> _bossBullets = new List<Bullet>();

    private List<WeaponBulletPool> _weaponPools = new List<WeaponBulletPool>();
    private WeaponData _currentWeapon;


    private void Awake()
    {
        CreateInitialBossPool();
    }

    public void SetEelBossHealth(EelBossHealth health)
    {
        _eelBossHealth = health;
    }

    public EelBossHealth GetEelBossHealth()
    {
        return _eelBossHealth;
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
        GameObject bulletObject = Instantiate(
            bossBulletPrefab, transform);

        Bullet bullet = bulletObject.GetComponent<Bullet>();
        bullet.SetPool(this);
        bulletObject.SetActive(false);
        _bossBullets.Add(bullet);

        return bullet;
    }

    public Bullet GetBossBullet()
    {
        foreach (Bullet bullet in _bossBullets)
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
        _currentWeapon = weapon;
        GetOrCreateWeaponPool(weapon);
    }
    
    public Bullet GetBullet()
    {
        WeaponBulletPool pool = GetOrCreateWeaponPool(_currentWeapon);
        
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
        foreach (WeaponBulletPool pool in _weaponPools)
        {
            if (pool.weapon == weapon)
            {
                return pool;
            }
        }

        WeaponBulletPool newPool = new WeaponBulletPool();
        newPool.weapon = weapon;
        _weaponPools.Add(newPool);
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
        GameObject bulletObject = Instantiate(
            pool.weapon.bulletPrefab, transform);

        Bullet bullet = bulletObject.GetComponent<Bullet>();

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
