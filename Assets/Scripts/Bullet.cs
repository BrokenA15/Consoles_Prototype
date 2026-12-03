using UnityEngine;

public class Bullet : MonoBehaviour
{
    public enum BulletTeam
    {
        Player,
        Boss
    }

    [SerializeField] private BulletTeam team;
    [SerializeField] private float _lifetime;
    [SerializeField] private float _damage;
    [SerializeField] private float slowDownDuration = 1f;
    [SerializeField] private float finalSpeedMultiplier = 0f;

    private Vector2 _direction;
    private float _speed;
    private float _originalSpeed;
    private float _remainingLifetime;
    private BulletPool _pool;
    private EelBossHealth _eelBossHealth;

    private bool _hasWave;
    private float _waveAmplitude;
    private float _waveTweenDuration;
    private float _waveTweenElapsed;
    private float _previousWaveOffset;
    private float _waveStartOffset;
    private float _waveTargetOffset;

    private Vector2 _wavePerpendicular;
    private int _waveCycleIndex;
    private bool _isReturningToPool;
    private bool IsPaused => PauseManager.Instance.IsPaused;

    public void SetPool(BulletPool pool)
    {
        _pool = pool;
    }

    public void SetEelBossHealth(EelBossHealth health)
    {
        _eelBossHealth = health;
    }

    public void Initialize( Vector2 direction,
        float speed, float lifetime, float damage)
    {
        PrepareForInitialization();

        _direction = direction.normalized;
        _speed = speed;
        _originalSpeed = speed;
        _lifetime = lifetime;
        _damage = damage;
        _remainingLifetime = lifetime;
        ResetWave();

        gameObject.SetActive(true);
    }

    public void InitializeBoss(Vector2 direction, float speed, float damage)
    {
        PrepareForInitialization();

        _direction = direction.normalized;
        _speed = speed;
        _originalSpeed = speed;
        _damage = damage;
        _remainingLifetime = _lifetime;

        ResetWave();
        gameObject.SetActive(true);
    }

    private void PrepareForInitialization()
    {
        _isReturningToPool = false;
        _speed = 0f;
        _originalSpeed = 0f;
        _remainingLifetime = 0f;
        _direction = Vector2.zero;
        ResetWave();
    }

    public void SetWave(float amplitude, float tweenDuration)
    {
        if (amplitude <= 0f || tweenDuration <= 0f)
        {
            ResetWave();
            return;
        }

        _hasWave = true;
        _waveAmplitude = Mathf.Abs(amplitude);
        _waveTweenDuration = tweenDuration;
        _waveTweenElapsed = 0f;
        _previousWaveOffset = 0f;
        _waveStartOffset = 0f;
        _waveTargetOffset = _waveAmplitude;
        _waveCycleIndex = 0;
        _wavePerpendicular = new Vector2(-_direction.y, _direction.x).normalized;
    }

    private void UpdateWave()
    {
        if (!_hasWave) return;

        if (_waveTweenDuration <= 0f || _waveAmplitude <= 0f)
        {
            ResetWave();
            return;
        }
        _waveTweenElapsed += Time.deltaTime;

        int completedCycles = Mathf.FloorToInt(_waveTweenElapsed / _waveTweenDuration);

        if (completedCycles > 0)
        {
            _waveTweenElapsed -= completedCycles * _waveTweenDuration;
            _waveCycleIndex += completedCycles;

            if (_waveCycleIndex % 2 != 0)
            {
                _waveStartOffset = _waveAmplitude;
                _waveTargetOffset = -_waveAmplitude;
            }
            else
            {
                _waveStartOffset = -_waveAmplitude;
                _waveTargetOffset = _waveAmplitude;
            }
        }

        float progress = Mathf.Clamp01(_waveTweenElapsed / _waveTweenDuration);
        float easedProgress = Mathf.SmoothStep(0f, 1f, progress);
        float waveOffset = Mathf.Lerp(_waveStartOffset, _waveTargetOffset, easedProgress);
        float waveDelta = waveOffset - _previousWaveOffset;
        transform.position += (Vector3)(_wavePerpendicular * waveDelta);
        _previousWaveOffset = waveOffset;
    }

    private void ResetWave()
    {
        _hasWave = false;
        _waveAmplitude = 0f;
        _waveTweenDuration = 0f;
        _waveTweenElapsed = 0f;
        _previousWaveOffset = 0f;
        _waveStartOffset = 0f;
        _waveTargetOffset = 0f;

        _wavePerpendicular = Vector2.zero;
        _waveCycleIndex = 0;
    }

    private void UpdateSpeed()
    {
        if (slowDownDuration <= 0f) return;
        if (_remainingLifetime > slowDownDuration) return;

        float elapsed = slowDownDuration - _remainingLifetime;
        float progress = Mathf.Clamp01(elapsed / slowDownDuration);
        float targetSpeed = _originalSpeed * finalSpeedMultiplier;

        _speed = Mathf.Lerp(_originalSpeed, targetSpeed, progress);
    }

    private void Update()
    {
        if (_isReturningToPool || IsPaused) return;
        _remainingLifetime -= Time.deltaTime;
        UpdateSpeed();

        transform.position += (Vector3)(_direction * _speed * Time.deltaTime);
        UpdateWave();

        if (_remainingLifetime <= 0f) ReturnToPool();
    }

    private void ReturnToPool()
    {
        if (_isReturningToPool) return;
        _isReturningToPool = true;
        ResetWave();

        _direction = Vector2.zero;
        _speed = 0f;
        _originalSpeed = 0f;
        _remainingLifetime = 0f;

        if (_pool != null) _pool.ReturnBullet(this);
        else gameObject.SetActive(false);
    }

    private void OnDisable()
    {
        ResetWave();
        _direction = Vector2.zero;
        _speed = 0f;
        _originalSpeed = 0f;
        _remainingLifetime = 0f;
        _isReturningToPool = true;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (_isReturningToPool) return;
        if (team == BulletTeam.Player)
        {
            if (collision.CompareTag("Wall"))
            {
                ReturnToPool();
                return;
            }

            if (collision.CompareTag("Boss"))
            {
                BossHealth bossHealth = collision.GetComponent<BossHealth>();
                if (bossHealth != null) bossHealth.TakeDamage(_damage);
                ReturnToPool();
                return;
            }

            if (collision.CompareTag("SharkEnemy"))
            {
                SharkEnemyHealth enemyHealth = collision.GetComponent<SharkEnemyHealth>();

                if (enemyHealth != null) enemyHealth.TakeDamage(_damage);
                ReturnToPool();
                return;
            }

            if (collision.CompareTag("OctopusTentacle"))
            {
                OctopusTentacle tentacle = collision.GetComponent<OctopusTentacle>();
                if (tentacle == null) tentacle = collision.GetComponentInParent<OctopusTentacle>();
                if (tentacle != null) tentacle.TakeDamage(_damage);
                ReturnToPool();
                return;
            }

            EelMovement eelMovement = collision.GetComponentInParent<EelMovement>();

            if (eelMovement != null)
            {
                EelBossHealth eelBossHealth = _pool != null
                    ? _pool.GetEelBossHealth() : _eelBossHealth;

                if (eelBossHealth != null)
                {
                    eelBossHealth.TakeDamage(_damage);
                    EelDamageFlash damageFlash = eelMovement.GetComponentInParent<EelDamageFlash>();
                    if (damageFlash != null) damageFlash.PlayDamageFlash();
                }
                ReturnToPool();
                return;
            }
        }

        if (team == BulletTeam.Boss)
        {
            if (collision.CompareTag("Player"))
            {
                PlayerHealth playerHealth = collision.GetComponent<PlayerHealth>();
                if (playerHealth != null) playerHealth.TakeDamage(_damage);
                ReturnToPool();
                return;
            }

            if (collision.CompareTag("Wall"))
            {
                ReturnToPool();
                return;
            }
        }
    }
}
