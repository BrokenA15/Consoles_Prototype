using System.Collections.Generic;
using UnityEngine;


public class BossShoot : MonoBehaviour
{
    public enum AttackType
    {
        Circular,
        Spiral,

        Flower
    }


    [System.Serializable]
    public class AttackPattern
    {

        [Header("General")] public string attackName;
        public AttackType attackType;
        [Min(0f)]public float weight = 1f;
        [Min(0f)] public float phase2Weight = 1f;
        [Min(0.1f)]public float duration = 5f;
        [Range(0.01f,2.5f)]public float fireRate = 0.5f;
        [Min(1f)]public float bulletSpeed = 5f;
        public float rotationPerShot = 0f;

        [Header("Circular")]
        public float angleBetweenBullets = 90f;
        [HideInInspector]
        public float startingAngle = 0f;
        
        [Header("Spiral")]
        [Min(1f)]public int bulletCount = 2;
        
    }

    [Header("References")] 
    [SerializeField] private BulletPool bulletPool;
    [SerializeField] private BossHealth bossHealth;
    
    [Header("Pattern")]
    [SerializeField] private List<AttackPattern> patterns = new List<AttackPattern>();
    private float bulletDamage = 10f;
    private int currentPatternIndex = -1;
    private float nextShootTime;
    private float patternEndTime;
    private float currentAngle;

    private bool isAttacking = false;
    private bool patternFinished = false;

    public bool IsAttacking => isAttacking;
    public bool IsPatternFinished => patternFinished;

    public int PatternCount => patterns.Count;

    private bool IsPaused()
    {
        return PauseManager.Instance != null && PauseManager.Instance.IsPaused;
    }
    
    private void Update()
    {
        if (bossHealth == null)
            return;

        if (bossHealth.CurrentState == BossHealth.BossState.Dead)
        {
            StopAttacking();
            return;
        }
        
        if (!isAttacking)
            return;
        
        if (patterns.Count == 0)
            return;

        if (IsPaused())
            return;
        
        if (Time.time >= patternEndTime)
        {
            patternFinished = true;
            isAttacking = false;
            return;
        }
        
        if (Time.time >= nextShootTime)
        {
            ShootCurrentPattern();
        }
    }
    
    public void StartAttacking()
    {
        if (bossHealth == null)
            return;

        if (bossHealth.CurrentState == BossHealth.BossState.Dead)
            return;

        if (patterns.Count == 0)
        {

            return;
        }

        if (isAttacking)
            return;

        isAttacking = true;

        patternFinished = false;


    }

    public void StopAttacking()
    {
        if (!isAttacking)
            return;

        isAttacking = false;

        currentPatternIndex = -1;

        nextShootTime = 0f;
        patternEndTime = 0f;

        
    }

    public void StartPattern(int patternIndex)
    {
        if (patternIndex < 0 ||
            patternIndex >= patterns.Count)
        {
            return;
        }

        currentPatternIndex = patternIndex;

        AttackPattern pattern =
            patterns[currentPatternIndex];

        currentAngle = pattern.startingAngle;

        patternEndTime =
            Time.time + pattern.duration;

        nextShootTime = Time.time;

        patternFinished = false;
        isAttacking = true;
    }


    public int GetWeightedRandomPattern()
    {
        bool isPhase2 =
            bossHealth.CurrentPhase == BossHealth.BossPhase.Phase2;
        
        int validPatternCount = 0;
        float totalWeight = 0f;
        
      
        for (int i = 0; i < patterns.Count; i++)
        {
            float currentWeight = isPhase2
                ? patterns[i].phase2Weight
                : patterns[i].weight;
            
            if (currentWeight <= 0f)
                continue;

            if (i == currentPatternIndex)
                continue;

            validPatternCount++;
            totalWeight += currentWeight;
        }


        if (validPatternCount == 0)
        {
            totalWeight = 0f;

            for (int i = 0; i < patterns.Count; i++)
            {
                float currentWeight = isPhase2
                    ? patterns[i].phase2Weight
                    : patterns[i].weight;
                
                if (currentWeight > 0f)
                {
                    totalWeight += currentWeight;
                }
            }

            if (totalWeight <= 0f)
                return -1;

            float randomValue = Random.Range(0f, totalWeight);

            for (int i = 0; i < patterns.Count; i++)
            {
                float currentWeight = isPhase2
                    ? patterns[i].phase2Weight
                    : patterns[i].weight;
                
                if (currentWeight <= 0f)
                    continue;

                if (randomValue < currentWeight)
                {
                    return i;
                }

                randomValue -= currentWeight;
            }

            return -1;
        }
        
        float weightedRandomValue = Random.Range(0f, totalWeight);

        for (int i = 0; i < patterns.Count; i++)
        {
             float currentWeight = isPhase2
                        ? patterns[i].phase2Weight
                        : patterns[i].weight;
             
            if (currentWeight <= 0f)
                continue;
            
            if (i == currentPatternIndex)
                continue;

            if (weightedRandomValue < currentWeight)
                return i;
            
            weightedRandomValue -= currentWeight;
        }

        return -1;
    }

    
    private void ShootCurrentPattern()
    {
        if (IsPaused())
            return;
        
        if (currentPatternIndex < 0 || currentPatternIndex >= patterns.Count)
        {
            return;
        }
        
        AttackPattern pattern = patterns[currentPatternIndex];

        switch (pattern.attackType)
        {
            case AttackType.Circular:
                {
                    ShootCircular(pattern);
                    break;
                }

            case AttackType.Spiral:
                {
                    ShootSpiral(pattern);
                    break;
                }

            case AttackType.Flower:
                {
                    ShootFlower(pattern);
                    break;
                }
        }

        nextShootTime = Time.time + pattern.fireRate;
    }
    
    private void ShootCircular(AttackPattern pattern)
    {
        int bulletCount = Mathf.Max(
            1,
            Mathf.FloorToInt(360f / pattern.angleBetweenBullets)
        );

        float actualAngle = 360f / bulletCount;

        for (int i = 0; i < bulletCount; i++)
        {
            float angle = currentAngle + actualAngle * i;

            ShootBullet(angle, pattern.bulletSpeed);
        }

        currentAngle += pattern.rotationPerShot;
        currentAngle %= 360f;
    }

    private void ShootSpiral(AttackPattern pattern)
    {
        for (int i = 0; i < pattern.bulletCount; i++)
        {
            float angle = currentAngle + pattern.rotationPerShot * i;

            ShootBullet(angle, pattern.bulletSpeed);
        }

        currentAngle += pattern.rotationPerShot;
        currentAngle %= 360f;
    }

    private void ShootFlower(AttackPattern pattern)
    {
        int bulletCount = Mathf.Max(
            1,
            Mathf.FloorToInt(360f / pattern.angleBetweenBullets)
        );

        float actualAngle = 360f / bulletCount;

        for (int i = 0; i < bulletCount; i++)
        {
            float angle = currentAngle + actualAngle * i;

            ShootBullet(angle, pattern.bulletSpeed);
        }

        for (int i = 1; i < bulletCount; i++)
        {
            float angle = currentAngle - actualAngle * i;
            ShootBullet(angle, pattern.bulletSpeed);
        }

        currentAngle += pattern.rotationPerShot;
        currentAngle %= 360f;

    }
    
    private void ShootBullet(float angle, float speed)
    {
        if (IsPaused())
            return;
        
        float radians = angle * Mathf.Deg2Rad;

        Vector2 direction = new Vector2(Mathf.Cos(radians), Mathf.Sin(radians)).normalized;

        Bullet bullet = bulletPool.GetBossBullet();

        if (bullet != null)
        {
            bullet.transform.position = transform.position;
            bullet.transform.rotation = Quaternion.identity;

            bullet.InitializeBoss(direction, speed, bulletDamage);
        }
    }

    private void OnValidate()
    {
        foreach (AttackPattern pattern in patterns)
        {
            pattern.fireRate = Mathf.Max(0.01f, pattern.fireRate);
            pattern.bulletSpeed = Mathf.Max(0f, pattern.bulletSpeed);
            pattern.angleBetweenBullets = Mathf.Clamp(
                pattern.angleBetweenBullets,
                1f,
                360f
            );
            pattern.bulletCount = Mathf.Max(1, pattern.bulletCount);
        }
    }
    
}
