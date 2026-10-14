using UnityEngine;

public class SharkEnemyDamage : MonoBehaviour
{
    [Header("Damage")]
    [Min(0f)]
    [SerializeField] private float damage = 10f;
    
    private bool hasHitPlayer;
    private SharkEnemyHealth enemyHealth;
    
    private void Awake()
    {
        enemyHealth =
            GetComponent<SharkEnemyHealth>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        TryHitPlayer(collision.gameObject);
    }
    
    private void OnCollisionEnter2D(Collision2D collision)
    {
        TryHitPlayer(collision.gameObject);
    }

    private void TryHitPlayer(GameObject target)
    {
        if (hasHitPlayer)
            return;

        PlayerHealth playerHealth =
            target.GetComponentInParent<PlayerHealth>();

        if (playerHealth == null)
            return;

        hasHitPlayer = true;

        playerHealth.TakeDamage(damage);

        if (enemyHealth != null)
        {
            enemyHealth.Explode();
        }
    }
}
