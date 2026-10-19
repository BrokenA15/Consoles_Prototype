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

    private Vector2 direction; 
    private float speed;
    private float originalSpeed;
    private float remainingLifetime;
   
    private BulletPool pool;
    private float deathTime;
    private float slowDownStartTime;
    private int currentHits;
    private bool canDestroyBossBullets;
    private int bossBulletHitsRequired;

    private bool hasWave;
    private float waveAmplitude;
    private float waveFrequency;
    private float waveTime;
    private float previousWaveOffset;
    private Vector2 wavePerpendicular;
    private EelBossHealth eelBossHealth;

    private List<BulletBehavior> activeBehaviors =
        new List<BulletBehavior>();

    public void SetPool(BulletPool pool)
    {
        this.pool = pool;
    }

    public void Initialize(Vector2 direction, float speed, float lifetime, float damage, List<BulletBehaviorData> behaviors)
    {
        this.direction = direction.normalized;

        this.speed = speed;
        this.originalSpeed = speed;

        this.lifetime = lifetime;
        this.damage = damage;

        remainingLifetime = lifetime;

        currentHits = 0;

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
        eelBossHealth = health;
    }
    public void InitializeBoss(Vector2 direction, float speed, float damage)
    {
        this.direction = direction.normalized;

        this.speed = speed;
        this.originalSpeed = speed;
        this.damage = damage;
        

        remainingLifetime = lifetime;

        currentHits = 0;

        ResetBehaviors();
        ResetWave();

        gameObject.SetActive(true);
    }
    
    private void ResetBehaviors()
    {
        activeBehaviors.Clear();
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
        canDestroyBossBullets = true;
        bossBulletHitsRequired = Mathf.Max(1, hitsRequired);
    }

    public void SetWave(float amplitude, float frequency)
    {
        hasWave = true;
        waveAmplitude = amplitude;
        waveFrequency = frequency;
        waveTime = 0f;

        wavePerpendicular = new Vector2(
            -direction.y,
            direction.x
        ).normalized;
    }

    private void ResetWave()
    {
        hasWave = false;

        waveAmplitude = 0f;
        waveFrequency = 0f;

        waveTime = 0f;
        previousWaveOffset = 0f;

        wavePerpendicular = Vector2.zero;
    }

    private void Update()
    {
        if (PauseManager.Instance != null && PauseManager.Instance.IsPaused)
        {
            return;
        }

        remainingLifetime -= Time.deltaTime;
        
        UpdateSpeed();
        foreach (BulletBehavior behavior in activeBehaviors)
        {
            behavior.UpdateBehavior(this);
        }
        
        transform.position += (Vector3)(direction * speed * Time.deltaTime);

        UpdateWave();
        
        if (remainingLifetime <= 0f)
        {
            ReturnToPool();
        }
    }

    private void UpdateWave()
    {
        if (!hasWave)
            return;

        waveTime += Time.deltaTime;

        float waveOffset =
            Mathf.Sin(
                waveTime *
                waveFrequency *
                Mathf.PI *
                2f
            ) *
            waveAmplitude;

        float waveDelta =
            waveOffset -
            previousWaveOffset;

        transform.position +=
            (Vector3)(
                wavePerpendicular *
                waveDelta
            );

        previousWaveOffset = waveOffset;
    }


    private void UpdateSpeed()
    {
        if (slowDownDuration <= 0f)
            return;

        if (remainingLifetime > slowDownDuration)
        {
            return;
        }

        float elapsed = slowDownDuration - remainingLifetime;

        float progress = elapsed / slowDownDuration;
        progress = Mathf.Clamp01(progress);

        float targetSpeed = originalSpeed * finalSpeedMultiplier;

        speed = Mathf.Lerp(originalSpeed, targetSpeed, progress);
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
            activeBehaviors.Add(behavior);
        }
    }
    
    private void ReturnToPool()
    {
        if (pool != null)
        {
            pool.ReturnBullet(this);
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

            EelMovement eelMovement = collision.GetComponentInParent<EelMovement>();

            if (eelMovement != null)
            {
                EelBossHealth eelBossHealth = pool.GetEelBossHealth();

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
        currentHits++;

        if (currentHits >= hitsRequired)
        {
            ReturnToPool();
        }
    }
}
  
