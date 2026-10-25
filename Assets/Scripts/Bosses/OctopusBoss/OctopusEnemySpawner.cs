using UnityEngine;

public class OctopusEnemySpawner : MonoBehaviour
{
    [Header("Enemy")]
    [SerializeField] private GameObject enemyPrefab;

    [Header("Spawn Settings")]
    [SerializeField, Min(0f)] private float spawnRadius = 0.75f;

    public void SpawnEnemiesAt(Vector3 position, int amount)
    {
        if (enemyPrefab == null || amount <= 0)
            return;

        for (int i = 0; i < amount; i++)
        {
            Vector2 offset = Random.insideUnitCircle * spawnRadius;

            Vector3 spawnPosition = new Vector3(position.x + offset.x,
                position.y + offset.y, position.z);

            Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
        }
    }
}