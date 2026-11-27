using System;
using UnityEngine;

public abstract class BossManager : MonoBehaviour
{
    public bool IsCombatActive { get; private set; }
    
    public event Action<bool> OnCombatStateChanged;
    public event Action<BossHealth.BossPhase> OnBossPhaseChanged;
    public event Action<EelBossHealth.BossPhase> OnBossEelPhaseChanged;

    protected void NotifyPhaseChanged(BossHealth.BossPhase phase)
    {
        OnBossPhaseChanged?.Invoke(phase);
    }
    
    [SerializeField] BossHealth bossHealth;
    [SerializeField] EelBossHealth eelBossHealth;
    [SerializeField] private Animator wallAnimator;
    [SerializeField] private string openArenaParameter = "OpenArena";
    [SerializeField] private Transform playerTransform;
    [SerializeField] private String bossBestiaryID = "";
    [SerializeField] private float combatRadius;
    
    [SerializeField] private Transform entryPoint;
    [SerializeField] private float entrySpeed = 4f;
    [SerializeField] private float entryWaitDuration = 1f;
    [SerializeField] private float entryArrivalDistance = 0.05f;
    
    private bool _combatStarted;
    private bool _combatFinished;
    private bool _fightStarted;
    private bool _isEntering;
    private bool _isWaitingBeforeFight;
    
    private float _entryWaitTimer;
    
    public bool CombatStarted => _combatStarted;
    public bool CombatFinished => _combatFinished;
    
    protected Transform EntryPoint => entryPoint;
    protected float EntrySpeed => entrySpeed;
    protected virtual bool RequiresEntryPoint => true;
    protected virtual Vector2 CombatDetectionPosition => transform.position;
    
    protected BossHealth Health => bossHealth;
    protected EelBossHealth EelHealth => eelBossHealth;
    private bool IsPaused => PauseManager.Instance != null && PauseManager.Instance.IsPaused;
    private bool HasValidHealthReferences => (bossHealth != null) != (eelBossHealth != null);
    private bool IsBossDead => bossHealth != null 
        ? bossHealth.IsDead : eelBossHealth != null && eelBossHealth.IsDead;
    
    private void Awake()
    {
        ResolveHealthReferences();
        
        if(!HasValidHealthReferences) return;
        
        if(wallAnimator != null)
            wallAnimator.SetBool(openArenaParameter, false);
        
        OnBossManagerInitialized();
    }

    private void ResolveHealthReferences()
    {
        if (bossHealth == null) bossHealth = GetComponent<BossHealth>();
        if (eelBossHealth == null) eelBossHealth = GetComponent<EelBossHealth>();
        if (wallAnimator == null) 
            wallAnimator = GameObject.FindGameObjectWithTag("CloseWall").GetComponent<Animator>();
        wallAnimator.SetBool(openArenaParameter, false);
        
        if (!HasValidHealthReferences)
        {
            enabled = false;
        }
    }
    
    private void OnEnable()
    {
        if (bossHealth != null) bossHealth.OnPhaseChanged += HandleBossPhaseChanged;
        if (eelBossHealth != null) eelBossHealth.OnPhaseChanged += HandleEelBossPhaseChanged;
    }
    
    private void OnDisable()
    {
        if (bossHealth != null) bossHealth.OnPhaseChanged -= HandleBossPhaseChanged;
        if (eelBossHealth != null) eelBossHealth.OnPhaseChanged -= HandleEelBossPhaseChanged;
    }

    private void HandleBossPhaseChanged(BossHealth.BossPhase phase)
    {
        OnBossPhaseChanged?.Invoke(phase);    
    }

    private void HandleEelBossPhaseChanged(EelBossHealth.BossPhase phase)
    {
        OnBossEelPhaseChanged?.Invoke(phase);
    }

    protected void SetCombatActive(bool active)
    {
        if(IsCombatActive == active) return;
        IsCombatActive = active;
        OnCombatStateChanged?.Invoke(active);
    }

    private void SetBossAttackingState()
    {
        if (bossHealth != null)
        {
            bossHealth.SetState(BossHealth.BossState.Attacking);
        }
        else if (eelBossHealth != null)
        {
            eelBossHealth.SetState(EelBossHealth.BossState.Attacking);
        }
    }
    
    private void Start()
    {
        TryFindPlayer();
        
        if (!HasValidHealthReferences)
        {
            enabled = false;
            return;
        }

        if (RequiresEntryPoint && EntryPoint == null)
        {
            enabled = false;
            return;
        }
        OnBossManagerStarted();
    }

    private void Update()
    {
        if (IsPaused || _combatFinished) return;
        
        if (!HasValidHealthReferences) return;
        
        if (IsBossDead)
        {
            HandleDead();
            return;
        }

        if (!_combatStarted)
        {
            CheckCombatStart();
            return;
        }

        if (_isEntering)
        {
            if (MoveBossIntoArena())
            {
                OnEntryMovementCompleted();
                _isEntering = false;
                BeginEntryWait();
            }
            return;
        }

        if (_isWaitingBeforeFight) UpdateEntryWait();
    }

    private void TryFindPlayer()
    {
        if (playerTransform != null) return;
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) playerTransform = player.transform;
    }

    private void CheckCombatStart()
    {
        if(playerTransform == null)
            TryFindPlayer();
        
        if (playerTransform == null) return;
        float distance = Vector2.Distance(CombatDetectionPosition, playerTransform.position);
        
        if(distance > combatRadius) return;
        StartCombat();
    }

    private void StartCombat()
    {
        if(_combatStarted || _combatFinished) return;
        _combatStarted = true;
        
        if(wallAnimator != null) wallAnimator.SetBool(openArenaParameter, true);

        if (!RequiresEntryPoint)
        {
            StartFight(); 
            return;
        }
        _isEntering = true;
        OnEntryStarted();
    }

    protected virtual void OnEntryStarted()
    {
    }

    protected virtual void OnEntryMovementCompleted()
    {
        if (EntryPoint != null) transform.position = EntryPoint.position;
    }
    
    protected virtual bool MoveBossIntoArena()
    {
        Vector3 targetPosition = entryPoint.position;
        transform.position = Vector3.MoveTowards(transform.position, 
            targetPosition, entrySpeed * Time.deltaTime);

        return Vector3.Distance(transform.position, targetPosition) <= entryArrivalDistance;
    }

    private void BeginEntryWait()
    {
        _entryWaitTimer = entryWaitDuration;
        if (_entryWaitTimer <= 0f)
        {
            StartFight();
            return;
        }
        _isWaitingBeforeFight = true;
    }

    private void UpdateEntryWait()
    {
        _entryWaitTimer -= Time.deltaTime;
        if(_entryWaitTimer > 0f) return;
        
        _isWaitingBeforeFight = false;
        StartFight();
    }
    
    private void PublishCurrentPhase()
    {
        if (bossHealth != null)
        {
            OnBossPhaseChanged?.Invoke(bossHealth.CurrentPhase);
        }
        else if (eelBossHealth != null)
        {
            OnBossEelPhaseChanged?.Invoke(eelBossHealth.CurrentPhase);
        }
    }

    private void HandleDead()
    {
        if(_combatFinished) return;
        FinishCombat(true);
    }

    private void StopCombat()
    {
        FinishCombat(false);
    }

    private void FinishCombat(bool defeated)
    {
        if (_combatFinished) return;
        
        _combatFinished = true;
        _isEntering = false;
        _isWaitingBeforeFight = false;
        _entryWaitTimer = 0f;
        SetCombatActive(false);
        
        OnCombatFinished();
        if(defeated) OnBossDefeated();
    }
    
    private void StartFight()
    {
        if(_combatFinished || _fightStarted) return;
        
        _fightStarted = true;
        
        if(!string.IsNullOrWhiteSpace(bossBestiaryID))
            BestiaryManager.Instance?.DiscoverEntry(bossBestiaryID);
        
        SetBossAttackingState();
        PublishCurrentPhase();
        OnFightStarted();
        SetCombatActive(true);

    }

    protected virtual void OnFightStarted()
    {
    }
    
    protected virtual void OnBossDefeated()
    {
    }
    
    protected virtual void OnCombatFinished()
    {
    }
    
    protected virtual void OnBossManagerInitialized()
    {
    }

    protected virtual void OnBossManagerStarted()
    {
    }
}
