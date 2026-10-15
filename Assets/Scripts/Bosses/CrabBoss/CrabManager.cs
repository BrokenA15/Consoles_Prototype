using UnityEngine;

public class CrabManager : MonoBehaviour
{
     [Header("References")]
    [SerializeField] private BossHealth bossHealth;
    [SerializeField] private CrabMovement crabMovement;
    [SerializeField] private CrabAttackController attackController;
    [SerializeField] private Animator wallAnimator;
    [SerializeField] private Transform playerTransform;
    [SerializeField] private Animator crabAnimator;
    [SerializeField] private string enterAnimationTrigger = "EnterArena";
    
    [Header("Arena")]
    [Min(0.1f)]
    [SerializeField] private float combatRadius = 15f;
    [SerializeField] private string openArenaParameter = "OpenArena";

    [Header("Crab Entry")]
    [SerializeField] private Transform entryPoint;

    [Min(0.1f)]
    [SerializeField] private float entrySpeed = 4f;

    private bool _combatStarted;
    private bool _combatFinished;
    private bool _isEntering;

    public bool CombatStarted => _combatStarted;
    public bool CombatFinished => _combatFinished;

    private void Awake()
    {
        if (crabMovement == null)
            crabMovement = GetComponent<CrabMovement>();

        if (attackController == null)
            attackController = GetComponent<CrabAttackController>();

        if (bossHealth == null)
            bossHealth = GetComponent<BossHealth>();

        if (wallAnimator != null)
            wallAnimator.SetBool(openArenaParameter, false);
        
        if (crabMovement != null)
            crabMovement.enabled = false;

        if (attackController != null)
            attackController.enabled = false;
    }

    private void Start()
    {
        if (playerTransform == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");

            if (player != null)
                playerTransform = player.transform;
        }

        if (bossHealth == null)
        {
            enabled = false;
            return;
        }

        if (crabMovement == null)
        {
            enabled = false;
            return;
        }

        if (attackController == null)
        {
            enabled = false;
            return;
        }

        if (entryPoint == null)
        {
            enabled = false;
        }
    }

    private void Update()
    {
        if (PauseManager.Instance != null && PauseManager.Instance.IsPaused)
        {
            return;
        }

        if (_combatFinished)
            return;

        if (bossHealth.IsDead)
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
            MoveIntoArena();
    }

    private void CheckCombatStart()
    {
        if (playerTransform == null)
            return;

        float distance = Vector2.Distance(transform.position, playerTransform.position);

        if (distance > combatRadius)
            return;

        StartCombat();
    }

    private void StartCombat()
    {
        if (_combatStarted || _combatFinished)
            return;

        _combatStarted = true;
        _isEntering = true;

        if (wallAnimator != null)
        {
            wallAnimator.SetBool(openArenaParameter, true);
        }
    }

    
    private void MoveIntoArena()
    {
        if (entryPoint == null)
            return;

        Vector2 currentPosition = transform.position;
        Vector2 targetPosition = entryPoint.position;

        Vector2 direction = (targetPosition - currentPosition).normalized;
        
        transform.position = Vector2.MoveTowards(currentPosition,
            targetPosition, entrySpeed * Time.deltaTime);

        if (Vector2.Distance(transform.position, targetPosition) > 0.05f)
            return;

        transform.position = targetPosition;
        _isEntering = false;

        StartFight();
    }


    private void StartFight()
    {
        if (_combatFinished)
            return;

        if (crabMovement != null)
            crabMovement.enabled = true;

        if (attackController != null)
            attackController.enabled = true;

        if (bossHealth != null)
            bossHealth.SetState(BossHealth.BossState.Attacking);
    }

    private void HandleDead()
    {
        if (_combatFinished)
            return;

        _combatFinished = true;
        _isEntering = false;

        if (crabMovement != null)
            crabMovement.enabled = false;

        if (attackController != null)
            attackController.enabled = false;
    }

    public void StopCombat()
    {
        HandleDead();
    }
}
