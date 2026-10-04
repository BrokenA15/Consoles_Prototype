using System.Collections;
using UnityEngine;

[CreateAssetMenu(
    fileName = "EelBulletBurstAttack",
    menuName = "Eel/Attacks/Bullet Burst Attack"
)]
public class EelBulletBurstAttack : EelAttackData
{
    [Header("Phase 1")]
    [Min(1)]
    [SerializeField] private int phase1BulletCount = 8;

    [Min(0f)]
    [SerializeField] private float phase1BurstInterval = 2f;

    [Header("Phase 2")]
    [Min(1)]
    [SerializeField] private int phase2BulletCount = 12;

    [Min(0f)]
    [SerializeField] private float phase2BurstInterval = 1f;

    [Header("Bullet")]
    [Min(0f)]
    [SerializeField] private float bulletSpeed = 5f;

    [Min(0f)]
    [SerializeField] private float damage = 10f;

    public override IEnumerator Execute(EelAttackController controller)
    {
        yield break;
    }
    
    public IEnumerator ExecutePassive(EelAttackController controller)
    {
        if (controller.BulletPool == null)
        {
            yield break;
        }
        EelBodyFollow[] eels = FindObjectsByType<EelBodyFollow>(FindObjectsSortMode.None);

        if (eels.Length == 0)
        {
            yield break;
        }
        while (true)
        {
            int bulletCount;
            float burstInterval;

            GetPhaseSettings(controller, out bulletCount, out burstInterval);

            foreach (EelBodyFollow eel in eels)
            {
                if (eel == null)
                    continue;

                Vector2 origin = eel.GetBodyCenter();

                SpawnBurst(controller.BulletPool, origin, bulletCount);
            }

            yield return PauseUtility.WaitForSecondsPausable(burstInterval);
        }
    }

    private void GetPhaseSettings(EelAttackController controller, out int bulletCount, out float burstInterval)
    {
        EelBossHealth.BossPhase currentPhase = controller.BossHealth.CurrentPhase;

        if (currentPhase == EelBossHealth.BossPhase.Phase1)
        {
            bulletCount = phase1BulletCount;

            burstInterval = phase1BurstInterval;

            return;
        }
        bulletCount = phase2BulletCount;
        burstInterval = phase2BurstInterval;
    }

    private void SpawnBurst(BulletPool bulletPool, Vector2 origin, int bulletCount)
    {
        float angleStep = 360f / bulletCount;
        
        float startingAngle = Random.Range(0f, 360f);

        for (int i = 0; i < bulletCount; i++)
        {
            float angle = startingAngle + angleStep * i;

            float radians = angle * Mathf.Deg2Rad;

            Vector2 direction = new Vector2(Mathf.Cos(radians), Mathf.Sin(radians));

            Bullet bullet = bulletPool.GetBossBullet();

            if (bullet == null)
                continue;

            bullet.transform.position = origin;

            bullet.InitializeBoss(direction.normalized, bulletSpeed, damage);
        }
    }
}