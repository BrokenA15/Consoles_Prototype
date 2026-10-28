using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float damagePerHit = 20f;
    [SerializeField] private float currentHealth;
    [SerializeField] private GameObject player;

    [Header("Invulnerability")]
    [SerializeField] private float invulnerabilityDuration = 2f;
    [SerializeField] private float blinkInterval = 0.1f;

    [Header("References")]
    [SerializeField] private SpriteRenderer spriteRenderer;

    [Header("UI / Game Over")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private Button firstSelectedGameOverButton;

    private bool _isInvulnerable;
    private Color _originalColor;
    private bool _isDead = false;

    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;
    public float DamagePerHit => damagePerHit;
    public bool IsDead => _isDead;
    public bool IsInvulnerable => _isInvulnerable;

    private void Start()
    {
        currentHealth = maxHealth;
        _isDead = false;

        if (spriteRenderer != null)
        {
            _originalColor = spriteRenderer.color;
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
    }

    public void TakeDamage(float damage)
    {
        if (_isDead)
            return;

        if (_isInvulnerable)
            return;

        float appliedDamage = damagePerHit > 0f ? damagePerHit : damage;
        currentHealth -= appliedDamage;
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
        _isInvulnerable = true;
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

        _isInvulnerable = false;
    }

    public void SetInvulnerable(bool value)
    {
        _isInvulnerable = value;
    }

    public void Curar(float cantidad)
    {
        if (_isDead) return;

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
            spriteRenderer.color = _originalColor;
        }
    }

    private void Die()
    {
        if (_isDead) return;
        _isDead = true;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);

            if (firstSelectedGameOverButton != null && EventSystem.current != null)
            {
                EventSystem.current.SetSelectedGameObject(null);
                EventSystem.current.SetSelectedGameObject(firstSelectedGameOverButton.gameObject);
            }
        }

        DesactivarControlesJugador();

        BossHealth boss =  FindFirstObjectByType<BossHealth>();
        if (boss != null)
        {
            boss.DetenerBoss();
        }
        if (PauseManager.Instance != null)
        {
            PauseManager.Instance.PauseGameWithoutMenu();
        }
    }

    private void DesactivarControlesJugador()
    {
        var movimiento = GetComponent<MovimientoJugador>();
        if (movimiento != null) movimiento.enabled = false;

        var disparo = GetComponent<PlayerShoot>();
        if (disparo != null) disparo.enabled = false;

        var habilidades = GetComponent<HabilidadesJugador>();
        if (habilidades != null) habilidades.enabled = false;

        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.simulated = false;
        }
    }
}