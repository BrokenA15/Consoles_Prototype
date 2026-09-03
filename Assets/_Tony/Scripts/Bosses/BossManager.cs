using UnityEngine;

public class BossManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private BossHealth bossHealth;
    [SerializeField] private BossShoot bossShoot;
    [SerializeField] private BossMovement bossMovement;
    [SerializeField] private Animator wallClose;
    [Header("Player Detection")]
    [SerializeField] private float combatRadius = 15f;

    [Header("Attack Cycle")]
    [SerializeField, Range(1, 3)]
    private int minPatternsPerCycle = 1;

    [SerializeField, Range(1, 3)]
    private int maxPatternsPerCycle = 3;

    private Transform player;

    private int patternsRemaining;

    private void Awake()
    {
        wallClose.SetBool("OpenArena", false);
        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
        }

        if (bossHealth == null)
            bossHealth = GetComponent<BossHealth>();

        if (bossShoot == null)
            bossShoot = GetComponent<BossShoot>();

        if (bossMovement == null)
            bossMovement = GetComponent<BossMovement>();
    }

    private void Update()
    {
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
        if (player == null)
            return;

        float distanceToPlayer =
            Vector2.Distance(
                transform.position,
                player.position
            );

        if (distanceToPlayer <= combatRadius)
        {
            wallClose.SetBool("OpenArena", true);

            StartAttackCycle();
        }
    }

   
    private void HandleAttacking()
    {
        if (bossShoot == null)
            return;

        if (!bossShoot.IsPatternFinished)
            return;

        patternsRemaining--;

        if (patternsRemaining > 0)
        {
            StartNextPattern();
        }
        else
        {
            StartMovement();
        }
    }

    private void HandleMoving()
    {
        if (bossMovement == null)
            return;

        if (bossMovement.IsMoving)
            return;

        StartAttackCycle();
    }

    private void HandleDead()
    {
        if (bossShoot != null)
        {
            bossShoot.StopAttacking();
        }

        if (bossMovement != null)
        {
            bossMovement.StopMovement();
        }
    }

    private void StartAttackCycle()
    {
        if (bossHealth.CurrentState ==
            BossHealth.BossState.Dead)
        {
            return;
        }

        bossHealth.SetState(
            BossHealth.BossState.Attacking
        );

        bossMovement.SetMovementEnabled(true);
        bossMovement.SetMovementState(true);

        patternsRemaining = Random.Range(
            minPatternsPerCycle,
            maxPatternsPerCycle + 1
        );

        bossShoot.StartAttacking();

        StartNextPattern();

      
    }

    private void StartNextPattern()
    {
        int patternIndex =
            GetRandomPatternIndex();

        bossShoot.StartPattern(patternIndex);
    }

    private int GetRandomPatternIndex()
    {
        int patternCount =
            bossShoot.PatternCount;

        return Random.Range(
            0,
            patternCount
        );
    }

    private void StartMovement()
    {
        if (bossHealth.CurrentState ==
            BossHealth.BossState.Dead)
        {
            return;
        }

        bossHealth.SetState(
            BossHealth.BossState.Moving
        );

        bossShoot.StopAttacking();

        bossMovement.SetMovementEnabled(true);
        bossMovement.SetMovementState(false);

       
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(
            transform.position,
            combatRadius
        );
    }
}