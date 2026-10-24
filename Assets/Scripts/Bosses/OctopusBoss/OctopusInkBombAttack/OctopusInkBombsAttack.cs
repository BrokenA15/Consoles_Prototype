using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "OctopusInkBombsAttack",
    menuName = "Octopus/Attacks/Ink Bombs"
)]
public class OctopusInkBombsAttack : OctopusAttackData
{
    [Header("Phase 1")]
    [SerializeField, Min(1)] private int phase1BombCount = 4;

    [Header("Phase 2")]
    [SerializeField, Min(1)] private int phase2BombCount = 6;

    [Header("Bomb Settings")]
    [SerializeField, Min(0f)] private float bombSpeed = 3f;
    [SerializeField, Min(0.1f)] private float bombLifetime = 6f;
    [SerializeField, Min(0f)] private float bombDamage = 15f;

    [Header("Spawn Pattern")]
    [SerializeField] private float startingAngle = 0f;
    [SerializeField, Min(0f)] private float spawnRadius = 1f;
    [SerializeField, Min(0f)] private float timeBetweenBombs = 0.15f;

    [Header("Attack Completion")]
    [SerializeField, Min(0f)] private float waitAfterLastBomb = 0.5f;
    
    public override IEnumerator Execute(OctopusAttackController controller)
    {
        if (controller == null 
            || controller.BossHealth == null 
            || controller.InkBombPool == null)
        {
            yield break;
        }

        bool phase2 = controller.BossHealth.CurrentPhase == BossHealth.BossPhase.Phase2;
        int bombCount = phase2 ? phase2BombCount : phase1BombCount;

        Vector2 origin = controller.transform.position;
        float angleStep = 360f / bombCount;

        for (int i = 0; i < bombCount; i++)
        {
            if (controller.BossHealth == null)
                yield break;

            float angle = startingAngle + angleStep * i;
            float radians = angle * Mathf.Deg2Rad;

            Vector2 direction = new Vector2(
                Mathf.Cos(radians), Mathf.Sin(radians));

            InkBomb bomb = controller.InkBombPool.GetBomb();
            
            if (bomb != null)
            {
                Vector2 spawnPosition = origin + direction * spawnRadius;
                bomb.transform.position = spawnPosition;

                bomb.Activate(direction, bombSpeed, bombLifetime, bombDamage);
            }

            if (timeBetweenBombs > 0f && i < bombCount - 1)
            {
                yield return PauseUtility.WaitForSecondsPausable(timeBetweenBombs);
            }
        }

        if (waitAfterLastBomb > 0f)
        {
            yield return PauseUtility.WaitForSecondsPausable(waitAfterLastBomb);
        }
    }
}
