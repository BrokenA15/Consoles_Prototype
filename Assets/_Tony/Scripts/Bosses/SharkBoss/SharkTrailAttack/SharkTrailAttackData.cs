using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "SharkTrailAttack",
    menuName = "Shark/Attacks/Trail"
)]
public class SharkTrailAttackData : SharkAttackData
{
  
    [Header("Movement")]
    [Min(0f)]
    [SerializeField] private float sharkExitSpeed = 8f;

    [Min(0f)]
    [SerializeField] private float sharkTrailSpeed = 15f;

    [Min(0f)]
    [SerializeField] private float sharkReturnSpeed = 8f;

    [Min(0.01f)]
    [SerializeField] private float pointTolerance = 0.05f;

    [Header("Bait")]
    [SerializeField] private GameObject baitPrefab;

    [SerializeField] private SharkTrailBloodPool bloodPool;

    [Min(0f)]
    [SerializeField] private float baitSpeed = 15f;

    [Header("Timing")]
    [Min(0f)]
    [SerializeField] private float preparationTime = 1f;

    public float SharkExitSpeed =>
        sharkExitSpeed;

    public float SharkTrailSpeed =>
        sharkTrailSpeed;

    public float SharkReturnSpeed =>
        sharkReturnSpeed;

    public float PointTolerance =>
        pointTolerance;

    public GameObject BaitPrefab =>
        baitPrefab;

    public float BaitSpeed =>
        baitSpeed;

    public float PreparationTime =>
        preparationTime;
    
    public SharkTrailBloodPool BloodPool =>
        bloodPool;

    public override SharkAttack CreateAttack(
        SharkAttackController controller
    )
    {
        return new SharkTrailAttack(
            controller,
            this
        );
    }
}