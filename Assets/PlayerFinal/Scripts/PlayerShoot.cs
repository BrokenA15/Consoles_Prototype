using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI; // NUEVO: Requerido para manipular elementos de UI como Image

public class PlayerShoot : MonoBehaviour
{
    [Header("Arma")]
    [SerializeField] private WeaponData currentWeapon;
    public WeaponData CurrentWeapon => currentWeapon;

    [SerializeField] private BulletPool bulletPool;
    [SerializeField] private Transform shootPoint;
    [SerializeField] private float shootPointDistance = 0.5f;

    [Header("Input")]
    [SerializeField] private InputActionReference shootAction;
    [SerializeField] private InputActionReference aimAction;

    [Header("Visual")]
    [SerializeField] private Transform playerVisual;

    [Header("Cursor y Mira")]
    [SerializeField] private Canvas aimCanvas;
    [SerializeField] private RectTransform gamepadCrosshair;
    [SerializeField] private Vector2 crosshairOffset = Vector2.zero;

    // NUEVO: Variables para la barra de UI del Arma
    [Header("UI del Cooldown del Arma")]
    [SerializeField] private Image barraArmaUI;
    [SerializeField] private Color colorLista = Color.white;
    [SerializeField] private Color colorRecargando = new Color(1f, 1f, 1f, 0.5f);

    private float _shootCooldownRemaining;
    private float _shootCooldownDuration;
    private bool _isShooting;
    private bool _isBursting;
    private bool _requiresShootRelease;
    private bool _shootButtonHeld;
    private bool _shootingLocked;

    private Vector2 _aimDirection = Vector2.right;
    private bool _isUsingGamepad = false;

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

        UpdateCursorMode();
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

        // Restaurar cursor al desactivar el componente
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        if (gamepadCrosshair != null)
        {
            gamepadCrosshair.gameObject.SetActive(false);
        }
    }

    private void Start()
    {
        if (currentWeapon != null && bulletPool != null)
        {
            bulletPool.SetWeapon(currentWeapon);
        }

        _habilidades = GetComponent<HabilidadesJugador>();

        // NUEVO: Inicializar la barra llena si existe
        if (barraArmaUI != null)
        {
            barraArmaUI.fillAmount = 1f;
            barraArmaUI.color = colorLista;
        }
    }

    private void Update()
    {
        if (!IsPaused())
            UpdateWeaponCooldown();
        
        UpdateWeaponCooldownUI();
        
        if (_shootingLocked || IsPaused())
            return;

        if (_requiresShootRelease && shootAction != null &&
            shootAction.action != null && !shootAction.action.IsPressed())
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

    private void UpdateWeaponCooldown()
    {
        if (IsPaused() || _shootCooldownRemaining <= 0f)
            return;

        _shootCooldownRemaining = Mathf.Max(0f,
            _shootCooldownRemaining - Time.deltaTime);
    }
    
    private void UpdateWeaponCooldownUI()
    {
        if (IsPaused()) return;
        
        if (barraArmaUI == null || currentWeapon == null)
            return;

        if (_shootCooldownDuration > 0f && _shootCooldownRemaining > 0f)
        {
            barraArmaUI.fillAmount = Mathf.Clamp01(
                1f - (_shootCooldownRemaining / _shootCooldownDuration));

            barraArmaUI.color = colorRecargando;
        }
        else
        {
            barraArmaUI.fillAmount = 1f;
            barraArmaUI.color = colorLista;
        }
    }

    // ==========================================
    // APUNTADO Y DETECCION DE DISPOSITIVOS
    // ==========================================

    private void UpdateAim()
    {
        // Detectar mando mediante el joystick derecho
        if (Gamepad.current != null && aimAction != null && aimAction.action != null)
        {
            Vector2 stickInput = aimAction.action.ReadValue<Vector2>();

            if (stickInput.sqrMagnitude > 0.05f)
            {
                _isUsingGamepad = true;
            }
        }

        // Detectar mouse
        if (Mouse.current != null)
        {
            if (Mouse.current.delta.ReadValue().sqrMagnitude > 0.1f ||
                Mouse.current.leftButton.wasPressedThisFrame ||
                Mouse.current.rightButton.wasPressedThisFrame)
            {
                _isUsingGamepad = false;
            }
        }

        // Detectar teclado
        if (Keyboard.current != null &&
            Keyboard.current.anyKey.wasPressedThisFrame)
        {
            _isUsingGamepad = false;
        }

        // Actualizar direccion de apuntado
        if (_isUsingGamepad)
        {
            Vector2 stickInput = aimAction != null && aimAction.action != null
                ? aimAction.action.ReadValue<Vector2>()
                : Vector2.zero;

            if (stickInput.sqrMagnitude > 0.05f)
            {
                _aimDirection = stickInput.normalized;
            }
        }
        else
        {
            UpdateMouseAim();
        }

        // Actualizar posicion del punto de disparo
        if (shootPoint != null)
        {
            Vector2 playerPosition = transform.position;

            shootPoint.position =
                playerPosition + _aimDirection * shootPointDistance;

            float angle = Mathf.Atan2(
                _aimDirection.y,
                _aimDirection.x
            ) * Mathf.Rad2Deg;

            shootPoint.rotation = Quaternion.Euler(0f, 0f, angle);

            if (playerVisual != null)
            {
                playerVisual.rotation =
                    Quaternion.Euler(0f, 0f, angle - 90);
            }
        }

        // Actualizar cursor y mira
        UpdateCursorMode();
    }

    private void UpdateMouseAim()
    {
        if (Mouse.current == null || Camera.main == null)
            return;

        Vector2 mousePosition = Mouse.current.position.ReadValue();

        Vector3 worldMousePosition =
            Camera.main.ScreenToWorldPoint(mousePosition);

        Vector2 direction =
            (Vector2)worldMousePosition - (Vector2)transform.position;

        if (direction.sqrMagnitude > 0.01f)
        {
            _aimDirection = direction.normalized;
        }
    }

    // ==========================================
    // CURSOR Y MIRA PARA GAMEPAD
    // ==========================================

    private void UpdateCursorMode()
    {
        if (_isUsingGamepad)
        {
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.None;

            if (gamepadCrosshair == null || aimCanvas == null)
                return;

            if (!gamepadCrosshair.gameObject.activeSelf)
                gamepadCrosshair.gameObject.SetActive(true);

            Camera worldCamera = Camera.main;

            if (worldCamera == null)
                return;

            // Calcular la posicion exacta hacia donde apunta el pez
            Vector2 aimWorldPosition =
                (Vector2)transform.position +
                _aimDirection * shootPointDistance;

            Vector3 screenPosition =
                worldCamera.WorldToScreenPoint(aimWorldPosition);

            // Convertir a coordenadas del Canvas
            RectTransform parentRect =
                gamepadCrosshair.parent as RectTransform;

            if (parentRect == null)
                return;

            Camera canvasCamera = aimCanvas.worldCamera;

            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                parentRect,
                screenPosition,
                canvasCamera,
                out Vector2 localPoint))
            {
                gamepadCrosshair.anchoredPosition =
                    localPoint + crosshairOffset;
            }
        }
        else
        {
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;

            if (gamepadCrosshair != null)
                gamepadCrosshair.gameObject.SetActive(false);
        }
    }


    // ==========================================
    // DISPARO
    // ==========================================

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

        if (_shootCooldownRemaining > 0f)
            return;

        ShootPattern pattern = currentWeapon.shootPattern;

        if (pattern == null)
            return;

      

        _shootCooldownDuration = Mathf.Max(0f, currentWeapon.fireRate);
        _shootCooldownRemaining = _shootCooldownDuration;

        if (barraArmaUI != null)
        {
            barraArmaUI.fillAmount = _shootCooldownDuration > 0f ? 0f : 1f;
            barraArmaUI.color = _shootCooldownDuration > 0f
                ? colorRecargando
                : colorLista;
        }
        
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
        if (currentWeapon != null &&
            currentWeapon.shootSound != null &&
            AudioManager.instance != null)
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
                yield return PauseUtility.WaitForSecondsPausable(
                    pattern.burstDelay
                );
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

        return new Vector2(
            MathCos(radians), // Correction Note: Mathf.Cos
            MathSin(radians)  // Correction Note: Mathf.Sin
        ).normalized;
    }

    // Auxiliary functions just in case Mathf is somehow failing in your specific Unity version
    private float MathCos(float rad) { return Mathf.Cos(rad); }
    private float MathSin(float rad) { return Mathf.Sin(rad); }

    private void ShootBullet(Vector2 direction)
    {
        if (IsPaused())
            return;

        Bullet bullet = bulletPool.GetBullet();

        if (bullet == null)
            return;

        bullet.transform.position = shootPoint.position;
        bullet.transform.rotation = Quaternion.identity;

        float danoFinal = currentWeapon.damage;

        if (_habilidades != null)
        {
            danoFinal *= _habilidades.multiplicadorDanoActual;
        }

        bullet.Initialize(direction, currentWeapon.bulletSpeed,
            currentWeapon.bulletLifetime, danoFinal);
    }

    // ==========================================
    // CONTROL DE ARMA Y ESTADOS
    // ==========================================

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
        if (newWeapon == null)
            return;

        currentWeapon = newWeapon;

        if (bulletPool != null)
        {
            bulletPool.SetWeapon(currentWeapon);
        }

        _shootCooldownRemaining = 0f;
        _shootCooldownDuration = 0f;

        // NUEVO: Resetear barra de UI al cambiar de arma
        if (barraArmaUI != null)
        {
            barraArmaUI.fillAmount = 1f;
            barraArmaUI.color = colorLista;
        }

        if (shootAction != null &&
            shootAction.action != null &&
            shootAction.action.IsPressed())
        {
            _requiresShootRelease = true;
            _isShooting = false;
        }

        enabled = true;
    }

    private bool IsPaused()
    {
        return PauseManager.Instance != null &&
               PauseManager.Instance.IsPaused;
    }
}