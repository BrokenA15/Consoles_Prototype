using UnityEngine;

public class JellyfishManager : BossManager
{
    [SerializeField] private BossMovement bossMovement;
    private bool _entryMovementStarted;

    protected override void OnBossManagerInitialized()
    {
        if (bossMovement == null) bossMovement = GetComponent<BossMovement>();
    }

    protected override void OnEntryStarted()
    {
        _entryMovementStarted = true;
    }
    
    protected override bool MoveBossIntoArena()
    {
        if (bossMovement == null || EntryPoint == null) return base.MoveBossIntoArena();

        if (!_entryMovementStarted)
        {
            bossMovement.StartEntryMovement(EntryPoint);
            _entryMovementStarted = true;
        }
        return !bossMovement.IsEntering;
    }
}