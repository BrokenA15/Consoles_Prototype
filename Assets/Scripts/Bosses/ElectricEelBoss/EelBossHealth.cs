using UnityEngine;
using System;
using System.Collections.Generic;

public class EelBossHealth : MonoBehaviour
{
    public enum BossState
    {
        Idle,
        Attacking,
        Dead
    }

    public enum BossPhase
    {
        Phase1,
        Phase2
    }

    [SerializeField] private AudioClip bossTheme;
    [SerializeField] private float maxHealth = 5000f;
    [SerializeField] private float currentHealth;
    [SerializeField, Range(0f, 1f)] private float phase2HealthThreshold = 0.5f;
    [SerializeField] private BossState currentState = BossState.Idle;
    [SerializeField] private string bossID = "";
    [SerializeField] private List<AchievementData> defeatAchievements = new();

    public BossState CurrentState => currentState;

    public BossPhase CurrentPhase =>
        currentHealth <= maxHealth * phase2HealthThreshold
            ? BossPhase.Phase2 : BossPhase.Phase1;

    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;
    public bool IsDead => currentState == BossState.Dead;
    
    public event Action<BossPhase> OnPhaseChanged;

    private BossPhase _lastReportedPhase;
    private bool _phaseInitialized;

    private void Start()
    {
        if (bossTheme != null && AudioManager.instance != null)
        {
            AudioManager.instance.PlayMusicClip(bossTheme);
        }

        currentHealth = maxHealth;
        currentState = BossState.Idle;
        
        _lastReportedPhase = CurrentPhase;
        _phaseInitialized = true;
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
        CheckPhaseChanged();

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

        if (BossDefeatSequenceManager.Instance != null)
        {
            BossDefeatSequenceManager.Instance.BeginDefeatSequence(transform);
        }
    }
    
    private void CheckPhaseChanged()
    {
        BossPhase newPhase = CurrentPhase;

        if (!_phaseInitialized)
        {
            _lastReportedPhase = newPhase;
            _phaseInitialized = true;
            return;
        }
        
        if(newPhase == _lastReportedPhase) return;
        
        _lastReportedPhase = newPhase;
        OnPhaseChanged?.Invoke(newPhase);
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