using UnityEngine;

public class SharkContactDamage : MonoBehaviour
{
    [Header("Damage")]
    [Min(0f)]
    [SerializeField] private float damage = 10f;

    [Header("Knockback")]
    [Min(0f)]
    [SerializeField] private float knockbackForce = 8f;

    [Min(0f)]
    [SerializeField] private float knockbackDuration = 0.15f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
        MovimientoJugador playerMovement = other.GetComponent<MovimientoJugador>();

        if (playerHealth == null || playerMovement == null)
        {
            return;
        }
        if (!playerMovement.CanReceiveKnockback())
            return;

        playerHealth.TakeDamage(damage);

        Vector2 knockbackDirection;

        if (other.transform.position.x > transform.position.x)
        {
            knockbackDirection = Vector2.up;
        }
        else
        {
            knockbackDirection = Vector2.down;
        }

        playerMovement.ApplyKnockback(
            knockbackDirection,
            knockbackForce,
            knockbackDuration
        );
    }
}