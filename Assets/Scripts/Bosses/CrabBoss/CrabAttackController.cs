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

    private float _attackTimer;
    private float _timeOutsideRange;
    private bool _hasAttackedOutsideRange;
    private bool _isAttacking;

    private int _pendingAnimations;
    private int _lastAttackIndex = -1;
    private int _consecutiveAttackCount = 0;
    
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
        _attackTimer = attackCooldown;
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
            _timeOutsideRange = 0f;
            _hasAttackedOutsideRange = false;
        }
        else
        {
            _timeOutsideRange += Time.deltaTime;
        }

        if (_isAttacking)
            return;

        _attackTimer += Time.deltaTime;
        
        if (_attackTimer < attackCooldown)
            return;
        
        if (playerInAttackRange)
        {
            SelectRandomAttack();
        }
        else if (_timeOutsideRange >= timeOutsideRangeToAttack && !_hasAttackedOutsideRange)
        {
            SelectRandomAttack();
            _hasAttackedOutsideRange = true;
        }
    }

    private void SelectRandomAttack()
    {
        if (_isAttacking)
            return;

        int attackIndex = Random.Range(0, 4);
        if (attackIndex == _lastAttackIndex && _consecutiveAttackCount >= 2)
        {
            do
            {
                attackIndex = Random.Range(0, 4);
            }
            while (attackIndex == _lastAttackIndex);
        }
        
        if (attackIndex == _lastAttackIndex)
        {
            _consecutiveAttackCount++;
        }
        else
        {   
            _lastAttackIndex = attackIndex; 
            _consecutiveAttackCount = 1; 
        }
        
        _isAttacking = true;

        switch (attackIndex)
        {
            case 0:
            {
                _pendingAnimations = 2;
                ClawAttackLeft();
                break;
            }

            case 1:
            {
                _pendingAnimations = 2;
                ClawAttackRight();
                break;
            }

            case 2:
            {
                _pendingAnimations = 4;
                ClawCloseBoth();
                break;
            }

            case 3:
            {
                _pendingAnimations = 2;
                ClawClap();
                break;
            }
        }
    }
    
    public void NotifyAttackAnimationFinished()
    {
        if (!_isAttacking || _pendingAnimations <= 0)
            return;

        _pendingAnimations--;

        if (_pendingAnimations <= 0)
        {
            _isAttacking = false;
            _attackTimer = 0f;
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
