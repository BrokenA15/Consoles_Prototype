using UnityEngine;

public class SeahorseManager : BossManager
{
    [SerializeField] private SeahorseMovement seahorseMovement;

    protected override void OnBossManagerInitialized()
    {
        if (seahorseMovement == null)
            seahorseMovement = GetComponent<SeahorseMovement>();
    }

    protected override void OnBossManagerStarted()
    {
        if (seahorseMovement == null) enabled = false;
    }

    /*
     protected override void OnEntryStarted()
    {
        seahorseMovement.StartEntryMovement(EntryPoint);
    }
    */
    
    protected override bool MoveBossIntoArena()
    {
        return !seahorseMovement.IsEntering;
    }

    protected override void OnEntryMovementCompleted()
    {
        
    }
    
    protected override void OnFightStarted()
    {
        seahorseMovement.SetMovementEnabled(true);
    }

    protected override void OnCombatFinished()
    {
        if (seahorseMovement != null) seahorseMovement.StopMovement();
    }
}
