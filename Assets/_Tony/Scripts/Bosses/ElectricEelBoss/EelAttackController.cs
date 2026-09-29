using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EelAttackController : MonoBehaviour
{
    [Header("Attacks")]
    [SerializeField]
    private List<EelAttackData> attacks = new List<EelAttackData>();

    [Min(0f)]
    [SerializeField] private float attackCooldown = 2f;

    [Header("Electric Attack")]
    [SerializeField]
    private List<Transform> electricWarningPatterns =
    new List<Transform>();

    public bool IsAttacking { get; private set; }

    private Coroutine attackCoroutine;

    public IReadOnlyList<Transform> ElectricWarningPatterns => electricWarningPatterns;

    private void Start()
    {
        attackCoroutine = StartCoroutine(AttackRoutine());
    }

    private IEnumerator AttackRoutine()
    {
        while (true)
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

            if (attackCooldown > 0f)
            {
                yield return new WaitForSeconds(
                    attackCooldown
                );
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

            totalWeight += Mathf.Max(0f, attack.Weight);
        }

        if (totalWeight <= 0f)
            return null;

        float randomValue = Random.Range(0f, totalWeight);

        foreach (EelAttackData attack in attacks)
        {
            if (attack == null)
                continue;

            randomValue -= Mathf.Max(0f, attack.Weight);

            if (randomValue <= 0f)
                return attack;
        }

        return null;
    }
}
