using UnityEngine;

[System.Serializable]
public class ShootPattern
{
    public enum PatternType
    {
        Single,
        Spread,
        Circular,
        Burst
    }

    [Header("Pattern")]
    public PatternType patternType = PatternType.Single;

    [Header("General")]
    public int bulletCount = 1;

    [Header("Spread")]
    public float spread = 0f;

    [Header("Circular")]
    public float startingAngle = 0f;

    [Header("Burst")]
    public int burstCount = 1;
    public float burstDelay = 0.1f;
}
