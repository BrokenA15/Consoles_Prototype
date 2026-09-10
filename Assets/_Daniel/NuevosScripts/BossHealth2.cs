using UnityEngine;

public class BossHealth2 : MonoBehaviour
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
    [Tooltip("Arrastra aquí el GameObject del panel de 'Ganaste'")]
    [SerializeField] private GameObject victoryPanel;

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

        // Asegurarse de que el panel de victoria esté oculto al iniciar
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
        if (currentState == BossState.Dead) return;
        
        currentState = BossState.Dead;
        Debug.Log("¡Victoria! El Boss ha sido derrotado.");

        // Mostrar el panel de "Ganaste"
        if (victoryPanel != null)
        {
            victoryPanel.SetActive(true);
        }

        // Opcional: Desactivar componentes del jefe para que deje de atacar o moverse
        DesactivarBoss();
    }

    private void DesactivarBoss()
    {
        // Puedes desactivar scripts específicos de IA o comportamiento del jefe aquí
        // Ejemplo:
        // var iaBoss = GetComponent<BossAI>();
        // if (iaBoss != null) iaBoss.enabled = false;

        // Detener físicas del jefe si tiene Rigidbody2D
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.simulated = false;
        }
    }
}