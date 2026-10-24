using UnityEngine;
using System.Collections;

[CreateAssetMenu(
    fileName = "OctopusInkSprinklerAttack",
    menuName = "Octopus/Attacks/Ink Sprinkler"
)]
public class OctopusInkSprinklerAttack : OctopusAttackData
{
    [Header("Movement")]
    [SerializeField] private string centerPointTag = "OctopusCenter";
    [SerializeField, Min(0.1f)] private float movementSpeed = 3f;
    [SerializeField, Min(0.01f)] private float positionTolerance = 0.05f;
    
    [Header("Phase 1")]
    [SerializeField, Min(0.1f)] private float phase1Duration = 10f;
    [SerializeField, Min(0.01f)] private float phase1FireInterval = 0.25f;
    [SerializeField, Min(1)] private int phase1BulletCount = 3;
    [SerializeField] private float phase1RotationSpeed = 60f;

    [Header("Phase 2")]
    [SerializeField, Min(0.1f)] private float phase2Duration = 16f;
    [SerializeField, Min(0.01f)] private float phase2FireInterval = 0.15f;
    [SerializeField, Min(1)] private int phase2BulletCount = 4;
    [SerializeField] private float phase2RotationSpeed = 100f;

    [Header("Bullet Settings")]
    [SerializeField, Min(0f)] private float bulletSpeed = 5f;
    [SerializeField, Min(0f)] private float bulletDamage = 10f;

    [Header("Pattern")]
    [SerializeField] private float startingAngle = 0f;
    [SerializeField, Range(0f, 360f)] private float spreadAngle = 30f;

    public override IEnumerator Execute(OctopusAttackController controller)
    {
        if (controller == null ||
            controller.BulletPool == null ||
            controller.BossHealth == null)
        {
            yield break;
        }

        Transform octopusTransform = controller.transform;
        Vector3 originalPosition = octopusTransform.position;
        
        GameObject centerObject = GameObject.FindWithTag(centerPointTag);
        
        if (centerObject != null)
        {
            yield return MoveToPosition(controller, centerObject.transform.position);

            if (controller == null || controller.BossHealth == null)
                yield break;
        }
        
        bool phase2 = controller.BossHealth.CurrentPhase == BossHealth.BossPhase.Phase2;

        float duration = phase2 ? phase2Duration : phase1Duration;
        float fireInterval = phase2
            ? phase2FireInterval : phase1FireInterval;
        
        int bulletCount = phase2
            ? phase2BulletCount : phase1BulletCount;
        
        float rotationSpeed = phase2
            ? phase2RotationSpeed : phase1RotationSpeed;

        float elapsed = 0f;
        float currentAngle = startingAngle;

        while (elapsed < duration)
        {
            if (PauseManager.Instance != null && PauseManager.Instance.IsPaused)
            {
                yield return null;
                continue;
            }

            if (controller.BossHealth == null)
                yield break;

            SpawnSpray(controller.BulletPool,
                controller.transform.position, currentAngle, bulletCount);

            currentAngle += rotationSpeed * fireInterval;
            currentAngle %= 360f;

            float waitTime = Mathf.Min(fireInterval, duration - elapsed);

            yield return PauseUtility.WaitForSecondsPausable(waitTime);
            elapsed += waitTime;
        }
        if (centerObject != null && controller.BossHealth != null)
        {
            yield return MoveToPosition(controller, originalPosition);
        }
    }
    
    private IEnumerator MoveToPosition(
        OctopusAttackController controller, Vector3 targetPosition)
    {
        Transform octopusTransform = controller.transform;

        while (Vector2.Distance(octopusTransform.position,
                   targetPosition) > positionTolerance)
        {
            if (PauseManager.Instance != null && PauseManager.Instance.IsPaused)
            {
                yield return null;
                continue;
            }

            if (controller.BossHealth == null)
                yield break;

            octopusTransform.position = Vector3.MoveTowards(octopusTransform.position,
                targetPosition, movementSpeed * Time.deltaTime);

            yield return null;
        }

        octopusTransform.position = targetPosition;
    }

    private void SpawnSpray(BulletPool bulletPool,
        Vector2 origin, float centerAngle, int bulletCount)
    {
        if (bulletCount <= 0)
            return;

        float angleStep = bulletCount > 1
            ? spreadAngle / (bulletCount - 1) : 0f;

        float startAngle = centerAngle - spreadAngle * 0.5f;

        for (int i = 0; i < bulletCount; i++)
        {
            float angle = startAngle + angleStep * i;
            float radians = angle * Mathf.Deg2Rad;

            Vector2 direction = new Vector2(Mathf.Cos(radians),
                Mathf.Sin(radians));

            Bullet bullet = bulletPool.GetBossBullet();

            if (bullet == null)
                continue;

            bullet.transform.position = origin;

            bullet.InitializeBoss(direction,
                bulletSpeed, bulletDamage);
        }
    }
}
