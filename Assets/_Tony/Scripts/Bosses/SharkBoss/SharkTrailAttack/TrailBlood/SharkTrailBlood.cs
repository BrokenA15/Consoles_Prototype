using UnityEngine;

public class SharkTrailBlood : MonoBehaviour
{
    [Header("Blood")]
    [SerializeField] private SharkTrailBloodPool bloodPool;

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
        if (bloodPool == null)
            return;

        
        SharkTrailBloodDrop bloodDrop =
            bloodPool.GetBloodDrop();

        if (bloodDrop == null)
            return;
        
        bloodDrop.transform.position = transform.position;

        bloodDrop.gameObject.SetActive(true);
        if (trailParent != null)
        {
            bloodDrop.transform.SetParent(trailParent);
        }
        
        float rotation =
            Random.Range(
                -randomRotation,
                randomRotation
            );

        bloodDrop.transform.rotation = Quaternion.Euler(0f, 0f, rotation);

        float scaleMultiplier =
            Random.Range(
                1f - randomScale,
                1f + randomScale
            );

        bloodDrop.transform.localScale = Vector3.one * scaleMultiplier;
    }
    
    public void SetBloodPool(
        SharkTrailBloodPool bloodPool
    )
    {
        this.bloodPool = bloodPool;
    }
}
