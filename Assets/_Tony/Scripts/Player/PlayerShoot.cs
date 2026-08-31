using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShoot : MonoBehaviour
{
    [Header("Weapon")]
    [SerializeField] private WeaponData currentWeapon;
    
    [Header("Shoot")]
    [SerializeField] private BulletPool bulletPool;
    [SerializeField] private Transform shootPoint;
    [SerializeField] private InputActionReference shootAction;
    [SerializeField] private float shootPointDistance = 0.5f;

    private GameObject boss;
    private float nextShootTime;
    private bool isShooting;
    private bool isBursting;

    private void OnEnable()
    {
        shootAction.action.Enable();
        shootAction.action.started += OnShootStarted;
        shootAction.action.canceled += OnShootCanceled;
    }
    
    private void OnDisable()
    {
        shootAction.action.started -= OnShootStarted;
        shootAction.action.canceled -= OnShootCanceled;
        shootAction.action.Disable();
    }
    
    private void Start()
    {
        boss = GameObject.FindGameObjectWithTag("Boss");
        
        bulletPool.SetWeapon(currentWeapon);
    }

    private void Update()
    {
       UpdateShootPoint();

        if (isShooting)
        {
            Shoot();
        }
    }

    private void UpdateShootPoint()
    {
        if (boss == null)
            return;

     
        Vector2 direction = boss.transform.position - transform.position;
        direction.Normalize();
      
        shootPoint.position = (Vector2)transform.position + direction * shootPointDistance;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        shootPoint.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    private void OnShootStarted(InputAction.CallbackContext ctx)
    {
        isShooting = true;
        Shoot();
    }

    private void OnShootCanceled(InputAction.CallbackContext ctx)
    {
        isShooting = false;
    }

    private void Shoot()
    {
        if (Time.time < nextShootTime)
            return;

        if (boss == null)
        {
            boss = GameObject.FindGameObjectWithTag("Boss");

            if (boss == null)
                return;
        }
        
        ShootPattern pattern = currentWeapon.shootPattern;
        
        if (pattern == null)
            return;
        
        nextShootTime = Time.time + currentWeapon.fireRate;
        
        if (pattern.patternType == ShootPattern.PatternType.Burst)
        {
            StartCoroutine(ShootBurst(pattern));
        }
        else
        {
            ExecutePattern(pattern);
        }
    }
    
    private void ExecutePattern(ShootPattern pattern)
    {
        switch (pattern.patternType)
        {
            case ShootPattern.PatternType.Single:
                ShootSingle(pattern);
                break;

            case ShootPattern.PatternType.Spread:
                ShootSpread(pattern);
                break;

            case ShootPattern.PatternType.Circular:
                ShootCircular(pattern);
                break;

            case ShootPattern.PatternType.Burst:
                // Burst se maneja mediante la coroutine.
                break;
        }
    }
    
    private void ShootSingle(ShootPattern pattern)
    {
        Vector2 direction = GetBossDirection();

        ShootBullet(direction);
    }
    
    private void ShootSpread(ShootPattern pattern)
    {
        Vector2 baseDirection = GetBossDirection();

        int bulletCount = Mathf.Max(1, pattern.bulletCount);

        // Si solamente hay una bala, va directamente al Boss.
        if (bulletCount == 1)
        {
            ShootBullet(baseDirection);
            return;
        }

        float startAngle = -pattern.spread / 2f;

        float angleStep =
            pattern.spread / (bulletCount - 1);

        for (int i = 0; i < bulletCount; i++)
        {
            float angle = startAngle + angleStep * i;

            Vector2 direction =
                RotateDirection(baseDirection, angle);

            ShootBullet(direction);
        }
    }

    
    private void ShootCircular(ShootPattern pattern)
    {
        int bulletCount = Mathf.Max(1, pattern.bulletCount);

        float angleStep = 360f / bulletCount;

        for (int i = 0; i < bulletCount; i++)
        {
            float angle =
                pattern.startingAngle + angleStep * i;

            Vector2 direction =
                DirectionFromAngle(angle);

            ShootBullet(direction);
        }
    }
    
    private IEnumerator ShootBurst(ShootPattern pattern)
    {
        if (isBursting)
            yield break;

        isBursting = true;

        int burstCount = Mathf.Max(1, pattern.burstCount);

        for (int i = 0; i < burstCount; i++)
        {
            // Ejecutamos un disparo utilizando el patrón.
            ShootBurstShot(pattern);

            // Esperamos antes del siguiente disparo del burst.
            if (i < burstCount - 1)
            {
                yield return new WaitForSeconds(pattern.burstDelay);
            }
        }

        isBursting = false;
    }

    private void ShootBurstShot(ShootPattern pattern)
    {
        Vector2 baseDirection = GetBossDirection();

        int bulletCount = Mathf.Max(1, pattern.bulletCount);

        if (bulletCount == 1)
        {
            ShootBullet(baseDirection);
            return;
        }

        float startAngle = -pattern.spread / 2f;

        float angleStep =
            pattern.spread / (bulletCount - 1);

        for (int i = 0; i < bulletCount; i++)
        {
            float angle =
                startAngle + angleStep * i;

            Vector2 direction =
                RotateDirection(baseDirection, angle);

            ShootBullet(direction);
        }
    }
    
    private Vector2 GetBossDirection()
    {
        Vector2 direction =
            boss.transform.position - shootPoint.position;

        return direction.normalized;
    }
    
    private Vector2 RotateDirection(Vector2 direction, float angle)
    {
        float radians = angle * Mathf.Deg2Rad;

        float cos = Mathf.Cos(radians);
        float sin = Mathf.Sin(radians);

        return new Vector2(
            direction.x * cos - direction.y * sin,
            direction.x * sin + direction.y * cos
        ).normalized;
    }
    
    private Vector2 DirectionFromAngle(float angle)
    {
        float radians = angle * Mathf.Deg2Rad;

        return new Vector2(
            Mathf.Cos(radians),
            Mathf.Sin(radians)
        ).normalized;
    }
    
    private void ShootBullet(Vector2 direction)
    {
        Bullet bullet = bulletPool.GetBullet();

        if (bullet == null)
            return;

        bullet.transform.position = shootPoint.position;
        bullet.transform.rotation = Quaternion.identity;

        bullet.Initialize(
            direction,
            currentWeapon.bulletSpeed,
            currentWeapon.bulletLifetime,
            currentWeapon.damage,
            currentWeapon.bulletBehaviors
        );
    }
    
    public void SetWeapon(WeaponData newWeapon)
    {
        if (newWeapon == null)
        {
            Debug.LogWarning("Se intentó equipar un arma vacía.");
            return;
        }

        currentWeapon = newWeapon;

        bulletPool.SetWeapon(currentWeapon);

        nextShootTime = 0f;
    }
    
}