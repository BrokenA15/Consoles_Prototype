using UnityEngine;

public class SharkManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private BossHealth bossHealth;
    [SerializeField] private SharkAttackController sharkAttackController;
    [SerializeField] private Animator wallClose;

    [Header("Player Detection")]
    [SerializeField] private float combatRadius = 15f;

    private Transform player;

    private bool combatStarted;
    private bool combatFinished;

    private void Awake()
    {
        if (bossHealth == null)
        {
            bossHealth = GetComponent<BossHealth>();
        }

        if (sharkAttackController == null)
        {
            sharkAttackController = GetComponent<SharkAttackController>();
        }

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
        }

        if (wallClose != null)
        {
            wallClose.SetBool("OpenArena", false);
        }
    }

    private void Update()
    {
        if (PauseManager.Instance != null && PauseManager.Instance.IsPaused)
        {
            return;
        }
        if (bossHealth == null)
            return;

        switch (bossHealth.CurrentState)
        {
            case BossHealth.BossState.Idle:
                HandleIdle();
                break;

            case BossHealth.BossState.Attacking:
                HandleAttacking();
                break;

            case BossHealth.BossState.Moving:
                HandleMoving();
                break;

            case BossHealth.BossState.Dead:
                HandleDead();
                break;
        }
    }

    private void HandleIdle()
    {
        if (combatStarted || combatFinished)
            return;


        if (player == null)
            return;

        float distanceToPlayer =
            Vector2.Distance(
                transform.position,
                player.position
            );

        if (distanceToPlayer <= combatRadius)
        {
            StartCombat();
        }
    }

    private void HandleAttacking()
    {
        
    }

    private void HandleMoving()
    {
       
    }

    private void HandleDead()
    {
        if (combatFinished)
            return;

        combatFinished = true;

        StopCombat();

        combatStarted = false;
    }

    private void StartCombat()
    {
        if (combatStarted || combatFinished)
        {
            return;
        }

        combatStarted = true;

        if (wallClose != null)
        {
            wallClose.SetBool(
                "OpenArena",
                true
            );
        }

        bossHealth.SetState(
            BossHealth.BossState.Attacking
        );

        if (sharkAttackController != null)
        {
            sharkAttackController.StartAttacking();
        }
    }


    private void StopCombat()
    {
        if (sharkAttackController != null)
        {
            sharkAttackController.StopAttacking();
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(
            transform.position,
            combatRadius
        );
    }
}
