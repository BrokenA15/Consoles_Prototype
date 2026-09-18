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

    [Header("Aim")]
    [SerializeField] private InputActionReference aimAction;

    private float nextShootTime;
    private bool isShooting;
    private bool isBursting;

    private Vector2 aimDirection = Vector2.right;

    private HabilidadesJugador habilidades;
    public WeaponData CurrentWeapon => currentWeapon;
    public Vector2 AimDirection => aimDirection;

    private void OnEnable()
    {
        shootAction.action.Enable();
        aimAction.action.Enable();

        shootAction.action.started += OnShootStarted;
        shootAction.action.canceled += OnShootCanceled;
    }

    private void OnDisable()
    {
        shootAction.action.started -= OnShootStarted;
        shootAction.action.canceled -= OnShootCanceled;

        shootAction.action.Disable();
        aimAction.action.Disable();
    }

    private void Start()
    {
        bulletPool.SetWeapon(currentWeapon);

        habilidades = GetComponent<HabilidadesJugador>();
    }

    private void Update()
    {
        UpdateAim();

        if (isShooting)
        {
            Shoot();
        }
    }

    private void UpdateAim()
    {
        Vector2 direction;

        // Si estamos usando control
        if (Gamepad.current != null)
        {
            Vector2 stickInput = aimAction.action.ReadValue<Vector2>();

            if (stickInput.sqrMagnitude > 0.01f)
            {
                direction = stickInput.normalized;
                aimDirection = direction;
            }
            else
            {
                UpdateMouseAim();
            }
        }
        else
        {
            UpdateMouseAim();
        }

        Vector2 playerPosition = transform.position;

        shootPoint.position =
            playerPosition + aimDirection * shootPointDistance;

        float angle =
            Mathf.Atan2(
                aimDirection.y,
                aimDirection.x
            ) * Mathf.Rad2Deg;

        shootPoint.rotation =
            Quaternion.Euler(0f, 0f, angle);
    }

    private void UpdateMouseAim()
    {
        if (Mouse.current == null)
            return;

        Vector2 mousePosition =
            Mouse.current.position.ReadValue();

        Vector3 worldMousePosition =
            Camera.main.ScreenToWorldPoint(mousePosition);

        Vector2 direction =
            (Vector2)worldMousePosition -
            (Vector2)transform.position;

        if (direction.sqrMagnitude > 0.01f)
        {
            aimDirection = direction.normalized;
        }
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

        ShootPattern pattern =
            currentWeapon.shootPattern;

        if (pattern == null)
            return;

        nextShootTime =
            Time.time + currentWeapon.fireRate;

        if (pattern.patternType ==
            ShootPattern.PatternType.Burst)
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
        ShootBullet(aimDirection);
    }

    private void ShootSpread(ShootPattern pattern)
    {
        Vector2 baseDirection = aimDirection;

        int bulletCount =
            Mathf.Max(1, pattern.bulletCount);

        if (bulletCount == 1)
        {
            ShootBullet(baseDirection);
            return;
        }

        float startAngle =
            -pattern.spread / 2f;

        float angleStep =
            pattern.spread /
            (bulletCount - 1);

        for (int i = 0; i < bulletCount; i++)
        {
            float angle =
                startAngle +
                angleStep * i;

            Vector2 direction =
                RotateDirection(
                    baseDirection,
                    angle
                );

            ShootBullet(direction);
        }
    }

    private void ShootCircular(ShootPattern pattern)
    {
        int bulletCount =
            Mathf.Max(1, pattern.bulletCount);

        float angleStep =
            360f / bulletCount;

        for (int i = 0; i < bulletCount; i++)
        {
            float angle =
                pattern.startingAngle +
                angleStep * i;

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

        int burstCount =
            Mathf.Max(1, pattern.burstCount);

        for (int i = 0; i < burstCount; i++)
        {
            ShootBurstShot(pattern);

            if (i < burstCount - 1)
            {
                yield return new WaitForSeconds(
                    pattern.burstDelay
                );
            }
        }

        isBursting = false;
    }

    private void ShootBurstShot(ShootPattern pattern)
    {
        Vector2 baseDirection = aimDirection;

        int bulletCount =
            Mathf.Max(1, pattern.bulletCount);

        if (bulletCount == 1)
        {
            ShootBullet(baseDirection);
            return;
        }

        float startAngle =
            -pattern.spread / 2f;

        float angleStep =
            pattern.spread /
            (bulletCount - 1);

        for (int i = 0; i < bulletCount; i++)
        {
            float angle =
                startAngle +
                angleStep * i;

            Vector2 direction =
                RotateDirection(
                    baseDirection,
                    angle
                );

            ShootBullet(direction);
        }
    }

    private Vector2 RotateDirection(
        Vector2 direction,
        float angle)
    {
        float radians =
            angle * Mathf.Deg2Rad;

        float cos =
            Mathf.Cos(radians);

        float sin =
            Mathf.Sin(radians);

        return new Vector2(
            direction.x * cos -
            direction.y * sin,

            direction.x * sin +
            direction.y * cos
        ).normalized;
    }

    private Vector2 DirectionFromAngle(float angle)
    {
        float radians =
            angle * Mathf.Deg2Rad;

        return new Vector2(
            Mathf.Cos(radians),
            Mathf.Sin(radians)
        ).normalized;
    }

    private void ShootBullet(Vector2 direction)
    {
        Bullet bullet =
            bulletPool.GetBullet();

        if (bullet == null)
            return;

        bullet.transform.position =
            shootPoint.position;

        bullet.transform.rotation =
            Quaternion.identity;

        // 1. Calculas el daño final
        float danoFinal = currentWeapon.damage;
        if (habilidades != null)
        {
            danoFinal *= habilidades.multiplicadorDañoActual;
        }

        // 2. Le pasas el "danoFinal" a la bala, NO el currentWeapon.damage
        bullet.Initialize(
            direction,
            currentWeapon.bulletSpeed,
            currentWeapon.bulletLifetime,
            danoFinal, // <--- ESTE ES EL CAMBIO CLAVE
            currentWeapon.bulletBehaviors
        );
    }

    public void SetWeapon(WeaponData newWeapon)
    {
        if (newWeapon == null)
        {
            Debug.LogWarning(
                "Se intentó equipar un arma vacía."
            );

            return;
        }

        currentWeapon = newWeapon;

        bulletPool.SetWeapon(
            currentWeapon
        );

        nextShootTime = 0f;
    }
}