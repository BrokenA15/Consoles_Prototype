using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EelAttackController : MonoBehaviour
{
    [SerializeField] private EelBossHealth bossHealth;
    [SerializeField] private Transform playerTransform;
    [SerializeField] private BulletPool bulletPool;
    [SerializeField] private BossManager bossManager;
    [SerializeField]
    private List<EelAttackData> attacks = new List<EelAttackData>();

    [Min(0f)]
    [SerializeField] private float attackCooldown = 2f;
    [SerializeField] private float initialAttackCooldown = 4f;
    [SerializeField]
    private List<Transform> electricWarningPatterns =
    new List<Transform>();

    public bool IsAttacking { get; private set; }
    private EelBossHealth.BossPhase _currentPhase = EelBossHealth.BossPhase.Phase1;
    public EelBossHealth.BossPhase CurrentPhase => _currentPhase;
    
    public EelBossHealth BossHealth => bossHealth;
    public Transform PlayerTransform => playerTransform;
    public BulletPool BulletPool => bulletPool;
    [SerializeField] private EelBulletBurstAttack passiveBulletBurstAttack;
    private Coroutine _attackCoroutine;
    private Coroutine _passiveBulletBurstCoroutine;
    private bool _combatActive;
    private EelAttackData _lastAttack;
    private int _consecutiveAttackCount;
    private bool _attacksLocked;
    public IReadOnlyList<Transform> ElectricWarningPatterns => electricWarningPatterns;

    private void Awake()
    {
        if(bossManager == null) bossManager = GetComponent<BossManager>();
        if(bossHealth == null) bossHealth = GetComponentInParent<EelBossHealth>();
    }

    private void OnEnable()
    {
        if (bossManager == null) return;

        bossManager.OnCombatStateChanged += HandleCombatStateChanged;
        bossManager.OnBossEelPhaseChanged += HandlePhaseChanged;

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
            bossManager.OnBossEelPhaseChanged -= HandlePhaseChanged;
        }
        StopAttacking();
    }

    private void HandleCombatStateChanged(bool active)
    {
        if(active) StartAttacking();
        else StopAttacking();
    }

    private void HandlePhaseChanged(EelBossHealth.BossPhase phase)
    {
        _currentPhase = phase;
    }
    private void Start()
    {
        if (playerTransform == null)
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject != null)
            {
                playerTransform = playerObject.transform;
            }
        }
    }
    
    public void StartAttacking()
    {
        if (_combatActive || _attacksLocked)
            return;

        _combatActive = true;
        _attackCoroutine = StartCoroutine(AttackRoutine());
        StartPassiveBulletBurst();
    }

    public void StopAttacking()
    {
        _combatActive = false;

        if (_attackCoroutine != null)
        {
            StopCoroutine(_attackCoroutine);
            _attackCoroutine = null;
        }

        StopPassiveBulletBurst();
        IsAttacking = false;
    }
    
    public void StopAttackingPermanently()
    {
        _attacksLocked = true;
        StopAttacking();
    }
    
    private IEnumerator AttackRoutine()
    {
        if (initialAttackCooldown > 0f)
        {
            yield return PauseUtility.WaitForSecondsPausable(initialAttackCooldown);
        }

        while (_combatActive)
        {
            EelAttackData selectedAttack = SelectRandomAttack();

            if (selectedAttack == null)
            {
                yield return null;
                continue;
            }

            IsAttacking = true;

            yield return StartCoroutine(selectedAttack.Execute(this));

            IsAttacking = false;
            
            if (!_combatActive)
                yield break;
                        
            if (attackCooldown > 0f)
            {
                yield return PauseUtility.WaitForSecondsPausable(attackCooldown);
            }
        }
    }

    private EelAttackData SelectRandomAttack()
    {
        if (attacks.Count == 0)
            return null;

        float totalWeight = 0f;

        foreach (EelAttackData attack in attacks)
        {
            if (attack == null)
                continue;
            
            if (attack == _lastAttack && _consecutiveAttackCount >= 2)
            {
                continue;
            }
            totalWeight += Mathf.Max(0f, attack.Weight);
        }
        if (totalWeight <= 0f)
            return null;

        float randomValue = Random.Range(0f, totalWeight);

        foreach (EelAttackData attack in attacks)
        {
            if (attack == null)
                continue;

            if (attack == _lastAttack && _consecutiveAttackCount >= 2)
            {
                continue;
            }

            randomValue -= Mathf.Max(0f, attack.Weight);

            if (randomValue <= 0f)
            {
                UpdateAttackHistory(attack);
                return attack;
            }
        }
        return null;
    }
    
    private void UpdateAttackHistory(EelAttackData selectedAttack)
    {
        if (selectedAttack == _lastAttack)
        {
            _consecutiveAttackCount++;
        }
        else
        {
            _lastAttack = selectedAttack;
            _consecutiveAttackCount = 1;
        }
    }
    
    private void StartPassiveBulletBurst()
    {
        if (passiveBulletBurstAttack == null)
            return;

        if (_passiveBulletBurstCoroutine != null)
            return;

        _passiveBulletBurstCoroutine =
            StartCoroutine(passiveBulletBurstAttack.ExecutePassive(this));
    }
    
    private void StopPassiveBulletBurst()
    {
        if (_passiveBulletBurstCoroutine == null)
            return;

        StopCoroutine(_passiveBulletBurstCoroutine);

        _passiveBulletBurstCoroutine = null;
    }
}
