using System.Collections;
using UnityEngine;

public abstract class OctopusAttackData : ScriptableObject
{
    [Header("Attack")]
    [SerializeField] private string attackName;

    [Min(0f)]
    [SerializeField] private float weight = 1f;

    public string AttackName => attackName;
    public float Weight => weight;

    public abstract IEnumerator Execute(
        OctopusAttackController controller
    );
}