using UnityEngine;
using System.Collections;

[CreateAssetMenu(
    fileName = "OctopusScreamBurstAttack",
    menuName = "Octopus/Attacks/Scream Burst"
)]
public class OctopusScreamBurstAttack : OctopusAttackData
{
     [Header("Phase 1")]
    [SerializeField, Min(0.1f)] private float phase1Duration = 8f;
    [SerializeField, Min(0f)] private float phase1BurstInterval = 1.5f;
    [SerializeField, Min(1)] private int phase1BulletCount = 9;

    [Header("Phase 2")]
    [SerializeField, Min(0.1f)] private float phase2Duration = 12f;
    [SerializeField, Min(0f)] private float phase2BurstInterval = 1f;
    [SerializeField, Min(1)] private int phase2BulletCount = 13;

    [Header("Bullet Pattern")]
    [SerializeField, Range(1f, 360f)] private float fanAngle = 180f;
    [SerializeField] private float aimAngleOffset = 0f;

    [Header("Bullet Settings")]
    [SerializeField, Min(0f)] private float bulletSpeed = 5f;
    [SerializeField, Min(0f)] private float bulletDamage = 10f;

    public override IEnumerator Execute(OctopusAttackController controller)
    {
        if (controller == null ||
            controller.BulletPool == null ||
            controller.PlayerTransform == null ||
            controller.BossHealth == null)
        {
            yield break;
        }

        bool phase2 = controller.BossHealth.CurrentPhase == BossHealth.BossPhase.Phase2;

        float duration = phase2 ? phase2Duration : phase1Duration;
      
        float burstInterval = phase2
            ? phase2BurstInterval : phase1BurstInterval;
        int bulletCount = phase2
            ? phase2BulletCount : phase1BulletCount;

        float elapsed = 0f;

        while (elapsed < duration)
        {
            if (PauseManager.Instance != null && PauseManager.Instance.IsPaused)
            {
                yield return null;
                continue;
            }

            if (controller.PlayerTransform == null || controller.BossHealth == null)
            {
                yield break;
            }

            Vector2 origin = controller.transform.position;
            Vector2 directionToPlayer = (Vector2)controller.PlayerTransform.position - origin;

            if (directionToPlayer.sqrMagnitude > 0.001f)
            {
                float centerAngle = Mathf.Atan2(directionToPlayer.y,
                        directionToPlayer.x) * Mathf.Rad2Deg + aimAngleOffset;

                SpawnFan(controller.BulletPool,
                    origin, centerAngle, bulletCount);
            }

            float waitTime = Mathf.Min(burstInterval, duration - elapsed);

            yield return PauseUtility.WaitForSecondsPausable(waitTime);
            elapsed += waitTime;
        }
    }

    private void SpawnFan(BulletPool bulletPool, 
        Vector2 origin, float centerAngle, int bulletCount)
    {
        if (bulletCount <= 0)
            return;

        float angleStep = bulletCount > 1
            ? fanAngle / (bulletCount - 1) : 0f;

        float startAngle = centerAngle - fanAngle * 0.5f;

        for (int i = 0; i < bulletCount; i++)
        {
            float angle = startAngle + angleStep * i;
            float radians = angle * Mathf.Deg2Rad;

            Vector2 direction = new Vector2(
                Mathf.Cos(radians), Mathf.Sin(radians));

            Bullet bullet = bulletPool.GetBossBullet();

            if (bullet == null)
                continue;

            bullet.transform.position = origin;

            bullet.InitializeBoss(direction, bulletSpeed, bulletDamage);
        }
    }
}
