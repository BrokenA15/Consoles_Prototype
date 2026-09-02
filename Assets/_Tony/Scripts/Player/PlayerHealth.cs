using System.Collections;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private float maxHealth = 100f;

    [SerializeField]private float currentHealth;

    
    [Header("Invulnerability")]
    [SerializeField] private float invulnerabilityDuration = 2f;
    [SerializeField] private float blinkInterval = 0.1f;
    
    [Header("References")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    
    private bool isInvulnerable;
    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;

    private void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float damage)
    {
        if (currentHealth <= 0f)
            return;
        
        if (isInvulnerable)
            return;

        currentHealth -= damage;
        currentHealth = Mathf.Max(currentHealth, 0f);


        if (currentHealth <= 0f)
        {
            Die();
            return;
        }
        StartCoroutine(Invulnerability());

    }

    private IEnumerator Invulnerability()
    {
        isInvulnerable = true;

        float timer = 0f;

        while (timer < invulnerabilityDuration)
        {
            spriteRenderer.enabled = !spriteRenderer.enabled;

            yield return new WaitForSeconds(blinkInterval);

            timer += blinkInterval;
        }

        spriteRenderer.enabled = true;
        isInvulnerable = false;
    }

    
    private void Die()
    {
        Debug.Log("Game Over");

      
    }
}
