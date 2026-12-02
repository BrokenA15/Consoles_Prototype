using UnityEngine;
using System.Collections;

[CreateAssetMenu(fileName = "SeahorseWallChargeAttack",
    menuName = "Seahorse/Attacks/Wall Charge" )]
public class SeahorseWallChargeAttack : SeahorseAttackData
{
    public override IEnumerator Execute(SeahorseAttackController controller)
    {
        controller.ResetWallSpikeAnimations();
        if (!controller.MoveSeahorseToCenter()) yield break;
        
        while (!controller.HasSeahorseReachedSpecialDestination)
        {
            if (!controller.IsCombatActive || controller.IsBossDead) yield break;
            yield return null;
        }
        if (!controller.IsCombatActive || controller.IsBossDead) yield break;
        if (!controller.MoveSeahorseToRandomWallPoint()) yield break;
        while (!controller.HasSeahorseReachedSpecialDestination)
        {
            if (!controller.IsCombatActive || controller.IsBossDead) yield break;
            yield return null;
        }
        if (!controller.IsCombatActive || controller.IsBossDead) yield break;
        controller.ActivateSelectedWallSpikes();
        controller.ResumeSeahorseMovement();
    }
}
