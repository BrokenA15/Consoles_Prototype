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
    [SerializeField] private float lifetime;
    [SerializeField] private float damage;

    [Header("Boss Bullet")]
    [SerializeField] private bool destroyOnBulletCollision = true;
    [SerializeField] private int hitsRequired = 2;
    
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
    private int _currentHits;
    private bool _canDestroyBossBullets;
    private int _bossBulletHitsRequired;

    private bool _hasWave;
    private float _waveAmplitude;
    private float _waveFrequency;
    private float _waveTime;
    private float _previousWaveOffset;
    private Vector2 _wavePerpendicular;
    private EelBossHealth _eelBossHealth;

    private List<BulletBehavior> _activeBehaviors =
        new List<BulletBehavior>();

    public void SetPool(BulletPool pool)
    {
        this._pool = pool;
    }

    public void Initialize(Vector2 direction, float speed, float lifetime, float damage, List<BulletBehaviorData> behaviors)
    {
        this._direction = direction.normalized;

        this._speed = speed;
        this._originalSpeed = speed;

        this.lifetime = lifetime;
        this.damage = damage;

        _remainingLifetime = lifetime;

        _currentHits = 0;

        ResetBehaviors();
        ResetWave();

        if (behaviors != null)
        {
            foreach (BulletBehaviorData behavior in behaviors)
            {
                ApplyBehavior(behavior);
            }
        }

        gameObject.SetActive(true);
    }

    public void SetEelBossHealth( EelBossHealth health)
    {
        _eelBossHealth = health;
    }
    public void InitializeBoss(Vector2 direction, float speed, float damage)
    {
        this._direction = direction.normalized;

        this._speed = speed;
        this._originalSpeed = speed;
        this.damage = damage;
        

        _remainingLifetime = lifetime;

        _currentHits = 0;

        ResetBehaviors();
        ResetWave();

        gameObject.SetActive(true);
    }
    
    private void ResetBehaviors()
    {
        _activeBehaviors.Clear();
    }

    public void Rotate(float rotationSpeed)
    {
        transform.Rotate(
            0f,
            0f,
            rotationSpeed * Time.deltaTime
        );
    }

    public void SetDestroyBossBullets(int hitsRequired)
    {
        _canDestroyBossBullets = true;
        _bossBulletHitsRequired = Mathf.Max(1, hitsRequired);
    }

    public void SetWave(float amplitude, float frequency)
    {
        _hasWave = true;
        _waveAmplitude = amplitude;
        _waveFrequency = frequency;
        _waveTime = 0f;

        _wavePerpendicular = new Vector2(
            -_direction.y,
            _direction.x
        ).normalized;
    }

    private void ResetWave()
    {
        _hasWave = false;

        _waveAmplitude = 0f;
        _waveFrequency = 0f;

        _waveTime = 0f;
        _previousWaveOffset = 0f;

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
        foreach (BulletBehavior behavior in _activeBehaviors)
        {
            behavior.UpdateBehavior(this);
        }
        
        transform.position += (Vector3)(_direction * _speed * Time.deltaTime);

        UpdateWave();
        
        if (_remainingLifetime <= 0f)
        {
            ReturnToPool();
        }
    }

    private void UpdateWave()
    {
        if (!_hasWave)
            return;

        _waveTime += Time.deltaTime;

        float waveOffset =
            Mathf.Sin(
                _waveTime *
                _waveFrequency *
                Mathf.PI *
                2f
            ) *
            _waveAmplitude;

        float waveDelta =
            waveOffset -
            _previousWaveOffset;

        transform.position +=
            (Vector3)(
                _wavePerpendicular *
                waveDelta
            );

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
    
    public void ApplyBehavior(BulletBehaviorData data)
    {
        if (data == null)
            return;

        BulletBehavior behavior = null;

        switch (data.behaviorType)
        {
            case BulletBehaviorData.BehaviorType.Rotate:

                behavior =
                    new RotateBulletBehavior(data.rotationSpeed);

                break;

            case BulletBehaviorData.BehaviorType.DestroyBossBullets:

                behavior =
                    new DestroyBossBulletsBehavior(data.hitsRequired);

                break;

            case BulletBehaviorData.BehaviorType.None:
                return;
        }

        if (behavior != null)
        {
            behavior.Initialize(this);
            _activeBehaviors.Add(behavior);
        }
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
                    bossHealth.TakeDamage(damage);
                }
                
                ReturnToPool();
            }

            if (collision.CompareTag("SharkEnemy"))
            {
                SharkEnemyHealth enemyHealth = collision.GetComponent<SharkEnemyHealth>();

                if (enemyHealth != null)
                {
                    enemyHealth.TakeDamage(damage);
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
                    tentacle.TakeDamage(damage);

                ReturnToPool();
                return;
            }

            EelMovement eelMovement = collision.GetComponentInParent<EelMovement>();

            if (eelMovement != null)
            {
                EelBossHealth eelBossHealth = _pool.GetEelBossHealth();

                if (eelBossHealth != null)
                {
                    eelBossHealth.TakeDamage(damage);
                    
                    EelDamageFlash damageFlash =
                        eelMovement.GetComponentInParent<EelDamageFlash>();

                    if (damageFlash != null)
                    {
                        damageFlash.PlayDamageFlash();
                    }
                }

                ReturnToPool();
            }

            if (collision.CompareTag("BossBullet"))
            {
                if (destroyOnBulletCollision)
                {
                    ReturnToPool();
                }
            }
        }


        if (team == BulletTeam.Boss)
        {
            if (collision.CompareTag("Player"))
            {
                PlayerHealth playerHealth = collision.GetComponent<PlayerHealth>();
                if (playerHealth != null)
                {
                    playerHealth.TakeDamage(damage);
                }

                ReturnToPool();
            }
            
            if (collision.CompareTag("Wall"))
            {
                ReturnToPool();
            }
            
            if (collision.CompareTag("PlayerBullet"))
            {
                if (destroyOnBulletCollision)
                {
                    TakeHit();
                }
            }
        }
    }
    private void TakeHit()
    {
        _currentHits++;

        if (_currentHits >= hitsRequired)
        {
            ReturnToPool();
        }
    }
}
  
