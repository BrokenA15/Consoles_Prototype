using UnityEngine;
using System.Collections;

[CreateAssetMenu(fileName = "SeahorseConeSweepAttack",
    menuName = "Seahorse/Attacks/Cone Sweep" )]
public class SeahorseConeSweepAttack : SeahorseAttackData
{
    [SerializeField] private int fullCircleRepetitionsPhase1 = 1;
    [SerializeField] private int fullCircleRepetitionsPhase2 = 2;
    [SerializeField] private int bulletsPerVolleyPhase1 = 5;
    [SerializeField] private int bulletsPerVolleyPhase2 = 8;
    [SerializeField] private int volleyRepetitions = 2;
    [SerializeField] private float warningDuration = 1f;
    [SerializeField] private float spreadAngle = 35f;
    [SerializeField] private float bulletSpeed = 6f;
    [SerializeField] private float bulletDamage = 10f;

    public override IEnumerator Execute(SeahorseAttackController controller)
    {
        bool isPhaseTwo = controller.CurrentPhase == BossHealth.BossPhase.Phase2;
        
        int fullCircleRepetitions = isPhaseTwo ? fullCircleRepetitionsPhase2 : fullCircleRepetitionsPhase1;
        int bulletsPerVolley = isPhaseTwo ? bulletsPerVolleyPhase2 : bulletsPerVolleyPhase1;
        int warningCount = controller.WarningCount; 
        fullCircleRepetitions = Mathf.Max(1, fullCircleRepetitions);
        bulletsPerVolley = Mathf.Max(1, bulletsPerVolley);
        volleyRepetitions = Mathf.Max(1, volleyRepetitions);
        
        int totalDirections = warningCount * fullCircleRepetitions;
        int lastTick = totalDirections + volleyRepetitions - 1;

        for (int tick = 0; tick <= lastTick; tick++)
        {
            if (!controller.IsCombatActive || controller.IsBossDead) break;
            if (tick > 0 && tick - 1 < totalDirections)
            {
                int previousIndex = (tick - 1) % warningCount;
                controller.SetWarningActive(previousIndex, false);
            }
            
            if (tick < totalDirections)
            {
                int currentIndex = tick % warningCount;
                controller.SetWarningActive(currentIndex, true);
            }
            
            int firstDirection = Mathf.Max(0, tick - volleyRepetitions);
            int lastDirection = Mathf.Min(totalDirections - 1, tick - 1);
            
            for (int directionIndex = firstDirection; directionIndex <= lastDirection; directionIndex++)
            {
                int volleyIndex = tick - directionIndex - 1;
                if (volleyIndex < 0 || volleyIndex >= volleyRepetitions) continue;
                int warningIndex = directionIndex % warningCount;

                controller.SpawnShotgunVolley(warningIndex, bulletsPerVolley,
                    spreadAngle, bulletSpeed, bulletDamage);
            }
            
            if (tick < lastTick) yield return PauseUtility.WaitForSecondsPausable(warningDuration);
        }
        controller.HideAllWarnings();
    }
}
