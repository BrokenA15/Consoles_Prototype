using UnityEngine;

[System.Serializable]
public class RotateBulletBehavior : BulletBehavior
{
    public float rotationSpeed;

    public RotateBulletBehavior(float rotationSpeed)
    {
        this.rotationSpeed = rotationSpeed;
    }

    public override void Initialize(Bullet bullet)
    {
    }

    public override void UpdateBehavior(Bullet bullet)
    {
        bullet.Rotate(rotationSpeed);
    }
}