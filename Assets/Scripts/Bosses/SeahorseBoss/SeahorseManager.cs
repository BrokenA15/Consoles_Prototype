using UnityEngine;
using System.Collections;

public class SeahorseManager : MonoBehaviour
{
    [SerializeField] private BossHealth bossHealth;
    [SerializeField] private SeahorseMovement seahorseMovement;
    [SerializeField] private SeahorseAttackController attackController;
    [SerializeField] private Animator wallAnimator;
    [SerializeField] private Transform playerTransform;

    [SerializeField] private string bossBestiaryID = "";
    
    [SerializeField, Min(0.1f)]
    private float combatRadius = 15f;

    [SerializeField]
    private string openArenaParameter = "OpenArena";
    [SerializeField] private Transform entryPoint;

    [SerializeField, Min(0.01f)]
    private float entrySpeed = 4f;

    [SerializeField, Min(0f)]
    private float entryWaitDuration = 1f;

    private bool _combatStarted;
    private bool _combatFinished;
    private bool _isEntering;

    private Coroutine _entryCoroutine;

    public bool CombatStarted => _combatStarted;
    public bool CombatFinished => _combatFinished;
    public bool IsEntering => _isEntering;

    private bool IsPaused => PauseManager.Instance != null && PauseManager.Instance.IsPaused;

    private void Awake()
    {
        if (bossHealth == null) bossHealth = GetComponent<BossHealth>();

        if (seahorseMovement == null) seahorseMovement = GetComponent<SeahorseMovement>();

        if (attackController == null) attackController = GetComponent<SeahorseAttackController>();

       wallAnimator.SetBool(openArenaParameter, false);
        
       seahorseMovement.SetMovementEnabled(false);
        attackController.StopAttacking();
        attackController.enabled = false;
        
    }

    private void Start()
    {
        if (playerTransform == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            playerTransform = player.transform;
        }
    }

    private void Update()
    {
        if (IsPaused || _combatFinished) return;

        if (bossHealth.IsDead)
        {
            HandleDead();
            return;
        }
        if (!_combatStarted)
        {
            CheckCombatStart();
        }
    }

    private void CheckCombatStart()
    {
        if (playerTransform == null) return;
        
        float distance = Vector2.Distance(transform.position, playerTransform.position);
        if (distance <= combatRadius) StartCombat();
    }

    private void StartCombat()
    {
        if (_combatStarted || _combatFinished) return;
        _combatStarted = true;
        _isEntering = true;

        if (wallAnimator != null)
        {
            wallAnimator.SetBool(openArenaParameter, true);
        }

        _entryCoroutine = StartCoroutine(EntrySequence());
    }

    private IEnumerator EntrySequence()
    {
        seahorseMovement.StartEntryMovement(entryPoint);
        while (seahorseMovement != null && seahorseMovement.IsEntering)
        {
            if (_combatFinished || bossHealth.IsDead) yield break;
            yield return null;
        }
        
        if (_combatFinished || bossHealth.IsDead) yield break;
        
        _isEntering = false;

        if (entryWaitDuration > 0f)
        {
            yield return PauseUtility.WaitForSecondsPausable(entryWaitDuration);
        }
        
        if (_combatFinished || bossHealth.IsDead) yield break;

        StartFight();
        _entryCoroutine = null;
    }

    private void StartFight()
    {
        if(_combatFinished) return;
        
        BestiaryManager.Instance?.DiscoverEntry(bossBestiaryID);
        
        if(seahorseMovement != null) seahorseMovement.SetMovementEnabled(true);

        
        attackController.enabled = true;
        attackController.StartAttacking();
        
        
        if (bossHealth != null)
        {
            bossHealth.SetState(BossHealth.BossState.Attacking);
        }
    }
    
    private void HandleDead()
    {
        if (_combatFinished)
            return;

        _combatFinished = true;
        _isEntering = false;

        if (_entryCoroutine != null)
        {
            StopCoroutine(_entryCoroutine);
            _entryCoroutine = null;
        }

        if (seahorseMovement != null)
        {
            seahorseMovement.StopMovement();
        }

        
        attackController.StopAttacking();
        attackController.enabled = false;
        
    }
    
    public void StopCombat()
    {
        HandleDead();
    }
    
    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(transform.position, combatRadius);
    }
}
