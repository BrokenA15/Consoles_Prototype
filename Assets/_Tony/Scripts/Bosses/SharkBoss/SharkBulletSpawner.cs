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

    [Header("Wave")]
    [Min(0f)]
    [SerializeField] private float waveAmplitude = 0.5f;

    [Min(0f)]
    [SerializeField] private float waveFrequency = 2f;

    public void SpawnChargeTrail(
        Vector2 startPosition,
        Vector2 endPosition,
        float chargeSpeed
    )
    {
        if (bulletPool == null)
            return;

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
                // Bottom bullet.
                bulletDirection =
                    perpendicularDirection * -1f;
            }
            else if (i == bulletsPerRow - 1)
            {
                // Top bullet.
                bulletDirection =
                    perpendicularDirection;
            }
            else
            {
                // Center bullet.
                // Travels opposite to the shark.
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
}