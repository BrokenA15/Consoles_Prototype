using UnityEngine;
using System.Collections;

public class SharkManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private BossHealth bossHealth;
    [SerializeField] private SharkAttackController sharkAttackController;
    [SerializeField] private Animator wallClose;
    [SerializeField] private Transform player;
    [SerializeField] private Transform sharkTransform;
    [SerializeField] private string bossBestiaryID = "";

    [Header("Player Detection")]

    [SerializeField] private float combatRadius = 15f;

    [Header("Shark Entrance")]
    [SerializeField] private Transform entryPoint;
    [SerializeField] private Vector3 exitPosition = new Vector3(0f, 12f, 0f);
    [SerializeField, Min(0.1f)] private float entrySpeed = 5f;
    [SerializeField, Min(0f)] private float attackStartDelay = 1f;

    private bool combatStarted;
    private bool combatFinished;
    private Coroutine entryRoutine;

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

        if (player == null)
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

            if (playerObject != null)
                player = playerObject.transform;
        }

        if (wallClose != null)
        {
            wallClose.SetBool("OpenArena", false);
        }

        if (sharkAttackController != null)
            sharkAttackController.enabled = false;
    }
    private void Start()
    {
        transform.position = exitPosition;
    }

    private void Update()
    {
        if (IsPaused() || bossHealth == null)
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
        if (combatStarted || combatFinished || player == null)
            return;

        float distanceToPlayer = Vector2.Distance(
                transform.position, player.position);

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

        if (entryRoutine != null)
        {
            StopCoroutine(entryRoutine);
            entryRoutine = null;
        }
        StopCombat();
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
            wallClose.SetBool("OpenArena", true);
        }

        if (sharkAttackController != null)
            sharkAttackController.enabled = false;

        entryRoutine = StartCoroutine(EnterArenaRoutine());
    }

    private IEnumerator EnterArenaRoutine()
    {
        if (sharkTransform == null || entryPoint == null)
        {
            entryRoutine = null;
            yield break;
        }

        Vector3 targetPosition = entryPoint.position;

        while (Vector3.Distance(sharkTransform.position, targetPosition) > 0.05f)
        {
            if (combatFinished)
                yield break;

            if (!IsPaused())
            {
                sharkTransform.position = Vector3.MoveTowards(
                    sharkTransform.position,
                    targetPosition,
                    entrySpeed * Time.deltaTime
                );
            }

            yield return null;
        }

        if (combatFinished)
            yield break;

        sharkTransform.position = targetPosition;

        yield return WaitWhilePaused(attackStartDelay);

        if (combatFinished || bossHealth == null || bossHealth.IsDead)
        {
            entryRoutine = null;
            yield break;
        }

        bossHealth.SetState(BossHealth.BossState.Attacking);
        BestiaryManager.Instance?.DiscoverEntry(bossBestiaryID);

        if (sharkAttackController != null)
        {
            sharkAttackController.enabled = true;
            sharkAttackController.StartAttacking();
        }

        entryRoutine = null;
    }

    private void StopCombat()
    {
        if (sharkAttackController != null)
        {
            sharkAttackController.StopAttacking();
            sharkAttackController.enabled = false;
        }
    }
    private IEnumerator WaitWhilePaused(float duration)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            if (combatFinished)
                yield break;

            if (!IsPaused())
                elapsed += Time.deltaTime;

            yield return null;
        }
    }

    private bool IsPaused()
    {
        return PauseManager.Instance != null && PauseManager.Instance.IsPaused;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, combatRadius);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(exitPosition, 0.5f);

        if (entryPoint != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(entryPoint.position, 0.5f);
            Gizmos.DrawLine(exitPosition, entryPoint.position);
        }
    }
}
