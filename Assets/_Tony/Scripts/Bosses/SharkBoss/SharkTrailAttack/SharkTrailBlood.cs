using UnityEngine;

public class SharkTrailBlood : MonoBehaviour
{
    [Header("Blood")]
    [SerializeField] private GameObject bloodPrefab;

    [Min(0.01f)]
    [SerializeField] private float spawnSpacing = 0.3f;

    [Header("Randomization")]
    [Min(0f)]
    [SerializeField] private float randomRotation = 180f;

    [Min(0f)]
    [SerializeField] private float randomScale = 0.15f;

    [Header("Organization")]
    [SerializeField] private Transform trailParent;

    private Vector2 lastPosition;
    private float distanceSinceLastSpawn;

    private void Start()
    {
        lastPosition = transform.position;
        distanceSinceLastSpawn = 0f;
    }

    private void Update()
    {
        Vector2 currentPosition = transform.position;

        float distance =
            Vector2.Distance(
                lastPosition,
                currentPosition
            );

        distanceSinceLastSpawn += distance;

        while (distanceSinceLastSpawn >= spawnSpacing)
        {
            SpawnBlood();

            distanceSinceLastSpawn -= spawnSpacing;
        }

        lastPosition = currentPosition;
    }

    private void SpawnBlood()
    {
        if (bloodPrefab == null)
            return;

        Vector2 spawnPosition =
            transform.position;

        GameObject blood =
            Instantiate(
                bloodPrefab,
                spawnPosition,
                Quaternion.identity,
                trailParent
            );

        float rotation =
            Random.Range(
                -randomRotation,
                randomRotation
            );

        blood.transform.rotation =
            Quaternion.Euler(
                0f,
                0f,
                rotation
            );

        float scaleMultiplier =
            Random.Range(
                1f - randomScale,
                1f + randomScale
            );

        blood.transform.localScale *=
            scaleMultiplier;
    }
}
