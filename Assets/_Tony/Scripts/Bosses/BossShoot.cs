using System.Collections.Generic;
using UnityEngine;


public class BossShoot : MonoBehaviour
{
    public enum AttackType
    {
        Circular,
        Spiral,

        Flower
    }


    [System.Serializable]
    public class AttackPattern
    {
        
        [Header("General")]
        public AttackType attackType;
        public float fireRate = 0.5f;
        public float bulletSpeed = 5f;
        public float rotationPerShot = 0f;

        [Header("Circular")]
       
        public float angleBetweenBullets = 90f;
        public float startingAngle = 0f;
       

       
        [Header("Spiral")]
        public int bulletCount = 2;
        
    }

    [Header("References")] 
    [SerializeField] private BulletPool bulletPool;
    
    [Header("Pattern")]
    [SerializeField] private List<AttackPattern> patterns = new List<AttackPattern>();
    
    private int currentPatternIndex;
    private float nextShootTime;
    private float currentAngle;

    private void Start()
    {
        if (patterns.Count == 0)
        {
           
            return;
        }

        StartPattern(0);
    }

    private void Update()
    {
        if (patterns.Count == 0)
            return;

        if (Time.time >= nextShootTime)
        {
            ShootCurrentPattern();
        }
    }
    
    private void StartPattern(int index)
    {
        currentPatternIndex = index;

        AttackPattern pattern = patterns[currentPatternIndex];

        currentAngle = pattern.startingAngle;

        nextShootTime = Time.time + pattern.fireRate;
    }

    private void ShootCurrentPattern()
    {
        AttackPattern pattern = patterns[currentPatternIndex];

        switch (pattern.attackType)
        {
            case AttackType.Circular:
                {
                    ShootCircular(pattern);
                    break;
                }

            case AttackType.Spiral:
                {
                    ShootSpiral(pattern);
                    break;
                }

            case AttackType.Flower:
                {
                    ShootFlower(pattern);
                    break;
                }
        }

        nextShootTime = Time.time + pattern.fireRate;
    }
    
    private void ShootCircular(AttackPattern pattern)
    {
        int bulletCount = Mathf.Max(
            1,
            Mathf.FloorToInt(360f / pattern.angleBetweenBullets)
        );

        float actualAngle = 360f / bulletCount;

        for (int i = 0; i < bulletCount; i++)
        {
            float angle = currentAngle + actualAngle * i;

            ShootBullet(angle, pattern.bulletSpeed);
        }

        currentAngle += pattern.rotationPerShot;
        currentAngle %= 360f;
    }

    private void ShootSpiral(AttackPattern pattern)
    {
        for (int i = 0; i < pattern.bulletCount; i++)
        {
            float angle = currentAngle + pattern.rotationPerShot * i;

            ShootBullet(angle, pattern.bulletSpeed);
        }

        currentAngle += pattern.rotationPerShot;
        currentAngle %= 360f;
    }

    private void ShootFlower(AttackPattern pattern)
    {
        int bulletCount = Mathf.Max(
            1,
            Mathf.FloorToInt(360f / pattern.angleBetweenBullets)
        );

        float actualAngle = 360f / bulletCount;

        for (int i = 0; i < bulletCount; i++)
        {
            float angle = currentAngle + actualAngle * i;

            ShootBullet(angle, pattern.bulletSpeed);
        }

        for (int i = 1; i < bulletCount; i++)
        {
            float angle = currentAngle - actualAngle * i;
            ShootBullet(angle, pattern.bulletSpeed);
        }

        currentAngle += pattern.rotationPerShot;
        currentAngle %= 360f;

    }
    
    private void ShootBullet(float angle, float speed)
    {
        float radians = angle * Mathf.Deg2Rad;

        Vector2 direction = new Vector2(
            Mathf.Cos(radians),
            Mathf.Sin(radians)
        ).normalized;

        Bullet bullet = bulletPool.GetBullet();

        if (bullet != null)
        {
            bullet.transform.position = transform.position;
            bullet.transform.rotation = Quaternion.identity;

            bullet.Initialize(direction, speed);
        }
    }

    private void OnValidate()
    {
        foreach (AttackPattern pattern in patterns)
        {
            pattern.fireRate = Mathf.Max(0.01f, pattern.fireRate);
            pattern.bulletSpeed = Mathf.Max(0f, pattern.bulletSpeed);
            pattern.angleBetweenBullets = Mathf.Clamp(
                pattern.angleBetweenBullets,
                1f,
                360f
            );
            pattern.bulletCount = Mathf.Max(1, pattern.bulletCount);
        }
    }
    
}
