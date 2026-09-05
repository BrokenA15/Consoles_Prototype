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
    [SerializeField] private float maxHealth = 1000f;
    [SerializeField]private float currentHealth;

    
    [Header("Phase")]
    [SerializeField, Range(0f, 1f)]
    private float phase2HealthThreshold = 0.5f;
    
    [Header("State")]
    [SerializeField] private BossState currentState = BossState.Idle;

    public BossState CurrentState => currentState;
    
    public BossPhase CurrentPhase =>
        currentHealth <= maxHealth * phase2HealthThreshold
            ? BossPhase.Phase2
            : BossPhase.Phase1;
    
    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;

    private void Start()
    {
        currentHealth = maxHealth;
        currentState = BossState.Idle;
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
        currentState = BossState.Dead;
        
    }
}
