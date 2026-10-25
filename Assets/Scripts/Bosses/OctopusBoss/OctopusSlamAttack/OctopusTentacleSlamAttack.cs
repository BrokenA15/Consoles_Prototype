
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "OctopusTentacleSlamAttack",
    menuName = "Octopus/Attacks/Tentacle Slam"
)]
public class OctopusTentacleSlamAttack : OctopusAttackData
{
    private enum SlamPattern
    {
        EdgeSlam,
        CrossSlam
    }

    [Header("Prefabs")]
    [SerializeField] private GameObject warningPrefab;
    [SerializeField] private GameObject tentacleSlamPrefab;

    [Header("Timing")]
    [SerializeField, Min(0f)] private float warningDuration = 1f;
    [SerializeField, Min(0.01f)] private float impactEffectDuration = 1f;
    [SerializeField, Min(0f)] private float enemySpawnDelay = 1f;

    [Header("Arena")]
    [SerializeField, Min(0.1f)] private float arenaHeight = 12f;

    [SerializeField, Min(0.01f)] private float rectangleBaseLength = 1f;

    [Header("Edge Slam")]
    [SerializeField, Min(0f)] private float edgeSlamDepth = 2f;

    [Header("Phase 1 Bullets")]
    [SerializeField, Min(1)] private int phase1BulletCount = 8;
    [SerializeField, Min(0f)] private float phase1BulletSpeed = 5f;
    [SerializeField, Min(0f)] private float phase1Damage = 10f;
    [SerializeField, Min(0)] private int phase1EnemiesPerImpact = 1;

    [Header("Phase 2 Bullets")]
    [SerializeField, Min(1)] private int phase2BulletCount = 12;
    [SerializeField, Min(0f)] private float phase2BulletSpeed = 5f;
    [SerializeField, Min(0f)] private float phase2Damage = 10f;
    [SerializeField, Min(0)] private int phase2EnemiesPerImpact = 2;

    public override IEnumerator Execute(OctopusAttackController controller)
    {
        if (controller == null ||
            controller.BossHealth == null ||
            controller.BulletPool == null ||
            controller.PlayerTransform == null ||
            warningPrefab == null ||
            tentacleSlamPrefab == null)
        {
            yield break;
        }

        var points = controller.InkPoints;

        if (points == null || points.Count < 2)
        {
            yield break;
        }

        bool phase2 = controller.BossHealth.CurrentPhase == BossHealth.BossPhase.Phase2;

        int bulletCount = phase2 ? phase2BulletCount : phase1BulletCount;
        float bulletSpeed = phase2 ? phase2BulletSpeed : phase1BulletSpeed;

        float damage = phase2 ? phase2Damage : phase1Damage;

        int enemiesPerImpact = phase2 ? phase2EnemiesPerImpact : phase1EnemiesPerImpact;

        SlamPattern pattern = (SlamPattern)Random.Range(0, 2);

        Transform leftPoint = GetRandomPoint(
            points, 0, points.Count / 2);

        Transform rightPoint = GetRandomPoint(
            points, points.Count / 2, points.Count);

        if (leftPoint == null || rightPoint == null)
            yield break;

        Vector3 leftImpactPosition;
        Vector3 rightImpactPosition;

        GameObject leftWarning;
        GameObject rightWarning;

        if (pattern == SlamPattern.EdgeSlam)
        {
            leftImpactPosition = leftPoint.position + Vector3.up * edgeSlamDepth;

            rightImpactPosition = rightPoint.position + Vector3.up * edgeSlamDepth;

            leftWarning = CreateBeam(warningPrefab, leftPoint.position,
                leftPoint.position + Vector3.up * arenaHeight);

            rightWarning = CreateBeam(warningPrefab, rightPoint.position,
                rightPoint.position + Vector3.up * arenaHeight);
        }
        else
        {
            Vector3 playerPosition =
                controller.PlayerTransform.position;

            leftImpactPosition = playerPosition;
            rightImpactPosition = playerPosition;

            leftWarning = CreateBeam(warningPrefab,
                leftPoint.position, playerPosition);

            rightWarning = CreateBeam(warningPrefab,
                rightPoint.position, playerPosition);
        }

        yield return PauseUtility.WaitForSecondsPausable(warningDuration);

        if (leftWarning != null)
            Destroy(leftWarning);

        if (rightWarning != null)
            Destroy(rightWarning);

        if (controller == null || controller.BossHealth == null || controller.BulletPool == null)
        {
            yield break;
        }

        GameObject leftImpact = SpawnImpact(controller, leftImpactPosition,
            leftPoint.position, bulletCount, bulletSpeed, damage);

        GameObject rightImpact = SpawnImpact(controller, rightImpactPosition,
            rightPoint.position, bulletCount, bulletSpeed, damage);

        yield return PauseUtility.WaitForSecondsPausable(impactEffectDuration);

        if (leftImpact != null)
            Destroy(leftImpact);

        if (rightImpact != null)
            Destroy(rightImpact);

        if (enemySpawnDelay > 0f)
        {
            yield return PauseUtility.WaitForSecondsPausable(enemySpawnDelay);
        }

        if (controller == null || controller.BossHealth == null)
        {
            yield break;
        }

        if (controller.EnemySpawner != null)
        {
            controller.EnemySpawner.SpawnEnemiesAt(leftImpactPosition, enemiesPerImpact);

            controller.EnemySpawner.SpawnEnemiesAt(rightImpactPosition, enemiesPerImpact);
        }
    }

    private Transform GetRandomPoint(IReadOnlyList<Transform> points, int startIndex, int endIndex)
    {
        List<Transform> validPoints = new List<Transform>();

        for (int i = startIndex; i < endIndex; i++)
        {
            if (points[i] != null)
                validPoints.Add(points[i]);
        }

        if (validPoints.Count == 0)
            return null;

        return validPoints[Random.Range(0, validPoints.Count)];
    }

    private GameObject SpawnImpact(OctopusAttackController controller, Vector3 impactPosition,
        Vector3 origin, int bulletCount, float bulletSpeed, float damage)
    {
        Vector2 direction = (Vector2)(impactPosition - origin);

        float angle = direction.sqrMagnitude > 0.001f
            ? Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg : 90f;

        GameObject impact = Instantiate(tentacleSlamPrefab, impactPosition,
            Quaternion.Euler(0f, 0f, angle));

        SpawnCircularBurst(controller.BulletPool, impactPosition,
            bulletCount, bulletSpeed, damage);

        return impact;
    }

    private void SpawnCircularBurst(BulletPool bulletPool, Vector2 origin,
        int bulletCount, float bulletSpeed, float damage)
    {
        if (bulletCount <= 0)
            return;

        float angleStep = 360f / bulletCount;
        float startingAngle = Random.Range(0f, 360f);

        for (int i = 0; i < bulletCount; i++)
        {
            float angle = startingAngle + angleStep * i;
            float radians = angle * Mathf.Deg2Rad;

            Vector2 direction = new Vector2(Mathf.Cos(radians), Mathf.Sin(radians));

            Bullet bullet = bulletPool.GetBossBullet();

            if (bullet == null)
                continue;

            bullet.transform.position = origin;
            bullet.InitializeBoss(direction.normalized, bulletSpeed, damage);
        }
    }

    private GameObject CreateBeam(GameObject prefab, Vector3 start, Vector3 end)
    {
        Vector3 direction = end - start;
        float length = direction.magnitude;

        if (length <= 0.01f)
            return null;

        Vector3 midpoint = (start + end) * 0.5f;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        GameObject beam = Instantiate(prefab, midpoint,
            Quaternion.Euler(0f, 0f, angle));

        Vector3 scale = beam.transform.localScale;
        scale.x *= length / rectangleBaseLength;
        beam.transform.localScale = scale;

        return beam;
    }
}
