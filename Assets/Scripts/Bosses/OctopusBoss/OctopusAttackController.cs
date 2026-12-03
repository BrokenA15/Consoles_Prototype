using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class OctopusAttackController : MonoBehaviour
{
    [SerializeField] private BossManager bossManager;
    [SerializeField] private BossHealth bossHealth;
    [SerializeField] private Transform playerTransform;
    [SerializeField] private BulletPool bulletPool;
    [SerializeField] private List<OctopusAttackData> attacks =
        new List<OctopusAttackData>();

    [SerializeField, Min(0f)] private float initialAttackCooldown = 4f;
    [SerializeField, Min(0f)] private float attackCooldown = 2f;

    [SerializeField] private InkBombPool inkBombPool;

    [SerializeField] private List<Transform> inkPoints = new List<Transform>();
    [SerializeField] private OctopusEnemySpawner enemySpawner;
    [SerializeField] private string centerPointTag = "OctopusCenter";

    private Transform _arenaCenter;

    public IReadOnlyList<Transform> InkPoints => inkPoints;
    public OctopusEnemySpawner EnemySpawner => enemySpawner;
    public Transform ArenaCenter => _arenaCenter;

    private Coroutine _attackRoutine;
    private OctopusAttackData _lastAttack;
    private int _consecutiveAttackCount;
    private bool _attacksLocked;
    public BossHealth BossHealth => bossHealth;
    public Transform PlayerTransform => playerTransform;
    public BulletPool BulletPool => bulletPool;
    public InkBombPool InkBombPool => inkBombPool;
    public bool IsAttacking { get; private set; }

    private void Awake()
    {
        if (bossHealth == null)
        {
            bossHealth = GetComponentInParent<BossHealth>();

            if (bossHealth == null)
                bossHealth = GetComponent<BossHealth>();
        }

        if(bossManager == null) bossManager = GetComponent<BossManager>();
        if (playerTransform == null)
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

            if (playerObject != null)
                playerTransform = playerObject.transform;
        }

        GameObject centerObject = GameObject.FindWithTag(centerPointTag);

        if (centerObject != null)
            _arenaCenter = centerObject.transform;
        
        if (enemySpawner == null)
            enemySpawner = FindFirstObjectByType<OctopusEnemySpawner>();
        
        if (bulletPool == null)
            bulletPool = FindFirstObjectByType<BulletPool>();
        
        if (inkBombPool == null)
            inkBombPool = FindFirstObjectByType<InkBombPool>();
    }

    private void OnEnable()
    {
        if (bossManager == null) return;

        bossManager.OnCombatStateChanged += HandleCombatStateChanged;

        if (bossManager.IsCombatActive) HandleCombatStateChanged(true);
    }

    private void OnDisable()
    {
        if (bossManager != null) bossManager.OnCombatStateChanged -= HandleCombatStateChanged;
        StopAttacking();
    }
    
    private void HandleCombatStateChanged(bool active)
    {
        if (active) StartAttacking();
        else StopAttacking();
    }

    public void StartAttacking()
    {
        if (_attacksLocked || IsAttacking || bossHealth == null || bossHealth.IsDead) return;
        
        if (attacks == null || attacks.Count == 0) return;
        
        IsAttacking = true;
        _attackRoutine = StartCoroutine(AttackRoutine());
    }

    public void StopAttacking()
    {
        IsAttacking = false;

        if (_attackRoutine != null)
        {
            StopCoroutine(_attackRoutine);
            _attackRoutine = null;
        }

        StopAllCoroutines();
    }
    
    public void LockAttacks()
    {
        _attacksLocked = true;
        StopAttacking();

        Debug.Log("[Octopus] Ataques normales bloqueados. Inicia fase especial.");
    }

    private IEnumerator AttackRoutine()
    {
        yield return PauseUtility.WaitForSecondsPausable(initialAttackCooldown);

        while (IsAttacking && !_attacksLocked)
        {
            if (IsPaused())
            {
                yield return null;
                continue;
            }

            OctopusAttackData selectedAttack = SelectRandomAttack();

            if (selectedAttack == null)
            {
                yield return null;
                continue;
            }

            RegisterAttack(selectedAttack);

            yield return StartCoroutine(selectedAttack.Execute(this));

            if (!IsAttacking)
                break;

            yield return PauseUtility.WaitForSecondsPausable(attackCooldown);
        }

        _attackRoutine = null;
        IsAttacking = false;
    }

    private OctopusAttackData SelectRandomAttack()
    {
        List<OctopusAttackData> availableAttacks =
            new List<OctopusAttackData>();

        foreach (OctopusAttackData attack in attacks)
        {
            if (attack == null || attack.Weight <= 0f)
                continue;

            if (_consecutiveAttackCount >= 2 && attack == _lastAttack)
                continue;

            availableAttacks.Add(attack);
        }
        
        if (availableAttacks.Count == 0 && _consecutiveAttackCount >= 2)
        {
            foreach (OctopusAttackData attack in attacks)
            {
                if (attack != null && attack.Weight > 0f)
                    availableAttacks.Add(attack);
            }
        }

        if (availableAttacks.Count == 0)
            return null;

        float totalWeight = 0f;

        foreach (OctopusAttackData attack in availableAttacks)
            totalWeight += attack.Weight;

        float randomValue = Random.Range(0f, totalWeight);

        foreach (OctopusAttackData attack in availableAttacks)
        {
            randomValue -= attack.Weight;

            if (randomValue <= 0f)
                return attack;
        }

        return availableAttacks[availableAttacks.Count - 1];
    }

    private void RegisterAttack(OctopusAttackData attack)
    {
        if (_lastAttack == attack)
        {
            _consecutiveAttackCount++;
        }
        else
        {
            _lastAttack = attack;
            _consecutiveAttackCount = 1;
        }
    }

    private bool IsPaused()
    {
        return PauseManager.Instance != null && PauseManager.Instance.IsPaused;
    }
}
