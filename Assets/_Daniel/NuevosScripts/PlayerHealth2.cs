using System.Collections;
using UnityEngine;

public class PlayerHealth2 : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float currentHealth;
    
    [Header("Invulnerability")]
    [SerializeField] private float invulnerabilityDuration = 2f;
    [SerializeField] private float blinkInterval = 0.1f;
    
    [Header("References")]
    [SerializeField] private SpriteRenderer spriteRenderer;

    [Header("UI / Game Over")]
    [Tooltip("Arrastra aquí el GameObject del panel de 'Moriste'")]
    [SerializeField] private GameObject gameOverPanel;
    
    private bool isInvulnerable;
    private Color originalColor;
    private bool isDead = false;

    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;
    public bool IsDead => isDead;

    private void Start()
    {
        currentHealth = maxHealth;
        isDead = false;

        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }

        // Asegurarse de que el panel esté oculto al iniciar el juego
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
    }

    public void TakeDamage(float damage)
    {
        if (isDead)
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
            if (spriteRenderer != null)
                spriteRenderer.enabled = !spriteRenderer.enabled;

            yield return new WaitForSeconds(blinkInterval);
            timer += blinkInterval;
        }

        if (spriteRenderer != null)
            spriteRenderer.enabled = true;
            
        isInvulnerable = false;
    }

    public void EstablecerInvulnerabilidad(bool estado)
    {
        isInvulnerable = estado;
    }

    public void Curar(float cantidad)
    {
        if (isDead) return;

        currentHealth += cantidad;
        currentHealth = Mathf.Min(currentHealth, maxHealth);

        StartCoroutine(EfectoCuracion());
    }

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
        if (isDead) return;
        isDead = true;

        Debug.Log("Game Over: El jugador ha muerto.");

        // Mostrar el panel de "Moriste"
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        // Bloquear al jugador (desactivar controles/movimiento/disparo sin usar Time.timeScale)
        DesactivarControlesJugador();
    }

    private void DesactivarControlesJugador()
    {
        // Desactiva el script de movimiento si existe
        var movimiento = GetComponent<MovimientoJugador>();
        if (movimiento != null) movimiento.enabled = false;

        // Desactiva el script de disparo si existe (PlayerShoot2)
        var disparo = GetComponent<PlayerShoot2>();
        if (disparo != null) disparo.enabled = false;

        // Desactiva el gestor de habilidades si existe (HabilidadesJugador2)
        var habilidades = GetComponent<HabilidadesJugador2>();
        if (habilidades != null) habilidades.enabled = false;

        // Opcional: Detener la física del Rigidbody2D
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.simulated = false; // Detiene la simulación física para este objeto
        }
    }
}