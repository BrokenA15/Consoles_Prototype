using UnityEngine;
using System.Collections;

public abstract class SeahorseAttackData : ScriptableObject
{
   [SerializeField] private string attackName;
   [SerializeField] private float weight = 1f;
   [SerializeField] private float cooldown = 3f;

   public string AttackName => attackName;
   public float Weight => weight;
   public float Cooldown => cooldown;

   public abstract IEnumerator Execute(SeahorseAttackController controller);
}
