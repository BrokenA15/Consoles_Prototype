using UnityEngine;

[System.Serializable]
public class DestroyBossBulletsBehavior : BulletBehavior
{
    public int hitsRequired;

    public DestroyBossBulletsBehavior(int hitsRequired)
    {
        this.hitsRequired = hitsRequired;
    }

    public override void Initialize(Bullet bullet)
    {
        bullet.SetDestroyBossBullets(hitsRequired);
    }
}