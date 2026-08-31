using UnityEngine;

[System.Serializable]
public class BulletBehaviorData 
{
    public enum BehaviorType
    {
        None,
        Rotate,
        DestroyBossBullets
    }

    public BehaviorType behaviorType;

    public float rotationSpeed = 180f;
    public int hitsRequired = 1;
    
    
}
