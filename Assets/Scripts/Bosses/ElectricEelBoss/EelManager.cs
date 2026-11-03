using UnityEngine;
using System.Collections.Generic;

public class EelManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private EelBossHealth bossHealth;
    [SerializeField] private EelAttackController attackController;
    [SerializeField] private Animator wallClose;
    [SerializeField] private Transform playerTransform;
    [SerializeField] private List<EelMovement> eelMovements = new List<EelMovement>();
    [SerializeField] private string bossBestiaryID = "";

    [Header("Combat")]
    [Min(0.1f)]
    [SerializeField] private float combatRadius = 15f;

    [Header("Arena")]
    [SerializeField] private string openArenaParameter = "OpenArena";
    [SerializeField] private BulletPool bulletPool;

    private bool _combatStarted;
    private bool _combatFinished;
    public EelBossHealth EelBossHealth => bossHealth;

    private void Awake()
    {
        if (bulletPool != null)
        {
            bulletPool.SetEelBossHealth(
                bossHealth
            );
        }
        if (wallClose != null)
        {
            wallClose.SetBool(
                openArenaParameter,
                false
            );
        }

    }
    
    private void Start()
    {
        if (playerTransform == null)
        {
            GameObject player =
                GameObject.FindGameObjectWithTag(
                    "Player"
                );

            if (player != null)
            {
                playerTransform =
                    player.transform;
            }
        }
      
    }
    
    private void Update()
    {
        if (bossHealth == null)
            return;

        if (_combatFinished)
            return;

        if (bossHealth.CurrentState == EelBossHealth.BossState.Dead)
        {
            HandleDead();
            return;
        }

        if (!_combatStarted)
        {
            CheckCombatStart();
        }
    }
    
    private void CheckCombatStart()
    {
        if (playerTransform == null)
            return;

        float distance =
            Vector2.Distance(
                transform.position,
                playerTransform.position
            );

        if (distance > combatRadius)
            return;

        StartCombat();
    }
    
    private void StartCombat()
    {
        if (_combatStarted)
            return;

        _combatStarted = true;

        if (wallClose != null)
        {
            wallClose.SetBool(openArenaParameter, true);
        }

        bossHealth.SetState(EelBossHealth.BossState.Attacking);

        if (bulletPool != null)
        {
            bulletPool.SetEelBossHealth(bossHealth );
        }

        StartEelMovement();
        BestiaryManager.Instance?.DiscoverEntry(bossBestiaryID);

        if (attackController != null)
        {
            attackController.StartAttacking();
        }
    }
    
    private void StartEelMovement()
    {
        foreach (EelMovement eelMovement in eelMovements)
        {
            if (eelMovement == null)
                continue;

            eelMovement.StartMovement();
        }
    }
    
    private void StopEelMovement()
    {
        foreach (EelMovement eelMovement in eelMovements)
        {
            if (eelMovement == null)
                continue;

            eelMovement.StopMovement();
        }
    }
    
    private void HandleDead()
    {
        if (_combatFinished)
            return;

        _combatFinished = true;

        StopEelMovement();
        if (attackController != null)
        {
            attackController.StopAttacking();
        }
    }

    public void StopCombat()
    {
        HandleDead();
    }
}
