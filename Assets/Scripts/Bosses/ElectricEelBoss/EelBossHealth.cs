using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections.Generic;

public class EelBossHealth : MonoBehaviour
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

    [Header("Health")]
    [SerializeField] private float maxHealth = 5000f;
    [SerializeField] private float currentHealth;

    [Header("Phase")]
    [SerializeField, Range(0f, 1f)]
    private float phase2HealthThreshold = 0.5f;

    [Header("State")]
    [SerializeField]
    private BossState currentState = BossState.Idle;

    [Header("UI / Victory")]
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private Button firstSelectedVictoryButton;

    [Header("Progreso de jefes")]
    [SerializeField] private string bossID = "";
    [SerializeField] private List<AchievementData> defeatAchievements = new();

    public BossState CurrentState => currentState;

    public BossPhase CurrentPhase =>
        currentHealth <=
        maxHealth * phase2HealthThreshold
            ? BossPhase.Phase2
            : BossPhase.Phase1;

    public float CurrentHealth => currentHealth;

    public float MaxHealth => maxHealth;

    public bool IsDead => currentState == BossState.Dead;

    private void Start()
    {
        currentHealth = maxHealth;
        currentState = BossState.Idle;

        if (victoryPanel != null)
        {
            victoryPanel.SetActive(false);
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
        if (currentState == BossState.Dead)
            return;

        currentHealth -= damage;

        currentHealth = Mathf.Max(currentHealth, 0f);

        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    private void Die()
    {
        if (currentState == BossState.Dead)
            return;

        currentState = BossState.Dead;

        BossDefeatedManager.RegisterDefeat(bossID);
        UnlockDefeatAchievements();

        if (victoryPanel != null)
        {
            victoryPanel.SetActive(true);

            if (firstSelectedVictoryButton != null && EventSystem.current != null)
            {
                EventSystem.current.SetSelectedGameObject(null);
                EventSystem.current.SetSelectedGameObject(firstSelectedVictoryButton.gameObject);
            }
        }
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
        if (currentState == BossState.Dead)
            return;

        currentState = BossState.Idle;
    }
}