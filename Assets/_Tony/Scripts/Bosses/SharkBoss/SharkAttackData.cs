using UnityEngine;

public abstract class SharkAttackData : ScriptableObject
{
    [Header("Attack")]
    public string attackName;
    
    [Min(0f)]
    public float weight = 1f;
    

    public abstract SharkAttack CreateAttack(
        SharkAttackController controller
    );
}