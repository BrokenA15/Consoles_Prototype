using UnityEngine;
using System.Collections.Generic;

public class EelManager : BossManager
{
    [SerializeField] private List<EelMovement> eelMovements = new List<EelMovement>();
    [SerializeField] private BulletPool bulletPool;
    
    public EelBossHealth EelBossHealth => EelHealth;
    protected override bool RequiresEntryPoint => false;
    protected override void OnBossManagerInitialized()
    {
        if(bulletPool == null) bulletPool = GetComponent<BulletPool>();
        if(bulletPool != null && EelHealth != null) bulletPool.SetEelBossHealth(EelHealth);
    }
}
