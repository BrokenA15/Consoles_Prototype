using UnityEngine;
[System.Serializable]
public abstract class BulletBehavior 
{
    public abstract void Initialize(Bullet bullet);
    public virtual void UpdateBehavior(Bullet bullet)
    {
    }
}
