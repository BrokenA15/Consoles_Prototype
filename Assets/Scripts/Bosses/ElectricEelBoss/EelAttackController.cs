using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EelAttackController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private EelBossHealth bossHealth;
    [SerializeField] private Transform playerTransform;
    [SerializeField] private BulletPool bulletPool;
    
    [Header("Attacks")]
    [SerializeField]
    private List<EelAttackData> attacks = new List<EelAttackData>();

    [Min(0f)]
    [SerializeField] private float attackCooldown = 2f;
    [SerializeField] private float initialAttackCooldown = 4f;
    [Header("Electric Attack")]
    [SerializeField]
    private List<Transform> electricWarningPatterns =
    new List<Transform>();

    public bool IsAttacking { get; private set; }

    public EelBossHealth BossHealth => bossHealth;
    public Transform PlayerTransform => playerTransform;
    public BulletPool BulletPool => bulletPool;
    
    [Header("Passive Bullet Burst")]
    [SerializeField]
    private EelBulletBurstAttack passiveBulletBurstAttack;
    private Coroutine attackCoroutine;
    private Coroutine passiveBulletBurstCoroutine;
    private bool combatActive;
    private EelAttackData lastAttack;
    private int consecutiveAttackCount;
    public IReadOnlyList<Transform> ElectricWarningPatterns => electricWarningPatterns;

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
        if (combatActive)
            return;

        combatActive = true;
        attackCoroutine = StartCoroutine(AttackRoutine());
        StartPassiveBulletBurst();
    }

    public void StopAttacking()
    {
        combatActive = false;

        if (attackCoroutine != null)
        {
            StopCoroutine(attackCoroutine);
            attackCoroutine = null;
        }

        StopPassiveBulletBurst();
        IsAttacking = false;
    }
    
    private IEnumerator AttackRoutine()
    {
        if (initialAttackCooldown > 0f)
        {
            yield return PauseUtility.WaitForSecondsPausable(initialAttackCooldown);
        }

        while (combatActive)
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
            
            if (!combatActive)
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
            
            if (attack == lastAttack && consecutiveAttackCount >= 2)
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

            if (attack == lastAttack && consecutiveAttackCount >= 2)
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
        if (selectedAttack == lastAttack)
        {
            consecutiveAttackCount++;
        }
        else
        {
            lastAttack = selectedAttack;
            consecutiveAttackCount = 1;
        }
    }
    
    private void StartPassiveBulletBurst()
    {
        if (passiveBulletBurstAttack == null)
            return;

        if (passiveBulletBurstCoroutine != null)
            return;

        passiveBulletBurstCoroutine =
            StartCoroutine(passiveBulletBurstAttack.ExecutePassive(this));
    }
    
    private void StopPassiveBulletBurst()
    {
        if (passiveBulletBurstCoroutine == null)
            return;

        StopCoroutine(passiveBulletBurstCoroutine);

        passiveBulletBurstCoroutine = null;
    }
}
