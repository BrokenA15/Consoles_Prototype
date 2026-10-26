using System;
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
    private float _accumulatedDamage;
    private float _damageWindowTimer;

    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Color damageFlashColor = Color.white;
    [Min(0.01f)]
    [SerializeField] private float damageFlashDuration = 0.12f;

    private Color _originalColor;
    private Coroutine _damageFlashCoroutine;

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

    private bool damageBlocked;
    private bool specialPhaseTriggered;
    private float specialPhaseThreshold = -1f;
    private Action specialPhaseCallback;
    
    private void Awake()
    {
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();

        if (spriteRenderer != null)
            _originalColor = spriteRenderer.color;
    }

    private void Start()
    {
        if (bossTheme != null && AudioManager.instance != null)
        {
            AudioManager.instance.PlayMusicClip(bossTheme);
        }

        currentHealth = maxHealth;
        currentState = BossState.Idle;

        _accumulatedDamage = 0f;
        _damageWindowTimer = 0f;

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

        if (_damageWindowTimer > 0f)
        {
            _damageWindowTimer -= Time.deltaTime;

            if (_damageWindowTimer <= 0f)
            {
                _damageWindowTimer = 0f;
                _accumulatedDamage = 0f;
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
        if (currentState == BossState.Dead || damageBlocked || damage <= 0f)
            return;

        if (_damageWindowTimer <= 0f)
        {
            _accumulatedDamage = 0f;
            _damageWindowTimer = damageWindowDuration;
        }

        float limitedDamage = Mathf.Min(damage, maxDamagePerHit);
        float remainingDamage = Mathf.Max(0f, maxAccumulatedDamage - _accumulatedDamage);
        float appliedDamage = Mathf.Min(limitedDamage, remainingDamage);

        if (appliedDamage <= 0f)
            return;

        if (specialPhaseThreshold >= 0f && !specialPhaseTriggered)
        {
            float damageUntilThreshold = currentHealth - specialPhaseThreshold;

            if (damageUntilThreshold <= 0f)
            {
                TriggerSpecialPhase();
                return;
            }

            appliedDamage = Mathf.Min(appliedDamage, damageUntilThreshold);
        }
        
        _accumulatedDamage += appliedDamage;
        currentHealth = Mathf.Max(0f, currentHealth - appliedDamage);

        if (specialPhaseThreshold >= 0f &&
            !specialPhaseTriggered &&
            currentHealth <= specialPhaseThreshold)
        {
            TriggerSpecialPhase();
            return;
        }
        
        StartDamageFlash();

        if (currentHealth <= 0f)
            Die();
    }

    private void StartDamageFlash()
    {
        if (spriteRenderer == null)
            return;

        if (_damageFlashCoroutine != null)
            StopCoroutine(_damageFlashCoroutine);

        _damageFlashCoroutine = StartCoroutine(DamageFlash());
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
        _damageFlashCoroutine = null;
    }

    private void RestoreOriginalColor()
    {
        if (spriteRenderer != null)
            spriteRenderer.color = _originalColor;

        _damageFlashCoroutine = null;
    }

    private void TriggerSpecialPhase()
    {
        if (specialPhaseTriggered)
            return;

        specialPhaseTriggered = true;
        damageBlocked = true;

        specialPhaseCallback?.Invoke();
    }
    
    private void Die()
    {
        if (currentState == BossState.Dead)
            return;

        currentState = BossState.Dead;

        BossDefeatedManager.RegisterDefeat(bossID);
        UnlockDefeatAchievements();

        if (_damageFlashCoroutine != null)
        {
            StopCoroutine(_damageFlashCoroutine);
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
    
    public void BlockDamage()
    {
        if (currentState == BossState.Dead)
            return;

        _damageWindowTimer = 0f;
        _accumulatedDamage = 0f;
    }

    public void CompleteSpecialDefeat()
    {
        if (currentState == BossState.Dead)
            return;

        damageBlocked = true;
        currentHealth = 0f;
        Die();
    }
    
    public void ConfigureSpecialPhase(float healthThreshold, Action callback)
    {
        specialPhaseThreshold = Mathf.Max(0f, healthThreshold);
        specialPhaseCallback = callback;
        specialPhaseTriggered = false;
        damageBlocked = false;
    }

    public void SetDamageBlocked(bool blocked)
    {
        damageBlocked = blocked;
    }
}