using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class SharkAttackController : MonoBehaviour
{ 
    [SerializeField] private BossManager bossManager;
    [SerializeField] private SharkMovement sharkMovement;
    [SerializeField] private Transform sharkTransform;
    [SerializeField] private Transform playerTransform;
    [SerializeField] private SharkBulletSpawner sharkBulletSpawner;
    [SerializeField] private SharkWarning sharkWarning;
    [SerializeField] private SharkBiteWarning sharkBiteWarning;
    [SerializeField] private BossHealth bossHealth;
    [SerializeField] private SpriteRenderer sharkSpriteRenderer;
    [SerializeField] private SharkEnemySpawner sharkEnemySpawner;
    [SerializeField] private SharkTrailBloodPool sharkTrailBloodPool;

    [SerializeField] private List<SharkAttackData> attacks = new List<SharkAttackData>();
    [SerializeField] private float attackInterval = 1f;
    [SerializeField] private List<SharkTrailPattern> trailPatterns = new List<SharkTrailPattern>();

    public IReadOnlyList<SharkTrailPattern> TrailPatterns => trailPatterns;
    
    private bool _isAttacking;
    private bool _canAttack;
    private float facingDirectionThreshold = 0.0001f;
    public SharkMovement SharkMovement => sharkMovement;
    public Transform SharkTransform => sharkTransform;
    public SharkWarning SharkWarning => sharkWarning;
    public Transform PlayerTransform => playerTransform;
    public SharkBiteWarning SharkBiteWarning => sharkBiteWarning;
    public SharkBulletSpawner SharkBulletSpawner => sharkBulletSpawner;
    public BossHealth BossHealth => bossHealth;
    public SharkEnemySpawner SharkEnemySpawner => sharkEnemySpawner;
    
    public SharkTrailBloodPool SharkTrailBloodPool =>
        sharkTrailBloodPool;

    private bool IsPaused()
    {
        return PauseManager.Instance != null && PauseManager.Instance.IsPaused;
    }

    private void Awake()
    {
        if (bossManager == null) bossManager = GetComponentInParent<BossManager>();
        if (sharkMovement == null) sharkMovement = GetComponentInParent<SharkMovement>();
        if (bossHealth == null) bossHealth = GetComponentInParent<BossHealth>();
    }
    
    private void Start()
    {
        if (playerTransform == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if(player != null) playerTransform = player.transform;
        }
    }

    private void OnEnable()
    {
        if(bossManager == null) return;
        bossManager.OnCombatStateChanged += HandleCombatStateChanged;
        if (bossManager.IsCombatActive) HandleCombatStateChanged(true);
    }

    private void OnDisable()
    {
        if(bossManager != null) bossManager.OnCombatStateChanged -= HandleCombatStateChanged;
        StopAttacking();
    }

    private void HandleCombatStateChanged(bool isActive)
    {
        if(isActive) StartAttacking();
        else StopAttacking();
    }
    private void StartAttacking()
    {
        if (_canAttack) return;
        if(bossHealth != null && bossHealth.IsDead) return;
        
        _canAttack = true;

        StartNextAttack();
    }

    public void StopAttacking()
    {
        _canAttack = false;
        _isAttacking = false;

        StopAllCoroutines();
    }

    private void StartNextAttack()
    {
        if (IsPaused()) return;
        
        if (!_canAttack || _isAttacking) return;

        SharkAttackData attackData = GetRandomAttack();

        if (attackData == null) return;

        SharkAttack attack = attackData.CreateAttack(this);

        if (attack == null) return;

        _isAttacking = true;

        StartCoroutine(ExecuteAttack(attack));
    }

    private IEnumerator ExecuteAttack(SharkAttack attack)
    {
        yield return StartCoroutine(attack.Execute());

        _isAttacking = false;

        if (!_canAttack) yield break;

        if (attackInterval > 0f)
        {
            yield return PauseUtility.WaitForSecondsPausable(attackInterval);
        }

        while(_canAttack && IsPaused()) yield return null;
        if (!_canAttack) yield break;
        
        StartNextAttack();
    }
    
    private SharkAttackData GetRandomAttack()
    {
        if (attacks == null || attacks.Count == 0)
            return null;

        float totalWeight = 0f;

        foreach (SharkAttackData attack in attacks)
        {
            if (attack != null && attack.weight > 0f)
                totalWeight += attack.weight;
        }

        if (totalWeight <= 0f) return null;
        float randomValue = Random.Range(0f, totalWeight);

        foreach (SharkAttackData attack in attacks)
        {
            if (attack == null || attack.weight <= 0f) continue;
            randomValue -= attack.weight;
            if (randomValue <= 0f) return attack;
        }
        return null;
    }
    
    public void SetSharkFacing(bool movingRight)
    {
        sharkSpriteRenderer.flipX = movingRight;
    }
    
    public void SetSharkFacingTowards(Vector2 targetPosition)
    {
        float horizontalDirection = targetPosition.x - SharkTransform.position.x;
        if (Mathf.Abs(horizontalDirection) <= facingDirectionThreshold) return;
        SetSharkFacing(horizontalDirection > 0f);
    }
}