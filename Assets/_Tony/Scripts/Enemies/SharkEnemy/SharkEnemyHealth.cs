using UnityEngine;

public class SharkEnemyHealth : MonoBehaviour
{
    [Header("Health")]
    [Min(1f)]
    [SerializeField] private float maxHealth = 20f;

    [Header("Death")]
    [SerializeField] private Animator animator;
    [SerializeField] private string deathTrigger = "Explode";

    private float currentHealth;
    private bool isDead;

    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float damage)
    {
        if (isDead)
            return;
        
        if (damage <= 0f)
            return;

        currentHealth -= damage;

        if (currentHealth <= 0f)
        {
            Explode();
        }
    }

    public void Explode()
    {
        if (isDead)
            return;

        isDead = true;

        if (animator != null)
        {
            animator.SetTrigger(deathTrigger);
        }
        else
        {
            DestroyEnemy();
        }
    }

    public void DestroyEnemy()
    {
        Destroy(gameObject);
    }
}
