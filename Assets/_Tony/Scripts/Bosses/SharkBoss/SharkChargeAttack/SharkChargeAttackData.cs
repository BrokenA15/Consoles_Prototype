using UnityEngine;

[CreateAssetMenu(
    fileName = "SharkChargeAttack",
    menuName = "Shark/Attacks/Charge Attack"
)]
public class SharkChargeAttackData : SharkAttackData
{
    [Header("Exit")]
    [Min(0f)]
    public float exitSpeed = 8f;
    
    [Header("Charge")]
    [Min(0f)]
    public float chargeSpeed = 20f;

    [Min(0f)]
    public float preparationTime = 1f;

    [Header("Charges")]
    [Min(1)]
    public int minCharges = 4;
    [Min(2)]
    public int maxCharges = 5;
    
    [Min(0f)]
    public float timeBetweenCharges = 2f;
    
    [Header("Lane")]
    [Min(0f)]
    public float laneMargin = 1f;
    
    [Header("Warning")]
    [Min(0.4f)]
    public float warningDuration = 1f;
    
    [Header("Return")]
    [Min(0f)]
    public float returnSpeed = 8f;

    public override SharkAttack CreateAttack(
        SharkAttackController controller
    )
    {
        return new SharkChargeAttack(
            controller,
            this
        );
    }
}