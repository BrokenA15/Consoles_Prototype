
using UnityEngine;
using Random = UnityEngine.Random;

[RequireComponent(typeof(Rigidbody2D))]
public class SharkEnemyMovement : MonoBehaviour
{
    [Header("Movement")]
    [Min(0f)]
    [SerializeField] private float movementSpeed = 3f;

    [Min(0f)]
    [SerializeField] private float waveAmplitude = 1f;

    [Min(0f)]
    [SerializeField] private float waveFrequency = 3f;

    [Header("Target")]
    [SerializeField] private Transform player;

    [Header("Shooting")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform shootPoint;

    [Min(0f)]
    [SerializeField] private float shootInterval = 3f;

    [Min(0f)]
    [SerializeField] private float stopDuration = 1f;

    [Min(0f)]
    [SerializeField] private float coneAngle = 25f;

    [Min(0f)]
    [SerializeField] private float bulletSpeed = 7f;

    [Min(0f)]
    [SerializeField] private float bulletDamage = 10f;

    private Rigidbody2D rb;
    private float waveTime;
    private float shootTimer;
    private float stopTimer;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        if (player == null)
        {
            GameObject playerObject =
                GameObject.FindGameObjectWithTag("Player");

            if (playerObject != null)
                player = playerObject.transform;
        }

        waveTime = Random.Range(0f, Mathf.PI * 2f);
        shootTimer = shootInterval;
    }

    private void FixedUpdate()
    {
        if (PauseManager.Instance != null &&
            PauseManager.Instance.IsPaused)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
            return;
        }

        if (player == null)
            return;

        // Stay still after shooting.
        if (stopTimer > 0f)
        {
            stopTimer -= Time.fixedDeltaTime;
            rb.linearVelocity = Vector2.zero;
            return;
        }

        // Shooting cooldown.
        shootTimer -= Time.fixedDeltaTime;

        if (shootTimer <= 0f)
        {
            ShootCone();

            stopTimer = stopDuration;
            shootTimer = shootInterval;

            rb.linearVelocity = Vector2.zero;
            return;
        }

        MoveTowardsPlayer();
    }

    private void MoveTowardsPlayer()
    {
        Vector2 currentPosition = rb.position;
        Vector2 toPlayer =
            (Vector2)player.position - currentPosition;

        if (toPlayer.sqrMagnitude <= 0.01f)
            return;

        Vector2 forward = toPlayer.normalized;
        Vector2 perpendicular =
            new Vector2(-forward.y, forward.x);

        waveTime +=
            Time.fixedDeltaTime * waveFrequency;

        float waveOffset =
            Mathf.Sin(waveTime) * waveAmplitude;

        Vector2 movementDirection =
            (forward + perpendicular * waveOffset).normalized;

        Vector2 newPosition =
            currentPosition +
            movementDirection *
            movementSpeed *
            Time.fixedDeltaTime;

        rb.MovePosition(newPosition);
    }

    private void ShootCone()
    {
        if (bulletPrefab == null || player == null)
            return;

        Vector2 origin = shootPoint != null
            ? (Vector2)shootPoint.position
            : rb.position;

        Vector2 direction =
            ((Vector2)player.position - origin).normalized;

        // Three shots: left, center and right.
        SpawnBullet(origin, Rotate(direction, -coneAngle));
        SpawnBullet(origin, direction);
        SpawnBullet(origin, Rotate(direction, coneAngle));
    }

    private void SpawnBullet(
        Vector2 origin,
        Vector2 direction)
    {
        GameObject bulletObject = Instantiate(
            bulletPrefab,
            origin,
            Quaternion.identity
        );

        SharkEnemyBullet bullet =
            bulletObject.GetComponent<SharkEnemyBullet>();

        if (bullet != null)
        {
            bullet.Initialize(
                direction,
                bulletSpeed,
                bulletDamage
            );
        }
        else
        {
            Debug.LogWarning(
                "The bullet prefab needs a SharkEnemyBullet component.",
                bulletObject
            );
        }
    }

    private Vector2 Rotate(Vector2 direction, float angle)
    {
        float radians = angle * Mathf.Deg2Rad;
        float sin = Mathf.Sin(radians);
        float cos = Mathf.Cos(radians);

        return new Vector2(
            direction.x * cos - direction.y * sin,
            direction.x * sin + direction.y * cos
        );
    }
}
