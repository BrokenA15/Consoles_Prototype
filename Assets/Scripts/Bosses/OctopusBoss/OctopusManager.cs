
using UnityEngine;

public class OctopusManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private BossHealth bossHealth;
    [SerializeField] private OctopusAttackController attackController;
    [SerializeField] private Animator wallClose;
    [SerializeField] private Transform playerTransform;

    [Header("Arena")]
    [SerializeField] private string openArenaParameter = "OpenArena";
    [SerializeField, Min(0.1f)] private float combatRadius = 15f;

    private bool _combatStarted;
    private bool _combatFinished;

    public BossHealth OctopusBossHealth => bossHealth;

    private void Awake()
    {
        if (bossHealth == null)
        {
            bossHealth = GetComponentInChildren<BossHealth>();

            if (bossHealth == null)
                bossHealth = GetComponent<BossHealth>();
        }

        if (wallClose != null)
        {
            wallClose.SetBool(openArenaParameter, false);
        }
    }

    private void Start()
    {
        if (playerTransform == null)
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

            if (playerObject != null)
                playerTransform = playerObject.transform;
        }
    }

    private void Update()
    {
        if (bossHealth == null || _combatFinished)
            return;

        if (bossHealth.CurrentState == BossHealth.BossState.Dead)
        {
            HandleDead();
            return;
        }

        if (!_combatStarted)
            CheckCombatStart();
    }

    private void CheckCombatStart()
    {
        if (playerTransform == null)
            return;

        float distance = Vector2.Distance(transform.position, playerTransform.position);

        if (distance <= combatRadius)
            StartCombat();
    }

    private void StartCombat()
    {
        if (_combatStarted || _combatFinished)
            return;

        _combatStarted = true;

        if (wallClose != null)
            wallClose.SetBool(openArenaParameter, true);

        bossHealth.SetState(BossHealth.BossState.Attacking);

        if (attackController != null)
            attackController.StartAttacking();
    }

    private void HandleDead()
    {
        if (_combatFinished)
            return;

        _combatFinished = true;

        if (attackController != null)
            attackController.StopAttacking();
    }

    public void StopCombat()
    {
        HandleDead();
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, combatRadius);
    }
}
