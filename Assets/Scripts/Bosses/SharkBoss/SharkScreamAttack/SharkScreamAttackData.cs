using UnityEngine;

[CreateAssetMenu(
    fileName = "SharkScreamAttack",
    menuName = "Shark/Attacks/Scream Attack"
)]
public class SharkScreamAttackData : SharkAttackData
{
    [Header("Preparation")]
    [Min(0f)]
    public float preparationTime = 1f;

    [Header("Scream")]
    [Min(0f)]
    public float screamDuration = 5f;
    [Header("Scream Rotation")]
    [Min(0f)]
    public float screamRotationPerBurst = 10f;
    [Header("Scream Rotation")]
    public float screamRotationStep = 10f;
    public float screamRotationLimit = 20f;
    [Header("Phase 1")]
    [Min(1)]
    public int phase1MinEnemies = 3;

    [Min(1)]
    public int phase1MaxEnemies = 5;

    [Min(0f)]
    public float phase1BubbleInterval = 1f;

    [Header("Phase 2")]
    [Min(1)]
    public int phase2MinEnemies = 8;

    [Min(1)]
    public int phase2MaxEnemies = 9;

    [Min(0f)]
    public float phase2BubbleInterval = 0.5f;

    [Header("Enemy")]
    public GameObject enemyPrefab;

    [Min(0f)]
    public float enemySpawnMargin = 1f;

    public override SharkAttack CreateAttack(
        SharkAttackController controller
    )
    {
        return new SharkScreamAttack(
            controller,
            this
        );
    }
}