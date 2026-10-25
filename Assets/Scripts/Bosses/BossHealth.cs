using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class BossHealth : MonoBehaviour
{
    public enum BossState
    {
        Idle,
        Attacking,
        Moving,
        Dead
    }

    public enum BossPhase
    {
        Phase1,
        Phase2
    }

    [Header("Audio")]
    [SerializeField] private AudioClip bossTheme;

    [Header("Health")]
    [SerializeField] private float maxHealth = 5000f;
    [SerializeField] private float currentHealth;
    [Min(1f)]
    [SerializeField] private float maxDamagePerHit = 200f;
    [SerializeField] private float maxAccumulatedDamage = 200f;
    [SerializeField] private float damageWindowDuration = 0.20f;
    private float accumulatedDamage;
    private float damageWindowTimer;

    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Color damageFlashColor = Color.white;
    [Min(0.01f)]
    [SerializeField] private float damageFlashDuration = 0.12f;

    private Color originalColor;
    private Coroutine damageFlashCoroutine;

    [Header("Phase")]
    [SerializeField, Range(0f, 1f)]
    private float phase2HealthThreshold = 0.5f;

    [Header("State")]
    [SerializeField] private BossState currentState = BossState.Idle;

    [Header("UI / Victory")]
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private Button firstSelectedVictoryButton;

    [Header("Progreso de jefes")]
    [SerializeField] private string bossID = "";
    [SerializeField] private List<AchievementData> defeatAchievements = new();

    public BossState CurrentState => currentState;

    public BossPhase CurrentPhase =>
        currentHealth <= maxHealth * phase2HealthThreshold
            ? BossPhase.Phase2
            : BossPhase.Phase1;

    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;

    public bool IsDead => currentState == BossState.Dead;

    private void Awake()
    {
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();

        if (spriteRenderer != null)
            originalColor = spriteRenderer.color;
    }

    private void Start()
    {
        if (bossTheme != null && AudioManager.instance != null)
        {
            AudioManager.instance.PlayMusicClip(bossTheme);
        }

        currentHealth = maxHealth;
        currentState = BossState.Idle;

        accumulatedDamage = 0f;
        damageWindowTimer = 0f;

        if (victoryPanel != null)
        {
            victoryPanel.SetActive(false);
        }
    }

    private void Update()
    {
        if (PauseManager.Instance != null && PauseManager.Instance.IsPaused)
        {
            return;
        }

        if (damageWindowTimer > 0f)
        {
            damageWindowTimer -= Time.deltaTime;

            if (damageWindowTimer <= 0f)
            {
                damageWindowTimer = 0f;
                accumulatedDamage = 0f;
            }
        }
    }

    public void SetState(BossState newState)
    {
        if (currentState == BossState.Dead)
            return;

        currentState = newState;
    }

    public void TakeDamage(float damage)
    {
        if (currentState == BossState.Dead || damage <= 0f)
            return;

        if (damageWindowTimer <= 0f)
        {
            accumulatedDamage = 0f;
            damageWindowTimer = damageWindowDuration;
        }

        float limitedDamage = Mathf.Min(damage, maxDamagePerHit);
        float remainingDamage = Mathf.Max(0f, maxAccumulatedDamage - accumulatedDamage);
        float appliedDamage = Mathf.Min(limitedDamage, remainingDamage);

        if (appliedDamage <= 0f)
            return;

        accumulatedDamage += appliedDamage;
        currentHealth = Mathf.Max(0f, currentHealth - appliedDamage);

        StartDamageFlash();

        if (currentHealth <= 0f)
            Die();
    }

    private void StartDamageFlash()
    {
        if (spriteRenderer == null)
            return;

        if (damageFlashCoroutine != null)
            StopCoroutine(damageFlashCoroutine);

        damageFlashCoroutine = StartCoroutine(DamageFlash());
    }

    private IEnumerator DamageFlash()
    {
        spriteRenderer.color = damageFlashColor;
        float elapsed = 0f;

        while (elapsed < damageFlashDuration)
        {
            if (PauseManager.Instance == null || !PauseManager.Instance.IsPaused)
            {
                elapsed += Time.deltaTime;
            }
            yield return null;
        }

        RestoreOriginalColor();
        damageFlashCoroutine = null;
    }

    private void RestoreOriginalColor()
    {
        if (spriteRenderer != null)
            spriteRenderer.color = originalColor;

        damageFlashCoroutine = null;
    }

    private void Die()
    {
        if (currentState == BossState.Dead)
            return;

        currentState = BossState.Dead;

        BossDefeatedManager.RegisterDefeat(bossID);
        UnlockDefeatAchievements();

        if (damageFlashCoroutine != null)
        {
            StopCoroutine(damageFlashCoroutine);
            RestoreOriginalColor();
        }

        if (victoryPanel != null)
        {
            victoryPanel.SetActive(true);

            if (firstSelectedVictoryButton != null && EventSystem.current != null)
            {
                EventSystem.current.SetSelectedGameObject(null);
                EventSystem.current.SetSelectedGameObject(firstSelectedVictoryButton.gameObject);
            }
        }
        CongelarYDesactivar();

        if (PauseManager.Instance != null)
        {
            PauseManager.Instance.PauseGameWithoutMenu();
        }
    }

    private void UnlockDefeatAchievements()
    {
        if (defeatAchievements == null || defeatAchievements.Count == 0)
        {
            return;
        }

        if (AchievementManager.Instance == null)
        {
            Debug.LogWarning(
                $"El jefe '{name}' murió, pero no existe " +
                "una instancia de AchievementManager.",
                this
            );
            return;
        }

        foreach (AchievementData achievement in defeatAchievements)
        {
            if (achievement == null)
                continue;

            AchievementManager.Instance.UnlockAchievement(achievement);
        }
    }

    public void DetenerBoss()
    {
        if (currentState == BossState.Dead) return;

        currentState = BossState.Idle;
        CongelarYDesactivar();
    }

    private void CongelarYDesactivar()
    {
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
            rb.simulated = false;
        }

        MonoBehaviour[] scriptsComportamiento = GetComponents<MonoBehaviour>();
        foreach (var script in scriptsComportamiento)
        {
            if (script != this && !(script is Canvas)
                && !(script is UnityEngine.EventSystems.EventSystem))
            {
                script.enabled = false;
            }
        }
    }
}