using System.Collections;
using UnityEngine;

public class BossManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private BossHealth bossHealth;
    [SerializeField] private BossShoot bossShoot;
    [SerializeField] private BossMovement bossMovement;
    [SerializeField] private Animator wallClose;
    [SerializeField] private string bossBestiaryID = "";

    [Header("Player Detection")]
    [SerializeField] private float combatRadius = 15f;

    [Header("Attack Cycle")]
    [SerializeField, Range(1, 3)]
    private int minPatternsPerCycle = 1;

    [SerializeField, Range(1, 3)]
    private int maxPatternsPerCycle = 3;

    [Header("Phase 1")]
    [SerializeField] private float phase1PatternDelay = 4f;

    [Header("Phase 2")]
    [SerializeField] private float phase2PatternDelay = 0.5f;
    
    [Header("Boss Entry")]
    [SerializeField] private Transform entryPoint;
    [SerializeField] private float entryWaitTime = 1f;

    private bool _isStartingEncounter;
    private Transform _player;

    private int _patternsRemaining;
    private float _patternDelayTimer;
    private bool _isWaitingBetweenPatterns;

    private void Awake()
    {
        wallClose.SetBool("OpenArena", false);
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            _player = playerObject.transform;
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
        if (_player == null || _isStartingEncounter)
            return;

        float distanceToPlayer = Vector2.Distance(
                transform.position, _player.position);

        if (distanceToPlayer <= combatRadius)
        {
            _isStartingEncounter = true;
            wallClose.SetBool("OpenArena", true);

            StartCoroutine(StartEncounterSequence());
        }
    }

   
    private void HandleAttacking()
    {
        if (bossShoot == null)
            return;

        if (_isWaitingBetweenPatterns)
        {
            if (Time.time < _patternDelayTimer)
                return;

            _isWaitingBetweenPatterns = false;

            StartNextPattern();

            return;
        }
        
        if (!bossShoot.IsPatternFinished)
            return;

        _patternsRemaining--;

        if (_patternsRemaining > 0)
        {
            StartPatternDelay();
        }
        else
        {
            StartMovement();
        }
    }
    
    private void StartPatternDelay()
    {
        float delay;

        if (bossHealth.CurrentPhase == BossHealth.BossPhase.Phase2)
        {
            delay = phase2PatternDelay;
        }
        else
        {
            delay = phase1PatternDelay;
        }

        if (delay <= 0f)
        {
            StartNextPattern();
            return;
        }

        _isWaitingBetweenPatterns = true;

        _patternDelayTimer =
            Time.time + delay;
    }

    private void HandleMoving()
    {
        if (bossMovement == null)
            return;

        if (bossMovement.IsMoving)
            return;

        StartAttackCycle();
    }
    
    private IEnumerator StartEncounterSequence()
    {
        if (bossMovement != null && entryPoint != null)
        {
            bossMovement.StartEntryMovement(entryPoint);

            while (bossMovement.IsEntering)
            {
                if (bossHealth.CurrentState == BossHealth.BossState.Dead)
                    yield break;

                yield return null;
            }
        }
        
        yield return PauseUtility.WaitForSecondsPausable(entryWaitTime);
        if (bossHealth.CurrentState == BossHealth.BossState.Dead)
            yield break;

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
        BestiaryManager.Instance?.DiscoverEntry(bossBestiaryID);

        _patternsRemaining = Random.Range(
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
        return bossShoot.GetWeightedRandomPattern();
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