using System.Collections.Generic;
using UnityEngine;


public class BulletPool : MonoBehaviour
{
    [Header("Pool")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private int initialPoolSize = 10;

    private List<Bullet> bullets = new List<Bullet>();

    private void Awake()
    {
        for (int i = 0; i < initialPoolSize; i++)
        {
            CreateBullet();
        }
    }

    private Bullet CreateBullet()
    {
        GameObject bulletObject = Instantiate(bulletPrefab, transform);

        Bullet bullet = bulletObject.GetComponent<Bullet>();

        if (bullet == null)
        {
            Debug.LogError("El Bullet Prefab no tiene el componente Bullet.");
            Destroy(bulletObject);
            return null;
        }

        bullet.SetPool(this);
        bulletObject.SetActive(false);

        bullets.Add(bullet);

        return bullet;
    }

    public Bullet GetBullet()
    {
       
        foreach (Bullet bullet in bullets)
        {
            if (!bullet.gameObject.activeInHierarchy)
            {
                return bullet;
            }
        }

      
        return CreateBullet();
    }

    public void ReturnBullet(Bullet bullet)
    {
        bullet.gameObject.SetActive(false);
    }
}
