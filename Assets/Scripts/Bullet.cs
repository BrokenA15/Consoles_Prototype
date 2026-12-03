using UnityEngine;
using System.Collections.Generic;


public class Bullet : MonoBehaviour
{

    public enum BulletTeam
    {
        Player,
        Boss
    }
  
    [Header("Bullet")]
    [SerializeField] private BulletTeam team;
    [SerializeField] private float _lifetime;
    [SerializeField] private float _damage;
    
    [Header("Slow Down")]
    [SerializeField] private float slowDownDuration = 1f;
    [SerializeField] private float finalSpeedMultiplier = 0f;

    private Vector2 _direction; 
    private float _speed;
    private float _originalSpeed;
    private float _remainingLifetime;
   
    private BulletPool _pool;
    private float _deathTime;
    private float _slowDownStartTime;
    private bool _canDestroyBossBullets;
    private int _bossBulletHitsRequired;

    private bool _hasWave;
    private float _waveAmplitude;
    private float _waveTweenDuration;
    private float _waveTweenElapsed;

    private float _previousWaveOffset;
    private float _waveStartOffset;
    private float _waveTargetOffset;
    
    private Vector2 _wavePerpendicular;
    private EelBossHealth _eelBossHealth;

  
    public void SetPool(BulletPool pool)
    {
        _pool = pool;
    }

    public void Initialize(Vector2 direction, float speed, float lifetime, float damage)
    {
        _direction = direction.normalized;
        _speed = speed;
        _originalSpeed = speed;

        _lifetime = lifetime;
        _damage = damage;
        _remainingLifetime = lifetime;
        ResetWave();
        gameObject.SetActive(true);
    }

    public void SetEelBossHealth( EelBossHealth health)
    {
        _eelBossHealth = health;
    }
    public void InitializeBoss(Vector2 direction, float speed, float damage)
    {
        _direction = direction.normalized;
        _speed = speed;
        _originalSpeed = speed;
        _damage = damage;
        _remainingLifetime = _lifetime;
        ResetWave();
        gameObject.SetActive(true);
    }
    
    public void SetWave(float amplitude, float tweenDuration)
    {
        _hasWave = amplitude > 0;
        _waveAmplitude = amplitude;
        _waveTweenDuration = Mathf.Max(0.01f, tweenDuration);
        
        _waveTweenElapsed = 0f;
        _previousWaveOffset = 0f;
        _waveStartOffset = 0f;
        _waveTargetOffset = _waveAmplitude;
        
        _wavePerpendicular = new Vector2(-_direction.y, _direction.x).normalized;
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
    }

    private void Update()
    {
        if (PauseManager.Instance != null && PauseManager.Instance.IsPaused)
        {
            return;
        }

        _remainingLifetime -= Time.deltaTime;
        UpdateSpeed();
        
        transform.position += (Vector3)(_direction * _speed * Time.deltaTime);
        UpdateWave();
        
        if (_remainingLifetime <= 0f)
        {
            ReturnToPool();
        }
    }

    private void UpdateWave()
    {
        if (!_hasWave) return;

        if (_waveTweenDuration <= 0f)
        {
            ResetWave();
            return;
        }
        _waveTweenElapsed += Time.deltaTime;
        int completedCycles = Mathf.FloorToInt(_waveTweenElapsed / _waveTweenDuration);

        if (completedCycles > 0)
        {
            _waveTweenElapsed -= completedCycles * _waveTweenDuration;
                  
            if (completedCycles % 2 != 0)
            {
                float previousStart = _waveStartOffset;
                _waveStartOffset = _waveTargetOffset;
                _waveTargetOffset = previousStart;
            }
        }

        float progress = Mathf.Clamp01(_waveTweenElapsed / _waveTweenDuration);
        float easedProgress = Mathf.SmoothStep(0f, 1f, progress);
        float waveOffset = Mathf.Lerp( _waveStartOffset,
            _waveTargetOffset, easedProgress);

        float waveDelta = waveOffset - _previousWaveOffset;
        transform.position += (Vector3)(_wavePerpendicular * waveDelta);
        _previousWaveOffset = waveOffset;
    }

    private void UpdateSpeed()
    {
        if (slowDownDuration <= 0f)
            return;

        if (_remainingLifetime > slowDownDuration)
        {
            return;
        }

        float elapsed = slowDownDuration - _remainingLifetime;
        float progress = elapsed / slowDownDuration;
        progress = Mathf.Clamp01(progress);
        float targetSpeed = _originalSpeed * finalSpeedMultiplier;

        _speed = Mathf.Lerp(_originalSpeed, targetSpeed, progress);
    }
    
    private void ReturnToPool()
    {
        if (_pool != null)
        {
            _pool.ReturnBullet(this);
        }
        else
        {
            gameObject.SetActive(false);
        }
    }
    

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (team == BulletTeam.Player)
        {
            if (collision.CompareTag("Wall"))
            {
                ReturnToPool();
            }

            if (collision.CompareTag("Boss"))
            {
                BossHealth bossHealth = collision.GetComponent<BossHealth>();

                if (bossHealth != null)
                {
                    bossHealth.TakeDamage(_damage);
                }
                
                ReturnToPool();
            }

            if (collision.CompareTag("SharkEnemy"))
            {
                SharkEnemyHealth enemyHealth = collision.GetComponent<SharkEnemyHealth>();

                if (enemyHealth != null)
                {
                    enemyHealth.TakeDamage(_damage);
                }

                ReturnToPool();
            }
            
            if (collision.CompareTag("OctopusTentacle"))
            {
                OctopusTentacle tentacle =
                    collision.GetComponent<OctopusTentacle>();

                if (tentacle == null)
                    tentacle = collision.GetComponentInParent<OctopusTentacle>();

                if (tentacle != null)
                    tentacle.TakeDamage(_damage);

                ReturnToPool();
                return;
            }

            EelMovement eelMovement = collision.GetComponentInParent<EelMovement>();

            if (eelMovement != null)
            {
                EelBossHealth eelBossHealth = _pool.GetEelBossHealth();

                if (eelBossHealth != null)
                {
                    eelBossHealth.TakeDamage(_damage);
                    
                    EelDamageFlash damageFlash =
                        eelMovement.GetComponentInParent<EelDamageFlash>();

                    if (damageFlash != null)
                    {
                        damageFlash.PlayDamageFlash();
                    }
                }

                ReturnToPool();
            }
        }


        if (team == BulletTeam.Boss)
        {
            if (collision.CompareTag("Player"))
            {
                PlayerHealth playerHealth = collision.GetComponent<PlayerHealth>();
                if (playerHealth != null)
                {
                    playerHealth.TakeDamage(_damage);
                }

                ReturnToPool();
            }
            
            if (collision.CompareTag("Wall"))
            {
                ReturnToPool();
            }
        }
    }
}
  
