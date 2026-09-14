using UnityEngine;

[CreateAssetMenu(
    fileName = "SharkBiteAttack",
    menuName = "Shark/Attacks/Bite Attack"
)]

public class SharkBiteAttackData : SharkAttackData
{
    [Header("Preparation")]
    [Min(0f)]
    public float preparationTime = 1f;

    [Header("Warning")]
    [Min(0f)]
    public float warningDuration = 2f;

    [Min(0f)]
    public float warningFollowSpeed = 3f;

    [Min(0f)]
    public float warningStartSize = 1f;

    [Min(0f)]
    public float warningEndSize = 3f;

    [Header("Attack")]
    [Min(0f)]
    public float biteDuration = 0.5f;

    [Header("Exit")]
    [Min(0f)]
    public float exitSpeed = 8f;

    [Header("Return")]
    [Min(0f)]
    public float returnSpeed = 8f;

    public override SharkAttack CreateAttack(
        SharkAttackController controller
    )
    {
        return new SharkBiteAttack(controller, this);
    }
}
