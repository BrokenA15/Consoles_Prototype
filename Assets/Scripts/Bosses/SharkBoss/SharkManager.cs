using UnityEngine;
using System.Collections;

public class SharkManager : BossManager
{
    [SerializeField] private SharkMovement sharkMovement;
    [SerializeField] private Vector3 exitPosition = new Vector3(0f, 12f, 0f);

    protected override void OnBossManagerInitialized()
    {
        if(sharkMovement == null) sharkMovement = GetComponent<SharkMovement>();
        transform.position = exitPosition;
        if(sharkMovement.transform == transform) sharkMovement.SetPosition(exitPosition);
    }

    protected override void OnBossManagerStarted()
    {
        transform.position = exitPosition;
        if(sharkMovement != null && sharkMovement.transform == transform) 
            sharkMovement.SetPosition(exitPosition);
    }
    protected override void OnEntryStarted()
    {
        if(sharkMovement == null || EntryPoint == null) return;
        sharkMovement.StartEntryMovement(EntryPoint.position, EntrySpeed);
    }

    protected override bool MoveBossIntoArena()
    {
        if (sharkMovement == null) return base.MoveBossIntoArena();
            
        return !sharkMovement.IsMovingToEntry;
    }
    
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(exitPosition, 0.5f);

        if (EntryPoint != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(EntryPoint.position, 0.5f);
            Gizmos.DrawLine(exitPosition, EntryPoint.position);
        }
    }
}
