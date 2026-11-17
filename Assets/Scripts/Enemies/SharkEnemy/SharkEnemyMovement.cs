
using UnityEngine;
using Random = UnityEngine.Random;

[RequireComponent(typeof(Rigidbody2D))]
public class SharkEnemyMovement : MonoBehaviour
{
    [Header("Movement")]
    [Min(0f)]
    [SerializeField] private float movementSpeed = 3f;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private bool spriteFacesRightByDefault = true;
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

    private Rigidbody2D _rb;
    private float _waveTime;
    private float _shootTimer;
    private float _stopTimer;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    private void Start()
    {
        if (player == null)
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

            if (playerObject != null)
                player = playerObject.transform;
        }

        _waveTime = Random.Range(0f, Mathf.PI * 2f);
        _shootTimer = shootInterval;
    }

    private void FixedUpdate()
    {
        if (PauseManager.Instance != null &&
            PauseManager.Instance.IsPaused)
        {
            _rb.linearVelocity = Vector2.zero;
            _rb.angularVelocity = 0f;
            return;
        }

        if (player == null)
            return;
        
        UpdateSpriteFacing();
        
        if (_stopTimer > 0f)
        {
            _stopTimer -= Time.fixedDeltaTime;
            _rb.linearVelocity = Vector2.zero;
            return;
        }

        _shootTimer -= Time.fixedDeltaTime;

        if (_shootTimer <= 0f)
        {
            ShootCone();

            _stopTimer = stopDuration;
            _shootTimer = shootInterval;

            _rb.linearVelocity = Vector2.zero;
            return;
        }
        MoveTowardsPlayer();
    }

    private void MoveTowardsPlayer()
    {
        Vector2 currentPosition = _rb.position;
        Vector2 toPlayer = (Vector2)player.position - currentPosition;

        if (toPlayer.sqrMagnitude <= 0.01f)
            return;

        Vector2 forward = toPlayer.normalized;
        Vector2 perpendicular = new Vector2(-forward.y, forward.x);

        _waveTime += Time.fixedDeltaTime * waveFrequency;

        float waveOffset = Mathf.Sin(_waveTime) * waveAmplitude;

        Vector2 movementDirection = (forward + perpendicular * waveOffset).normalized;

        Vector2 newPosition = currentPosition + movementDirection *
                              movementSpeed * Time.fixedDeltaTime;

        _rb.MovePosition(newPosition);
    }

    private void ShootCone()
    {
        if (bulletPrefab == null || player == null)
            return;

        Vector2 origin = shootPoint != null
            ? (Vector2)shootPoint.position
            : _rb.position;

        Vector2 direction =
            ((Vector2)player.position - origin).normalized;

        SpawnBullet(origin, Rotate(direction, -coneAngle));
        SpawnBullet(origin, direction);
        SpawnBullet(origin, Rotate(direction, coneAngle));
    }

    private void SpawnBullet(Vector2 origin, Vector2 direction)
    {
        GameObject bulletObject = Instantiate(
            bulletPrefab, origin, Quaternion.identity);

        SharkEnemyBullet bullet =
            bulletObject.GetComponent<SharkEnemyBullet>();

        if (bullet != null)
        {
            bullet.Initialize(direction, bulletSpeed, bulletDamage);
        }
    }
    private void UpdateSpriteFacing()
    {
        if (spriteRenderer == null || player == null)
            return;

        Vector2 directionToPlayer = (Vector2)player.position - _rb.position;

        if (Mathf.Abs(directionToPlayer.x) > 0.01f)
        {
            bool playerIsOnRight = directionToPlayer.x > 0f;

            spriteRenderer.flipX = spriteFacesRightByDefault
                ? !playerIsOnRight : playerIsOnRight;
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
