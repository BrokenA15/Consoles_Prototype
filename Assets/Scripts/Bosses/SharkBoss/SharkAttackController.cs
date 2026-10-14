using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SharkAttackController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SharkMovement sharkMovement;
    [SerializeField] private Transform sharkTransform;
    [SerializeField] private Transform playerTransform;
    [SerializeField] private SharkBulletSpawner sharkBulletSpawner;
    [SerializeField] private SharkWarning sharkWarning;
    [SerializeField] private SharkBiteWarning sharkBiteWarning;
    [SerializeField] private BossHealth bossHealth;
    [SerializeField] private SharkEnemySpawner sharkEnemySpawner;
    [SerializeField] private SharkTrailBloodPool sharkTrailBloodPool;

    [Header("Attacks")]
    [SerializeField] private List<SharkAttackData> attacks = new List<SharkAttackData>();
    [SerializeField] private float attackInterval = 1f;

    [Header("Trail Patterns")]
    [SerializeField] private List<SharkTrailPattern> trailPatterns =
        new List<SharkTrailPattern>();

    public IReadOnlyList<SharkTrailPattern> TrailPatterns =>
        trailPatterns;
    
    private bool isAttacking;
    private bool canAttack;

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
        return PauseManager.Instance != null &&
               PauseManager.Instance.IsPaused;
    }
    
    private void Start()
    {
        playerTransform = GameObject.FindGameObjectWithTag("Player")?.transform;
    }
    public void StartAttacking()
    {
        if (canAttack)
            return;

        canAttack = true;

        StartNextAttack();
    }

    public void StopAttacking()
    {
        canAttack = false;
        isAttacking = false;

        StopAllCoroutines();
    }

    private void StartNextAttack()
    {
        if (IsPaused())
            return;
        
        if (!canAttack || isAttacking)
            return;

        SharkAttackData attackData = GetRandomAttack();

        if (attackData == null)
            return;

        SharkAttack attack =
            attackData.CreateAttack(this);

        if (attack == null)
            return;

        isAttacking = true;

        StartCoroutine(
            ExecuteAttack(attack)
        );
    }

    private IEnumerator ExecuteAttack(SharkAttack attack)
    {
        yield return StartCoroutine(attack.Execute());

        isAttacking = false;

        if (!canAttack)
            yield break;

        if (attackInterval > 0f)
        {
            yield return PauseUtility.WaitForSecondsPausable(attackInterval);
        }

        if (IsPaused())
        {
            yield return null;
        }
        
        if (!canAttack)
            yield break;
        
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

        if (totalWeight <= 0f)
            return null;

        float randomValue = Random.Range(0f, totalWeight);

        foreach (SharkAttackData attack in attacks)
        {
            if (attack == null || attack.weight <= 0f)
                continue;

            randomValue -= attack.weight;

            if (randomValue <= 0f)
                return attack;
        }

        return null;
    }
}