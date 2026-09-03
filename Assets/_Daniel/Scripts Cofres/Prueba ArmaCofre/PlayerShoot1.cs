using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShoot1 : MonoBehaviour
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

    // Propiedad pública para que PlayerWeaponManager1 lea el arma actual limpiamente
    public WeaponData CurrentWeapon => currentWeapon;

    private void OnEnable()
    {
        if (shootAction != null && shootAction.action != null)
        {
            shootAction.action.Enable();
            shootAction.action.started += OnShootStarted;
            shootAction.action.canceled += OnShootCanceled;
        }
    }
    
    private void OnDisable()
    {
        if (shootAction != null && shootAction.action != null)
        {
            shootAction.action.started -= OnShootStarted;
            shootAction.action.canceled -= OnShootCanceled;
            shootAction.action.Disable();
        }
    }
    
    private void Start()
    {
        FindBoss();
        
        if (bulletPool != null && currentWeapon != null)
        {
            bulletPool.SetWeapon(currentWeapon);
        }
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
        if (shootPoint == null) return;

        Vector2 direction = GetAimDirection();
        
        shootPoint.position = (Vector2)transform.position + direction * shootPointDistance;
        
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        shootPoint.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    private Vector2 GetAimDirection()
    {
        if (boss == null)
        {
            FindBoss();
        }

        if (boss != null)
        {
            return ((Vector2)boss.transform.position - (Vector2)transform.position).normalized;
        }

        if (Camera.main != null && Mouse.current != null)
        {
            Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            Vector2 mouseDir = ((Vector2)mouseWorldPos - (Vector2)transform.position).normalized;
            
            if (mouseDir.sqrMagnitude > 0.001f)
                return mouseDir;
        }

        return transform.right;
    }

    private void FindBoss()
    {
        boss = GameObject.FindGameObjectWithTag("Boss");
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
        if (Time.time < nextShootTime || currentWeapon == null)
            return;
        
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
                break;
        }
    }
    
    private void ShootSingle(ShootPattern pattern)
    {
        Vector2 direction = GetAimDirection();
        ShootBullet(direction);
    }
    
    private void ShootSpread(ShootPattern pattern)
    {
        Vector2 baseDirection = GetAimDirection();
        int bulletCount = Mathf.Max(1, pattern.bulletCount);

        if (bulletCount == 1)
        {
            ShootBullet(baseDirection);
            return;
        }

        float startAngle = -pattern.spread / 2f;
        float angleStep = pattern.spread / (bulletCount - 1);

        for (int i = 0; i < bulletCount; i++)
        {
            float angle = startAngle + angleStep * i;
            Vector2 direction = RotateDirection(baseDirection, angle);
            ShootBullet(direction);
        }
    }

    private void ShootCircular(ShootPattern pattern)
    {
        int bulletCount = Mathf.Max(1, pattern.bulletCount);
        float angleStep = 360f / bulletCount;

        for (int i = 0; i < bulletCount; i++)
        {
            float angle = pattern.startingAngle + angleStep * i;
            Vector2 direction = DirectionFromAngle(angle);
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
            ShootBurstShot(pattern);

            if (i < burstCount - 1)
            {
                yield return new WaitForSeconds(pattern.burstDelay);
            }
        }

        isBursting = false;
    }

    private void ShootBurstShot(ShootPattern pattern)
    {
        Vector2 baseDirection = GetAimDirection();
        int bulletCount = Mathf.Max(1, pattern.bulletCount);

        if (bulletCount == 1)
        {
            ShootBullet(baseDirection);
            return;
        }

        float startAngle = -pattern.spread / 2f;
        float angleStep = pattern.spread / (bulletCount - 1);

        for (int i = 0; i < bulletCount; i++)
        {
            float angle = startAngle + angleStep * i;
            Vector2 direction = RotateDirection(baseDirection, angle);
            ShootBullet(direction);
        }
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
        return new Vector2(Mathf.Cos(radians), Mathf.Sin(radians)).normalized;
    }
    
    private void ShootBullet(Vector2 direction)
    {
        if (bulletPool == null) return;

        Bullet bullet = bulletPool.GetBullet();
        if (bullet == null) return;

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

        if (bulletPool != null)
        {
            bulletPool.SetWeapon(currentWeapon);
        }

        nextShootTime = 0f;
        Debug.Log("Arma actualizada en PlayerShoot: " + currentWeapon.weaponName);
    }
}