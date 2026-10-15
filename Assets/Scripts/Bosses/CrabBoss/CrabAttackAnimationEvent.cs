using System.Collections;
using UnityEngine;

public class CrabAttackAnimationEvent : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CrabAttackController attackController;
    [SerializeField] private BulletPool bulletPool;
    [SerializeField] private Transform bulletSpawnPoint;
    [SerializeField] private Transform playerTransform;

    [Header("Half Moon Burst")]
    [SerializeField, Min(1)] private int halfMoonBulletsPerWave = 9;
    [SerializeField, Min(1)] private int halfMoonWaveCount = 3;
    [SerializeField, Min(0f)] private float halfMoonWaveInterval = 0.35f;
    [SerializeField, Min(0f)] private float halfMoonBulletSpeed = 5f;
    [SerializeField, Min(0f)] private float halfMoonDamage = 10f;
    [SerializeField] private float halfMoonWaveAmplitude = 0.5f;
    [SerializeField, Min(0f)] private float halfMoonWaveFrequency = 2f;
    [SerializeField] private float halfMoonAngleOffset;

    [Header("Wide Scream Burst")]
    [SerializeField, Min(1)] private int screamBulletsPerWave = 15;
    [SerializeField, Min(1)] private int screamWaveCount = 3;
    [SerializeField, Min(0f)] private float screamWaveInterval = 0.4f;
    [SerializeField, Min(0f)] private float screamBulletSpeed = 5f;
    [SerializeField, Min(0f)] private float screamDamage = 10f;
    [SerializeField, Range(180f, 360f)] private float screamArc = 270f;
    [SerializeField] private float screamAngleOffset;
    
    private Animator[] _animators;
    private bool[] _animatorWasEnabled;
    private bool[] _animatorWasPaused;
    
    private void Awake()
    {
        _animators = GetComponentsInChildren<Animator>(true);

        _animatorWasEnabled = new bool[_animators.Length];
        _animatorWasPaused = new bool[_animators.Length];
    }

    private void Update()
    {
        bool isPaused = PauseManager.Instance != null && PauseManager.Instance.IsPaused;

        for (int i = 0; i < _animators.Length; i++)
        {
            Animator animator = _animators[i];

            if (animator == null)
                continue;

            if (isPaused)
            {
                if (!_animatorWasPaused[i])
                {
                    _animatorWasEnabled[i] = animator.enabled;
                    _animatorWasPaused[i] = true;
                }

                animator.speed = 0f;
            }
            else if (_animatorWasPaused[i])
            {
                animator.speed = 1f;
                animator.enabled = _animatorWasEnabled[i];
                _animatorWasPaused[i] = false;
            }
        }
    }
    
    public void AnimationFinished()
    {
        if (attackController != null)
        {
            attackController.NotifyAttackAnimationFinished();
        }
    }
    
     public void SpawnHalfMoonBurst()
    {
        if (bulletPool == null)
            return;

        StartCoroutine(SpawnHalfMoonBurstRoutine());
    }

    private IEnumerator SpawnHalfMoonBurstRoutine()
    {
        for (int wave = 0; wave < halfMoonWaveCount; wave++)
        {
            SpawnHalfMoonWave();
            if (wave < halfMoonWaveCount - 1)
                yield return PauseUtility.WaitForSecondsPausable(halfMoonWaveInterval);
        }
    }

    private void SpawnHalfMoonWave()
    {
        Vector2 origin = GetSpawnPosition();
        Vector2 forward = GetForwardDirection();

        float forwardAngle = Mathf.Atan2(
            forward.y,
            forward.x
        ) * Mathf.Rad2Deg;

        float startAngle =
            forwardAngle - 90f + halfMoonAngleOffset;

        float angleStep = halfMoonBulletsPerWave > 1
            ? 180f / (halfMoonBulletsPerWave - 1)
            : 0f;

        for (int i = 0; i < halfMoonBulletsPerWave; i++)
        {
            float angle = startAngle + angleStep * i;

            Vector2 direction = new Vector2(
                Mathf.Cos(angle * Mathf.Deg2Rad),
                Mathf.Sin(angle * Mathf.Deg2Rad)
            );

            Bullet bullet = bulletPool.GetBossBullet();

            if (bullet == null)
                continue;

            bullet.transform.position = origin;

            bullet.InitializeBoss(
                direction.normalized,
                halfMoonBulletSpeed,
                halfMoonDamage
            );

            bullet.SetWave(
                halfMoonWaveAmplitude,
                halfMoonWaveFrequency
            );
        }
    }

    public void SpawnWideScreamBurst()
    {
        if (bulletPool == null)
            return;

        StartCoroutine(SpawnWideScreamBurstRoutine());
    }

    private IEnumerator SpawnWideScreamBurstRoutine()
    {
        for (int wave = 0; wave < screamWaveCount; wave++)
        {
            SpawnWideScreamWave();

            if (wave < screamWaveCount - 1)
                yield return PauseUtility.WaitForSecondsPausable(screamWaveInterval);
        }
    }

    private void SpawnWideScreamWave()
    {
        Vector2 origin = GetSpawnPosition();
        Vector2 forward = GetForwardDirection();

        float forwardAngle = Mathf.Atan2(forward.y, forward.x) * Mathf.Rad2Deg;

        float startAngle = forwardAngle - screamArc * 0.5f + screamAngleOffset;

        float angleStep = screamBulletsPerWave > 1 
            ? screamArc / (screamBulletsPerWave - 1) : 0f;

        for (int i = 0; i < screamBulletsPerWave; i++)
        {
            float angle = startAngle + angleStep * i;

            Vector2 direction = new Vector2( 
                Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad));

            Bullet bullet = bulletPool.GetBossBullet();

            if (bullet == null)
                continue;

            bullet.transform.position = origin;

            bullet.InitializeBoss(direction.normalized,
                screamBulletSpeed, screamDamage );
        }
    }

    private Vector2 GetSpawnPosition()
    {
        return bulletSpawnPoint != null ? (Vector2)bulletSpawnPoint.position : (Vector2)transform.position;
    }

    private Vector2 GetForwardDirection()
    {
        if (playerTransform != null)
        {
            Vector2 direction = (Vector2)playerTransform.position - GetSpawnPosition();

            if (direction.sqrMagnitude > 0.001f)
                return direction.normalized;
        }

        return transform.right;
    }
}
