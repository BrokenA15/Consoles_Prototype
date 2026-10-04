using UnityEngine;
using System.Collections;

public abstract class EelAttackData : ScriptableObject
{
    [Header("Attack")]
    [SerializeField] private string attackName;

    [Min(0f)]
    [SerializeField] private float weight = 1f;

    public string AttackName => attackName;
    public float Weight => weight;

    public abstract IEnumerator Execute(EelAttackController controller);
}
