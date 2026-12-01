using UnityEngine;
using System.Collections;

[CreateAssetMenu(fileName = "SeahorseConeSweepAttack",
    menuName = "Seahorse/Attacks/Cone Sweep" )]
public class SeahorseConeSweepAttack : SeahorseAttackData
{
    [SerializeField] private int fullCircleRepetitions = 1;
    [SerializeField] private int bulletsPerVolley = 5;
    [SerializeField] private int volleyRepetitions = 2;
    [SerializeField] private float warningDuration = 1f;
    [SerializeField] private float spreadAngle = 35f;
    [SerializeField] private float bulletSpeed = 6f;
    [SerializeField] private float bulletDamage = 10f;

    public override IEnumerator Execute(SeahorseAttackController controller)
    {
        int warningCount = controller.WarningCount;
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
