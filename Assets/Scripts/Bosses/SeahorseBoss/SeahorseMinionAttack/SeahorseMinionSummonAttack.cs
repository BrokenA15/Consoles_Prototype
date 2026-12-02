using UnityEngine;
using System.Collections;

[CreateAssetMenu(fileName = "SeahorseMinionSummonAttack",
    menuName = "Seahorse/Attacks/Minion Summon" )]
public class SeahorseMinionSummonAttack : SeahorseAttackData
{
    [SerializeField] private float phase1Duration = 15f;
    [SerializeField] private int enemiesPerWavePhase1 = 2;
    [SerializeField] private float phase2Duration = 20f;
    [SerializeField] private int enemiesPerWavePhase2 = 4;
    [SerializeField] private float spawnInterval = 1f;
    [SerializeField] private float timeBetweenWaves = 2f;

    private void OnValidate()
    {
        phase1Duration = Mathf.Max(0f, phase1Duration);
        phase2Duration = Mathf.Max(0f, phase2Duration);
        enemiesPerWavePhase1 = Mathf.Max(1, enemiesPerWavePhase1);
        enemiesPerWavePhase2 = Mathf.Max(1, enemiesPerWavePhase2);

        spawnInterval = Mathf.Max(0.1f, spawnInterval);
        timeBetweenWaves = Mathf.Max(0.1f, timeBetweenWaves);
    }

    public override IEnumerator Execute(SeahorseAttackController controller)
    {
        if (!controller.MoveSeahorseToCenter()) yield break;
        while (!controller.HasSeahorseReachedSpecialDestination)
        {
            if (!controller.IsCombatActive || controller.IsBossDead) yield break;
            yield return null;
        }
        float elapsedTime = 0f;
        
        while (true)
        {
            if (!controller.IsCombatActive || controller.IsBossDead) yield break;
            bool isPhaseTwo = controller.CurrentPhase == BossHealth.BossPhase.Phase2;
            float attackDuration = isPhaseTwo ? phase2Duration : phase1Duration;
            int enemiesPerWave = isPhaseTwo ? enemiesPerWavePhase2 : enemiesPerWavePhase1;
            
            if (elapsedTime >= attackDuration) break;
            for (int i = 0; i < enemiesPerWave; i++)
            {
                if (!controller.IsCombatActive || controller.IsBossDead) yield break;
                if (elapsedTime >= attackDuration) break;
                controller.SpawnMinionAtRandomPoints();
                
                if (i < enemiesPerWave - 1)
                {
                    float waitDuration = Mathf.Min(spawnInterval, attackDuration - elapsedTime);
                    if (waitDuration > 0f)
                    {
                        yield return PauseUtility.WaitForSecondsPausable(waitDuration);
                        elapsedTime += waitDuration;
                    }
                }
            }
            if (!controller.IsCombatActive || controller.IsBossDead) yield break;
            
            float nextAttackDuration = controller.CurrentPhase == BossHealth.BossPhase.Phase2 
                ? phase2Duration : phase1Duration;
            if (elapsedTime >= nextAttackDuration) break;
            float waveWaitDuration = Mathf.Min(timeBetweenWaves, attackDuration - elapsedTime);
            if (waveWaitDuration > 0f)
            {
                yield return PauseUtility.WaitForSecondsPausable(waveWaitDuration);
                elapsedTime += waveWaitDuration;
            }
        }
        if (controller.IsCombatActive && !controller.IsBossDead)
        {
            controller.ResumeSeahorseMovement();
        }
    }
}