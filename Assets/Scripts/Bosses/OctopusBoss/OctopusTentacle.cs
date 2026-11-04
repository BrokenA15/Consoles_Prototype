using System.Collections;
using UnityEngine;

public class OctopusTentacle : MonoBehaviour
{
    public enum AttackType
    {
        Circular,
        Burst
    }
    
    [Header("Health")]
    [SerializeField, Min(1f)] private float maxHealth = 150f;
    private float _currentHealth;

    [Header("Damage Flash")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Color damageFlashColor = Color.white;
    [SerializeField, Min(0.01f)] private float damageFlashDuration = 0.12f;
    [SerializeField] private bool spriteFacesRightByDefault = true;
    
    [Header("Movement")]
    [SerializeField, Min(0f)] private float movementSpeed = 2.5f;
    [SerializeField, Min(0f)] private float waveAmplitude = 2f;
    [SerializeField, Min(0f)] private float waveFrequency = 1f;
    [SerializeField] private Vector2 movementOffset;

    [Header("Circular Attack")]
    [SerializeField] private AttackType attackType = AttackType.Circular;
    [SerializeField, Min(0.1f)] private float attackInterval = 2f;
    [SerializeField, Min(1)] private int bulletCount = 12;
    [SerializeField, Min(0f)] private float bulletSpeed = 5f;
    [SerializeField, Min(0f)] private float bulletDamage = 10f;
    [SerializeField, Min(0f)] private float initialAttackDelay = 1f;

    [Header("Burst Settings")]
    [SerializeField, Min(1)] private int burstCount = 3;
    [SerializeField, Min(0.01f)] private float burstInterval = 0.2f;
    
    [Header("References")]
    [SerializeField] private Transform playerTransform;
    [SerializeField] private BulletPool bulletPool;
    [SerializeField] private OctopusManager octopusManager;

    private Color _originalColor;
    private Coroutine _damageFlashCoroutine;
    private Vector3 _movementCenter;
    private float _waveTime;
    private bool _isDead;

    public float CurrentHealth => _currentHealth;
    public float MaxHealth => maxHealth;

    private void Awake()
    {
        _currentHealth = maxHealth;
        _movementCenter = transform.position;
        
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();

        if (spriteRenderer != null)
            _originalColor = spriteRenderer.color;
        
        if (bulletPool == null)
            bulletPool = FindFirstObjectByType<BulletPool>();

        if (playerTransform == null)
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

            if (playerObject != null)
                playerTransform = playerObject.transform;
        }
    }

    private void Start()
    {
        _movementCenter = transform.position;
        StartCoroutine(AttackRoutine());
    }

    private void Update()
    {
        if (_isDead || IsPaused())
            return;

        float deltaTime = Time.deltaTime;

        if (playerTransform != null)
        {
            Vector3 targetPosition = new Vector3(playerTransform.position.x,
                playerTransform.position.y, _movementCenter.z);

            _movementCenter = Vector3.MoveTowards(_movementCenter,
                targetPosition, movementSpeed * deltaTime);
        }
        _waveTime += deltaTime;

        float horizontalOffset = Mathf.Sin(_waveTime * waveFrequency) * waveAmplitude;

        float verticalOffset = Mathf.Sin(_waveTime * waveFrequency * 0.5f)
                               * movementOffset.y;

        transform.position = _movementCenter + new Vector3(
            horizontalOffset + movementOffset.x, verticalOffset, 0f);
        
        UpdateSpriteFacing();
    }

    public void TakeDamage(float damage)
    {
        if (_isDead || damage <= 0f)
            return;

        _currentHealth = Mathf.Max(0f, _currentHealth - damage);
        if (_currentHealth <= 0f)
        {
            Die();
            return;
        }
        StartDamageFlash();
    }
    
    private void UpdateSpriteFacing()
    {
        if (spriteRenderer == null || playerTransform == null)
            return;

        float horizontalDifference =
            playerTransform.position.x - transform.position.x;

        if (Mathf.Abs(horizontalDifference) < 0.01f)
            return;

        bool playerIsOnRight = horizontalDifference > 0f;

        spriteRenderer.flipX = spriteFacesRightByDefault
            ? !playerIsOnRight
            : playerIsOnRight;
    }
    
    private void StartDamageFlash()
    {
        if (spriteRenderer == null)
            return;
        if (_damageFlashCoroutine != null)
            StopCoroutine(_damageFlashCoroutine);

        _damageFlashCoroutine = StartCoroutine(DamageFlash());
    }

    private IEnumerator DamageFlash()
    {
        spriteRenderer.color = damageFlashColor;
        float elapsed = 0f;

        while (elapsed < damageFlashDuration)
        {
            if (!IsPaused())
                elapsed += Time.deltaTime;

            yield return null;
        }
        RestoreOriginalColor();
        _damageFlashCoroutine = null;
    }

    private void RestoreOriginalColor()
    {
        if (spriteRenderer != null)
            spriteRenderer.color = _originalColor;
    }
    
    private IEnumerator AttackRoutine()
    {
        yield return WaitWhilePaused(initialAttackDelay);

        while (!_isDead)
        {
            if (!IsPaused())
            {
                switch (attackType)
                {
                    case AttackType.Circular:
                        ShootCircularPattern();
                        break;

                    case AttackType.Burst:
                        yield return StartCoroutine(ShootBurstPattern());
                        break;
                }
            }

            yield return WaitWhilePaused(attackInterval);
        }
    }

    private IEnumerator ShootBurstPattern()
    {
        for (int i = 0; i < burstCount; i++)
        {
            if (_isDead)
                yield break;

            yield return WaitWhilePaused(0f);

            if (_isDead)
                yield break;

            ShootCircularPattern();

            if (i < burstCount - 1)
                yield return WaitWhilePaused(burstInterval);
        }
    }
    
    private void ShootCircularPattern()
    {
        if (bulletPool == null || bulletCount <= 0)
            return;

        float angleStep = 360f / bulletCount;

        for (int i = 0; i < bulletCount; i++)
        {
            float angle = i * angleStep;
            float radians = angle * Mathf.Deg2Rad;

            Vector2 direction = new Vector2(Mathf.Cos(radians), Mathf.Sin(radians));

            Bullet bullet = bulletPool.GetBossBullet();

            if (bullet == null)
                continue;

            bullet.transform.position = transform.position;

            bullet.InitializeBoss(direction,
                bulletSpeed, bulletDamage);
        }
    }

    private IEnumerator WaitWhilePaused(float duration)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            if (_isDead)
                yield break;

            if (!IsPaused())
                elapsed += Time.deltaTime;

            yield return null;
        }
    }

    private bool IsPaused()
    {
        return PauseManager.Instance != null && PauseManager.Instance.IsPaused;
    }

    public void SetManager(OctopusManager manager)
    {
        octopusManager = manager;
    }

    private void Die()
    {
        if (_isDead)
            return;

        _isDead = true;
        StopAllCoroutines();

        if (octopusManager != null)
            octopusManager.OnTentacleDefeated(this);

        Destroy(gameObject);
    }
}
