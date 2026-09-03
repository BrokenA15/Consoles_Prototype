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

    [Header("Movement Conditions")]
    [SerializeField] private float minPlayerDistance = 4f;
    [SerializeField] private float maxPlayerDistance = 12f;

    private Transform player;

    private void Awake()
    {
        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        wallClose.SetBool("OpenArena",false);

        if (playerObject != null)
        {
            player = playerObject.transform;
        }
        else
        {
            Debug.LogWarning(
                "BossManager: No GameObject with the 'Player' tag was found."
            );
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

        float distanceToPlayer = Vector2.Distance(
            transform.position,
            player.position
        );

        if (distanceToPlayer <= combatRadius)
        {
            StartAttacking();
            wallClose.SetBool("OpenArena", true);

        }
    }

    private void HandleAttacking()
    {
        if (player == null)
            return;

        float distanceToPlayer = Vector2.Distance(
            transform.position,
            player.position
        );

        // Player is too far away.
        if (distanceToPlayer > maxPlayerDistance)
        {
            StartMovement();
            return;
        }

        // Player is too close.
        if (distanceToPlayer < minPlayerDistance)
        {
            StartMovement();
            return;
        }
    }

    private void HandleMoving()
    {
        if (bossMovement == null)
            return;

        // Wait until BossMovement finishes moving.
        if (bossMovement.IsMoving)
            return;

        StartAttacking();
    }

    private void HandleDead()
    {
        if (bossShoot != null)
        {
            bossShoot.StopAttacking();
        }
    }

    private void StartAttacking()
    {
        if (bossHealth.CurrentState ==
            BossHealth.BossState.Dead)
        {
            return;
        }

        bossHealth.SetState(
            BossHealth.BossState.Attacking
        );

        if (bossShoot != null)
        {
            bossShoot.StartAttacking();
        }

        Debug.Log("Boss entered ATTACKING state.");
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

        if (bossShoot != null)
        {
            bossShoot.StopAttacking();
        }

        if (bossMovement != null)
        {
            bossMovement.MoveToNewPosition();
        }

        Debug.Log("Boss entered MOVING state.");
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(
            transform.position,
            combatRadius
        );
    }
}