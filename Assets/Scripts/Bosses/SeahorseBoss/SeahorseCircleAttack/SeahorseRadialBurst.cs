using UnityEngine;
using System.Collections;

[CreateAssetMenu(
    fileName = "SeahorseRadialBurstAttack",
    menuName = "Seahorse/Attacks/Radial Burst"
)]
public class SeahorseRadialBurstAttack : SeahorseAttackData
{
  
    [SerializeField] private float warningDuration = 1f;

  
    [SerializeField] private int burstsPhase1 = 3;
    [SerializeField] private int bulletsPerBurstPhase1 = 12;

   
    [SerializeField] private int burstsPhase2 = 5;
    [SerializeField] private int bulletsPerBurstPhase2 = 16;

    [SerializeField] private float burstInterval = 0.4f;
    [SerializeField] private float rotationOffsetPerBurst = 10f;

  
    [SerializeField] private float bulletSpeed = 6f;
    [SerializeField] private float bulletDamage = 10f;

    public override IEnumerator Execute(SeahorseAttackController controller)
    {
        if (controller == null)
            yield break;

       
        bool isPhaseTwo =
            controller.CurrentPhase == BossHealth.BossPhase.Phase2;

        int burstCount = isPhaseTwo
            ? burstsPhase2
            : burstsPhase1;

        int bulletsPerBurst = isPhaseTwo
            ? bulletsPerBurstPhase2
            : bulletsPerBurstPhase1;

      
        controller.SetRadialWarningActive(true);

        if (warningDuration > 0f)
        {
            yield return PauseUtility.WaitForSecondsPausable(warningDuration);
        }

       
        controller.SetRadialWarningActive(false);

        
        for (int i = 0; i < burstCount; i++)
        {
            if (!controller.IsCombatActive || controller.IsBossDead)
                break;

    
            float rotationOffset = i * rotationOffsetPerBurst;

            controller.SpawnRadialBurst(
                bulletsPerBurst,
                rotationOffset,
                bulletSpeed,
                bulletDamage
            );

          
            if (i < burstCount - 1 && burstInterval > 0f)
            {
                yield return PauseUtility.WaitForSecondsPausable(burstInterval);
            }
        }

        controller.SetRadialWarningActive(false);
    }
}