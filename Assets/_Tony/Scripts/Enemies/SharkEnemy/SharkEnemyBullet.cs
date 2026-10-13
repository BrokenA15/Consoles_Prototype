using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class SharkEnemyBullet : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float lifetime = 5f;

    private Vector2 direction;
    private float speed;
    private float damage;
    private float remainingLifetime;
    private bool initialized;

    public void Initialize(
        Vector2 bulletDirection,
        float bulletSpeed,
        float bulletDamage)
    {
        direction = bulletDirection.normalized;
        speed = bulletSpeed;
        damage = bulletDamage;
        remainingLifetime = lifetime;
        initialized = true;
    }

    private void Update()
    {
        if (IsPaused() || !initialized)
            return;

        transform.position +=
            (Vector3)(direction * speed * Time.deltaTime);

        remainingLifetime -= Time.deltaTime;

        if (remainingLifetime <= 0f)
            Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (IsPaused())
            return;

        if (!other.CompareTag("Player"))
            return;

        PlayerHealth playerHealth =
            other.GetComponentInParent<PlayerHealth>();

        if (playerHealth != null)
            playerHealth.TakeDamage(damage);

        Destroy(gameObject);
    }

    private bool IsPaused()
    {
        return PauseManager.Instance != null &&
               PauseManager.Instance.IsPaused;
    }
}