using UnityEngine;

public class SharkEnemySpawner : MonoBehaviour
{
    [Header("Enemy")]
    [SerializeField] private GameObject enemyPrefab;

    [Header("Spawn")]
    [Min(0f)]
    [SerializeField] private float spawnMargin = 1f;

    public void SpawnEnemies(
        int amount,
        Vector2 minBounds,
        Vector2 maxBounds
    )
    {
        if (enemyPrefab == null)
        {
            return;
        }

        for (int i = 0; i < amount; i++)
        {
            Vector2 spawnPosition =
                GetRandomSpawnPosition(
                    minBounds,
                    maxBounds
                );

            Instantiate(
                enemyPrefab,
                spawnPosition,
                Quaternion.identity
            );
        }
    }

    private Vector2 GetRandomSpawnPosition(
        Vector2 minBounds,
        Vector2 maxBounds
    )
    {
        float x = Random.Range(
            minBounds.x + spawnMargin,
            maxBounds.x - spawnMargin
        );

        float y = Random.Range(
            minBounds.y + spawnMargin,
            maxBounds.y - spawnMargin
        );

        return new Vector2(
            x,
            y
        );
    }
}
