using System.Collections;
using UnityEngine;

public class SharkBulletSpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private BulletPool bulletPool;

    [Header("Charge Trail")]
    [Min(0.01f)]
    [SerializeField] private float spawnSpacing = 0.5f;

    [Min(1)]
    [SerializeField] private int bulletsPerRow = 3;

    [Min(0f)]
    [SerializeField] private float rowSpacing = 0.75f;

    [Header("Bullet")]
    [Min(0f)]
    [SerializeField] private float bulletSpeed = 5f;

    [Min(0f)]
    [SerializeField] private float damage = 10f;

    [Header("Bite")]
    [Min(0f)]
    [SerializeField] private float biteWaveAmplitude = 0.5f;

    [Min(0f)]
    [SerializeField] private float biteWaveFrequency = 2f;
    
    [Header("Wave")]
    [Min(0f)]
    [SerializeField] private float waveAmplitude = 0.5f;

    [Min(0f)]
    [SerializeField] private float waveFrequency = 2f;
    
    [Header("Scream")]
    [Min(1)]
    [SerializeField] private int screamBulletsPerBurst = 8;

    [Min(0f)]
    [SerializeField] private float screamBulletSpeed = 5f;

    [Min(0f)]
    [SerializeField] private float screamDamage = 10f;

    public IEnumerator SpawnChargeTrail(
        Vector2 startPosition,
        Vector2 endPosition,
        float chargeSpeed
    )
    {
        if (bulletPool == null)
            yield break;

        Vector2 direction =
            (endPosition - startPosition).normalized;

        float distance =
            Vector2.Distance(
                startPosition,
                endPosition
            );

        float traveledDistance = 0f;

        while (traveledDistance <= distance)
        {
            Vector2 spawnPosition =
                startPosition +
                direction * traveledDistance;

            SpawnChargeRow(
                spawnPosition,
                direction
            );

            traveledDistance += spawnSpacing;
            
            float waitTime =
                spawnSpacing /
                Mathf.Max(chargeSpeed, 0.01f);

            yield return new WaitForSeconds(
                waitTime
            );
        }
    }

    private void SpawnChargeRow(
        Vector2 centerPosition,
        Vector2 chargeDirection
    )
    {
        Vector2 perpendicularDirection =
            new Vector2(
                -chargeDirection.y,
                chargeDirection.x
            );

        float totalHeight =
            rowSpacing *
            (bulletsPerRow - 1);

        for (int i = 0; i < bulletsPerRow; i++)
        {
            float offset =
                -totalHeight / 2f +
                rowSpacing * i;

            Vector2 spawnPosition =
                centerPosition +
                perpendicularDirection * offset;

            Vector2 bulletDirection;

            if (i == 0)
            {
                bulletDirection =
                    perpendicularDirection * -1f;
            }
            else if (i == bulletsPerRow - 1)
            {
                bulletDirection =
                    perpendicularDirection;
            }
            else
            {
                bulletDirection =
                    -chargeDirection;
            }

            SpawnBullet(
                spawnPosition,
                bulletDirection
            );
        }
    }

    private void SpawnBullet(
        Vector2 position,
        Vector2 direction
    )
    {
        Bullet bullet =
            bulletPool.GetBossBullet();

        if (bullet == null)
            return;

        bullet.transform.position = position;

        bullet.InitializeBoss(
            direction.normalized,
            bulletSpeed,
            damage
        );

        bullet.SetWave(
            waveAmplitude,
            waveFrequency
        );
    }
    
    public void SpawnScreamBurst(
        Vector2 forward,
        float angleOffset
    )
    {
        if (bulletPool == null)
            return;

        Vector2 origin =
            transform.position;

        forward =
            forward.normalized;

        float forwardAngle =
            Mathf.Atan2(
                forward.y,
                forward.x
            ) * Mathf.Rad2Deg;

        float startAngle =
            forwardAngle - 90f;

        float angleStep = 0f;

        if (screamBulletsPerBurst > 1)
        {
            angleStep =
                180f /
                (screamBulletsPerBurst - 1);
        }

        for (int i = 0; i < screamBulletsPerBurst; i++)
        {
            float angle =
                startAngle +
                angleStep * i +
                angleOffset;

            Vector2 direction =
                new Vector2(
                    Mathf.Cos(angle * Mathf.Deg2Rad),
                    Mathf.Sin(angle * Mathf.Deg2Rad)
                );

            SpawnScreamBullet(
                origin,
                direction
            );
        }
    }

    private void SpawnScreamBullet(
        Vector2 position,
        Vector2 direction
    )
    {
        Bullet bullet =
            bulletPool.GetBossBullet();

        if (bullet == null)
            return;

        bullet.transform.position = position;

        bullet.InitializeBoss(
            direction.normalized,
            screamBulletSpeed,
            screamDamage
        );
    }
    
    public void SpawnBiteRing(
        Vector2 origin,
        int bulletCount,
        float bulletSpeed,
        float damage,
        int gapSize,
        float rotationAngle
    )
    {
        if (bulletPool == null)
            return;

        bulletCount =
            Mathf.Max(1, bulletCount);

        float actualAngle =
            360f / bulletCount;

        int gapCenterIndex =
            0;

        for (int i = 0; i < bulletCount; i++)
        {
            int distanceFromGap =
                Mathf.Abs(
                    i - gapCenterIndex
                );

            int wrappedDistance =
                Mathf.Min(
                    distanceFromGap,
                    bulletCount - distanceFromGap
                );

            if (wrappedDistance <
                Mathf.CeilToInt(gapSize / 2f))
            {
                continue;
            }

            float angle =
                rotationAngle +
                actualAngle * i;

            float radians =
                angle * Mathf.Deg2Rad;

            Vector2 direction =
                new Vector2(
                    Mathf.Cos(radians),
                    Mathf.Sin(radians)
                ).normalized;

            SpawnBiteBullet(
                origin,
                direction,
                bulletSpeed,
                damage
            );
        }
    }

    private void SpawnBiteBullet(
        Vector2 position,
        Vector2 direction,
        float bulletSpeed,
        float damage
    )
    {
        Bullet bullet =
            bulletPool.GetBossBullet();

        if (bullet == null)
            return;

        bullet.transform.position =
            position;

        bullet.InitializeBoss(
            direction.normalized,
            bulletSpeed,
            damage
        );
        
        bullet.SetWave(
            biteWaveAmplitude,
            biteWaveFrequency
        );
    }
}