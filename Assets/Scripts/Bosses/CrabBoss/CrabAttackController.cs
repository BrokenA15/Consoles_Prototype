using UnityEngine;

public class CrabAttackController : MonoBehaviour
{
    [SerializeField] private Animator ClawRight;
    [SerializeField] private Animator ClawLeft;
    [SerializeField] private Animator ClawPivotRight;
    [SerializeField] private Animator ClawPivotLeft;

    [Header("References")]
    [SerializeField] private CrabMovement crabMovement;
    [SerializeField] private Transform playerTransform;

    [Header("Attack Settings")]
    [Min(0f)]
    [SerializeField] private float attackCooldown = 3f;

    [Min(0f)]
    [SerializeField] private float timeOutsideRangeToAttack = 10f;

    private float attackTimer;
    private float timeOutsideRange;
    private bool hasAttackedOutsideRange;
    private bool isAttacking;

    private int pendingAnimations;
    
    void Start()
    {
        if (crabMovement == null)
        {
            crabMovement = GetComponent<CrabMovement>();
        }

        if (playerTransform == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");

            if (player != null)
            {
                playerTransform = player.transform;
            }
        }
        attackTimer = attackCooldown;
    }


    void Update()
    {
        if (PauseManager.Instance != null && PauseManager.Instance.IsPaused)
        {
            return;
        }

        if (crabMovement == null || playerTransform == null)
        {
            return;
        }

        float distanceToPlayer = Vector2.Distance(transform.position,playerTransform.position);

        bool playerInAttackRange = distanceToPlayer <= crabMovement.AttackRange;

        if (playerInAttackRange)
        {
            timeOutsideRange = 0f;
            hasAttackedOutsideRange = false;
        }
        else
        {
            timeOutsideRange += Time.deltaTime;
        }

        if (isAttacking)
            return;

        attackTimer += Time.deltaTime;
        
        if (attackTimer < attackCooldown)
            return;
        
        if (playerInAttackRange)
        {
            SelectRandomAttack();
        }
        else if (timeOutsideRange >= timeOutsideRangeToAttack && !hasAttackedOutsideRange)
        {
            SelectRandomAttack();
            hasAttackedOutsideRange = true;
        }
    }

    private void SelectRandomAttack()
    {
        if (isAttacking)
            return;

        int attackIndex = Random.Range(0, 4);

        isAttacking = true;

        switch (attackIndex)
        {
            case 0:
            {
                pendingAnimations = 2;
                ClawAttackLeft();
                break;
            }

            case 1:
            {
                pendingAnimations = 2;
                ClawAttackRight();
                break;
            }

            case 2:
            {
                pendingAnimations = 4;
                ClawCloseBoth();
                break;
            }

            case 3:
            {
                pendingAnimations = 2;
                ClawClap();
                break;
            }
               
        }

        attackTimer = 0f;
    }
    
    public void NotifyAttackAnimationFinished()
    {
        if (!isAttacking || pendingAnimations <= 0)
            return;

        pendingAnimations--;

        if (pendingAnimations <= 0)
        {
            isAttacking = false;
            attackTimer = 0f;
        }
    }

    private void ClawAttackLeft()
    {
        ClawLeft.SetTrigger("ClawLAttack");
        ClawPivotLeft.SetTrigger("CloseLAttack");
    }

    private void ClawAttackRight()
    {
        ClawRight.SetTrigger("ClawRAttack");
        ClawPivotRight.SetTrigger("CloseRAttack");

    }

    private void ClawCloseBoth()
    {
        ClawRight.SetTrigger("ClawRBothClose");
        ClawPivotRight.SetTrigger("CloseRAttack");
        ClawLeft.SetTrigger("ClawLBothClose");
        ClawPivotLeft.SetTrigger("CloseLAttack");
    }

    private void ClawClap()
    {
        ClawPivotLeft.SetTrigger("ClapLAttack");
        ClawPivotRight.SetTrigger("ClapRAttack");
    }
  
}
