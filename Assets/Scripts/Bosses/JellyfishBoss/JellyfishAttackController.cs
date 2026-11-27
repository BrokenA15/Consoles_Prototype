using UnityEngine;

public class JellyfishAttackController : MonoBehaviour
{
    [SerializeField] private BossManager bossManager;
    [SerializeField] private BossHealth bossHealth;
    [SerializeField] private BossShoot bossShoot;
    [SerializeField] private BossMovement bossMovement;
    
    [SerializeField, Range(1, 3)] private int minPatternsPerCycle = 1;
    [SerializeField, Range(1, 3)] private int maxPatternsPerCycle = 3;
    [SerializeField] private float phase1PatternDelay = 2f;
    [SerializeField] private float phase2PatternDelay = 0.5f;
    private BossHealth.BossPhase _currentPhase = BossHealth.BossPhase.Phase1;

    private int _patternRemaining;
    private float _patternDelayTimer;
    private bool _combatActive;
    private bool _isWaitingBetweenPatterns;
    
    private bool IsPaused => PauseManager.Instance != null && PauseManager.Instance.IsPaused;

    private void Awake()
    {
        if (bossManager == null) bossManager = GetComponent<BossManager>();
        if (bossHealth == null) bossHealth = GetComponent<BossHealth>();
        if (bossShoot == null) bossShoot = GetComponent<BossShoot>();
        if (bossMovement == null) bossMovement = GetComponent<BossMovement>();
    }

    private void OnEnable()
    {
        if(bossManager == null) return;

        bossManager.OnCombatStateChanged += HandleCombatStateChanged;
        bossManager.OnBossPhaseChanged += HandlePhaseChanged;
        if (bossManager.IsCombatActive)
        {
            if(bossHealth != null) _currentPhase = bossHealth.CurrentPhase;
            HandleCombatStateChanged(true);
        }
    }

    private void OnDisable()
    {
        if (bossManager != null)
        {
            bossManager.OnCombatStateChanged -= HandleCombatStateChanged;
            bossManager.OnBossPhaseChanged -= HandlePhaseChanged;
        }

        StopCycle();
    }

    private void Update()
    {
        if (!_combatActive || IsPaused) return;

        if (bossHealth == null || bossHealth.IsDead) return;

        HandleAttacking();
    }

    private void HandleCombatStateChanged(bool active)
    {
        if(_combatActive == active) return;
        
        _combatActive = active;
        if (active)
        {
            if (bossHealth != null) _currentPhase = bossHealth.CurrentPhase;
            StartAttackCycle();
        }
        else
        {
            StopCycle();
        }
    }

    private void HandlePhaseChanged(BossHealth.BossPhase phase)
    {
        _currentPhase = phase;
    }

    private void StartAttackCycle()
    {
        if (!_combatActive || bossHealth == null || bossShoot == null 
            || bossMovement == null || bossHealth.IsDead)
            return;
        
        if (bossShoot.PatternCount == 0) return;
        _isWaitingBetweenPatterns = false;
        _patternDelayTimer = 0f;
        
        bossHealth.SetState(BossHealth.BossState.Attacking);

        bossMovement.SetMovementState(true);
        bossMovement.SetMovementEnabled(true);

        _patternRemaining = Random.Range(minPatternsPerCycle, maxPatternsPerCycle + 1);
        bossShoot.StartAttacking();
        StartNextPattern();
    }
    private void HandleAttacking()
    {
        if (_isWaitingBetweenPatterns)
        {
            _patternDelayTimer -= Time.deltaTime;
            if (_patternDelayTimer > 0f) return;
            
            _isWaitingBetweenPatterns = false;
            StartNextPattern();
            return;
        }
        if(!bossShoot.IsPatternFinished) return;

        _patternRemaining--;
        if (_patternRemaining > 0)
        {
            StartPatternDelay();
        }
        else
        {
            StartAttackCycle();
        }
    }

    private void StartPatternDelay()
    {
        float delay = _currentPhase == BossHealth.BossPhase.Phase2 ? phase2PatternDelay : phase1PatternDelay;

        if (delay <= 0f)
        {
            StartNextPattern();
            return;
        }
        _isWaitingBetweenPatterns = true;
        _patternDelayTimer = delay;
    }

    private void StartNextPattern()
    {
        if (!_combatActive || bossHealth.IsDead) return;
        int patternIndex = bossShoot.GetWeightedRandomPattern();

        if (patternIndex < 0)
        {
            bossShoot.StopAttacking();
            bossHealth.SetState(BossHealth.BossState.Idle);
            return;
        }
        bossShoot.StartPattern(patternIndex);
    }
    
    private void StopCycle()
    {
        _patternRemaining = 0;
        _patternDelayTimer = 0f;
        _isWaitingBetweenPatterns = false;
        
        if(bossShoot != null) bossShoot.StopAttacking();
        if(bossMovement != null) bossMovement.StopMovement();
    }

    private void OnValidate()
    {
        minPatternsPerCycle = Mathf.Clamp(minPatternsPerCycle, 1, 3);
        maxPatternsPerCycle = Mathf.Clamp(maxPatternsPerCycle, minPatternsPerCycle, 3);

        phase1PatternDelay = Mathf.Max(0f, phase1PatternDelay);
        phase2PatternDelay = Mathf.Max(0f, phase2PatternDelay);

    }
}
