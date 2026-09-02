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
    //Color pa la bitacora de mientras
    private Color originalColor;

    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;

    private void Start()
    {
        currentHealth = maxHealth;

        //Colorsiño
        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }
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

    public void EstablecerInvulnerabilidad(bool estado)
    {
        isInvulnerable = estado;
    }



    public void Curar(float cantidad)
    {
        
        if (currentHealth <= 0f) return;

        currentHealth += cantidad;

        
        currentHealth = Mathf.Min(currentHealth, maxHealth);

       //Igual color 
        StartCoroutine(EfectoCuracion());
    }

    //Color 

    private IEnumerator EfectoCuracion()
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.color = Color.green; 
            yield return new WaitForSeconds(0.2f); 
            spriteRenderer.color = originalColor; 
        }
    }


    private void Die()
    {
        Debug.Log("Game Over");

      
    }
}
