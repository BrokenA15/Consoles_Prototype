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
    
    [Header("Bite Bullets")]
    [Min(1)]
    public int biteBursts = 4;

    [Min(0.01f)]
    public float biteBurstInterval = 0.5f;

    [Min(1)]
    public int biteBulletsPerBurstP1 = 16;
    [Min(1)]
    public int biteBulletsPerBurstP2 = 32;

    [Min(0f)]
    public float biteBulletSpeed = 5f;

    [Min(0f)]
    public float biteBulletDamage = 10f;

    [Min(0)]
    public int biteGapSize = 3;

    [Min(0f)]
    public float biteGapAngleStep = 25f;
    
    [SerializeField] private float biteRotationStep = 25f;

    public float BiteRotationStep => biteRotationStep;

    public override SharkAttack CreateAttack(
        SharkAttackController controller
    )
    {
        return new SharkBiteAttack(controller, this);
    }
}
