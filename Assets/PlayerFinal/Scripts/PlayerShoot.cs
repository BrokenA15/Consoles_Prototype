using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShoot : MonoBehaviour
{
    [SerializeField] private WeaponData currentWeapon;

    public WeaponData CurrentWeapon => currentWeapon;

    [SerializeField] private BulletPool bulletPool;
    [SerializeField] private Transform shootPoint;
    [SerializeField] private InputActionReference shootAction;
    [SerializeField] private float shootPointDistance = 0.5f;
    [SerializeField] private InputActionReference aimAction;
    [SerializeField] private Transform playerVisual;
    
    private float _nextShootTime;
    private bool _isShooting;
    private bool _isBursting;
    private bool _requiresShootRelease;
    private bool _shootButtonHeld;
    private bool _shootingLocked;
    
    private Vector2 _aimDirection = Vector2.right;

    private HabilidadesJugador _habilidades;

    private void OnEnable()
    {
        if (shootAction != null && shootAction.action != null)
        {
            shootAction.action.Enable();

            _shootButtonHeld = shootAction.action.IsPressed();
            _requiresShootRelease = _shootButtonHeld;
            _isShooting = false;

            shootAction.action.started += OnShootStarted;
            shootAction.action.canceled += OnShootCanceled;
        }

        if (aimAction != null && aimAction.action != null)
        {
            aimAction.action.Enable();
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

        if (aimAction != null && aimAction.action != null)
        {
            aimAction.action.Disable();
        }
    }

    private void Start()
    {
        if (currentWeapon != null && bulletPool != null)
        {
            bulletPool.SetWeapon(currentWeapon);
        }

        _habilidades = GetComponent<HabilidadesJugador>();
    }

    private void Update()
    {
        if (_shootingLocked || IsPaused())
            return;

        if (_requiresShootRelease && shootAction != null && shootAction.action != null && !shootAction.action.IsPressed())
        {
            _requiresShootRelease = false;
            _shootButtonHeld = false;
        }

        UpdateAim();

        if (_isShooting && !_requiresShootRelease)
        {
            Shoot();
        }
    }

    private void UpdateAim()
    {
        Vector2 direction;

        if (Gamepad.current != null)
        {
            Vector2 stickInput =
                aimAction != null ? aimAction.action.ReadValue<Vector2>() : Vector2.zero;

            if (stickInput.sqrMagnitude > 0.01f)
            {
                direction = stickInput.normalized;
                _aimDirection = direction;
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

        if (shootPoint != null)
        {
            Vector2 playerPosition = transform.position;
            shootPoint.position = playerPosition + _aimDirection * shootPointDistance;

            float angle = Mathf.Atan2(_aimDirection.y, _aimDirection.x) * Mathf.Rad2Deg;
            shootPoint.rotation = Quaternion.Euler(0f, 0f, angle);
            if (playerVisual != null)
            {
                playerVisual.rotation = Quaternion.Euler(0f, 0f, angle - 90);
            }
        }
    }

    private void UpdateMouseAim()
    {
        if (Mouse.current == null || Camera.main == null)
            return;

        Vector2 mousePosition = Mouse.current.position.ReadValue();
        Vector3 worldMousePosition = Camera.main.ScreenToWorldPoint(mousePosition);

        Vector2 direction = (Vector2)worldMousePosition - (Vector2)transform.position;

        if (direction.sqrMagnitude > 0.01f)
        {
            _aimDirection = direction.normalized;
        }
    }

    private void OnShootStarted(InputAction.CallbackContext ctx)
    {
        if (_shootingLocked)
            return;
        
        _shootButtonHeld = true;

        if (IsPaused() || _requiresShootRelease)
            return;

        _isShooting = true;
        Shoot();
    }

    private void OnShootCanceled(InputAction.CallbackContext ctx)
    {
        _shootButtonHeld = false;
        _isShooting = false;

        _requiresShootRelease = false;
    }

    private void Shoot()
    {
        if (_shootingLocked || IsPaused())
            return;

        if (currentWeapon == null || bulletPool == null)
            return;

        if (Time.time < _nextShootTime)
            return;

        ShootPattern pattern = currentWeapon.shootPattern;

        if (pattern == null)
            return;

        _nextShootTime = Time.time + currentWeapon.fireRate;

        if (pattern.patternType == ShootPattern.PatternType.Burst)
        {
            StartCoroutine(ShootBurst(pattern));
        }
        else
        {
            PlayShootSound();
            ExecutePattern(pattern);
        }
    }

    private void PlayShootSound()
    {
        if (currentWeapon != null && currentWeapon.shootSound != null && AudioManager.instance != null)
        {
            AudioManager.instance.PlaySFX(currentWeapon.shootSound);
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
        ShootBullet(_aimDirection);
    }

    private void ShootSpread(ShootPattern pattern)
    {
        Vector2 baseDirection = _aimDirection;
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
        if (_isBursting)
            yield break;

        _isBursting = true;
        int burstCount = Mathf.Max(1, pattern.burstCount);

        for (int i = 0; i < burstCount; i++)
        {
            if (IsPaused())
            {
                yield return null;
                i--;
                continue;
            }

            PlayShootSound();
            ShootBurstShot(pattern);

            if (i < burstCount - 1)
            {
                yield return PauseUtility.WaitForSecondsPausable(pattern.burstDelay);
            }
        }

        _isBursting = false;
    }

    private void ShootBurstShot(ShootPattern pattern)
    {
        if (IsPaused())
            return;

        Vector2 baseDirection = _aimDirection;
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
        if (IsPaused())
            return;

        Bullet bullet = bulletPool.GetBullet();
        if (bullet == null) return;

        bullet.transform.position = shootPoint.position;
        bullet.transform.rotation = Quaternion.identity;

        float danoFinal = currentWeapon.damage;
        if (_habilidades != null)
        {
            danoFinal *= _habilidades.multiplicadorDanoActual;
        }

        bullet.Initialize(
            direction,
            currentWeapon.bulletSpeed,
            currentWeapon.bulletLifetime,
            danoFinal,
            currentWeapon.bulletBehaviors
        );
    }

    public void StopShootingPermanently()
    {
        _shootingLocked = true;

        _isShooting = false;
        _isBursting = false;
        _shootButtonHeld = false;
        _requiresShootRelease = true;

        StopAllCoroutines();
    }
    
    public void SetWeapon(WeaponData newWeapon)
    {
        if (newWeapon == null) return;

        currentWeapon = newWeapon;

        if (bulletPool != null)
        {
            bulletPool.SetWeapon(currentWeapon);
        }

        _nextShootTime = 0f;

        if (shootAction != null && shootAction.action != null && shootAction.action.IsPressed())
        {
            _requiresShootRelease = true;
            _isShooting = false;
        }

        enabled = true;
    }

    private bool IsPaused()
    {
        return PauseManager.Instance != null && PauseManager.Instance.IsPaused;
    }
}