using System.Collections;
using UnityEngine;

public class SharkScreamAttack : SharkAttack
{
    private SharkScreamAttackData data;
    private float screamRotation;
    private float screamRotationDirection = 1f;
    
    public SharkScreamAttack(
        SharkAttackController controller,
        SharkScreamAttackData data
    ) : base(controller)
    {
        this.data = data;
    }

    public override IEnumerator Execute()
    {
        screamRotation = 0f;
        screamRotationDirection = 1f;
        
        yield return new WaitForSeconds(
            data.preparationTime
        );

        int enemyCount =
            GetEnemyCount();

        yield return controller.StartCoroutine(
            Scream(enemyCount)
        );
    }

    private IEnumerator Scream(int enemyCount)
    {
        float attackEndTime =
            Time.time +
            data.screamDuration;

        float enemyInterval =
            data.screamDuration /
            Mathf.Max(enemyCount, 1);

        float nextEnemyTime =
            Time.time;

        float nextBubbleTime =
            Time.time;

        int spawnedEnemies = 0;

        while (Time.time < attackEndTime)
        {
            BossHealth.BossPhase currentPhase =
                controller.BossHealth.CurrentPhase;

            float bubbleInterval =
                GetBubbleInterval(
                    currentPhase
                );

            // Burbujas.
            if (Time.time >= nextBubbleTime)
            {
                SpawnBubbleBurst();

                nextBubbleTime =
                    Time.time +
                    bubbleInterval;
            }

            // Enemigos.
            if (spawnedEnemies < enemyCount &&
                Time.time >= nextEnemyTime)
            {
                SpawnEnemy();

                spawnedEnemies++;

                nextEnemyTime =
                    Time.time +
                    enemyInterval;
            }

            yield return null;
        }
    }

    private int GetEnemyCount()
    {
        BossHealth.BossPhase currentPhase =
            controller.BossHealth.CurrentPhase;

        if (currentPhase ==
            BossHealth.BossPhase.Phase1)
        {
            return Random.Range(
                data.phase1MinEnemies,
                data.phase1MaxEnemies + 1
            );
        }

        return Random.Range(
            data.phase2MinEnemies,
            data.phase2MaxEnemies + 1
        );
    }

    private float GetBubbleInterval(
        BossHealth.BossPhase phase
    )
    {
        if (phase ==
            BossHealth.BossPhase.Phase1)
        {
            return data.phase1BubbleInterval;
        }

        return data.phase2BubbleInterval;
    }

    private void SpawnBubbleBurst()
    {
        if (controller.SharkBulletSpawner == null)
            return;

        Vector2 sharkPosition =
            controller.SharkMovement.transform.position;

        Vector2 arenaMinBounds =
            controller.SharkMovement.GetArenaMinBounds();

        Vector2 arenaMaxBounds =
            controller.SharkMovement.GetArenaMaxBounds();

        Vector2 arenaCenter =
            (arenaMinBounds + arenaMaxBounds) * 0.5f;

        Vector2 forward =
            (arenaCenter - sharkPosition).normalized;

        controller.SharkBulletSpawner
            .SpawnScreamBurst(
                forward,
                screamRotation
            );

        screamRotation +=
            data.screamRotationStep *
            screamRotationDirection;

        if (screamRotation >= data.screamRotationLimit)
        {
            screamRotation =
                data.screamRotationLimit;

            screamRotationDirection = -1f;
        }
        else if (screamRotation <= -data.screamRotationLimit)
        {
            screamRotation =
                -data.screamRotationLimit;

            screamRotationDirection = 1f;
        }
    }                       

    private void SpawnEnemy()
    {
        if (controller.SharkEnemySpawner == null)
            return;

        Vector2 minBounds =
            controller.SharkMovement
                .GetArenaMinBounds();

        Vector2 maxBounds =
            controller.SharkMovement
                .GetArenaMaxBounds();

        controller.SharkEnemySpawner
            .SpawnEnemies(
                1,
                minBounds,
                maxBounds
            );
    }
}