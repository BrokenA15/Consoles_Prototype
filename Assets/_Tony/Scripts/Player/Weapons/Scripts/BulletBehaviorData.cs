using UnityEngine;

[System.Serializable]
public class BulletBehaviorData 
{
    public enum BehaviorType
    {
        None,
        Rotate,
        DestroyBossBullets,
        Wave
    }

    public BehaviorType behaviorType;

    [Header("Rotate")]
    public float rotationSpeed = 180f;

    [Header("Destroy Boss Bullets")]
    public int hitsRequired = 1;

    [Header("Wave")]
    [Min(0f)]
    public float waveAmplitude = 1f;

    [Min(0f)]
    public float waveFrequency = 3f;


}
