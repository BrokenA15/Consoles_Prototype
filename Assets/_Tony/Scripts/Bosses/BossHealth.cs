using UnityEngine;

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
    
    [Header("Health")]
    [SerializeField] private float maxHealth = 5000f;
    [SerializeField] private float currentHealth;
    
    [Header("Phase")]
    [SerializeField, Range(0f, 1f)]
    private float phase2HealthThreshold = 0.5f;
    
    [Header("State")]
    [SerializeField] private BossState currentState = BossState.Idle;

    [Header("UI / Victory")]
    [SerializeField] private GameObject victoryPanel;

    public BossState CurrentState => currentState;
    
    public BossPhase CurrentPhase =>
        currentHealth <= maxHealth * phase2HealthThreshold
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
        
        if (victoryPanel != null)
        {
            victoryPanel.SetActive(true);
        }

        CongelarYDesactivar();
    }

    // NUEVO MÉTODO: Congela al boss por completo (usado cuando muere o cuando muere el jugador)
    public void DetenerBoss()
    {
        if (currentState == BossState.Dead) return;

        currentState = BossState.Idle; // O un estado de pausa/quieto
        CongelarYDesactivar();
    }

    private void CongelarYDesactivar()
    {
        // 1. Detener por completo la física
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
            rb.simulated = false;
        }

        // 2. Desactivar todos los demás scripts de comportamiento/disparo del Boss
        MonoBehaviour[] scriptsComportamiento = GetComponents<MonoBehaviour>();
        foreach (var script in scriptsComportamiento)
        {
            if (script != this && !(script is Canvas) && !(script is UnityEngine.EventSystems.EventSystem))
            {
                script.enabled = false;
            }
        }
    }
}