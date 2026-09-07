using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class BossMovement : MonoBehaviour
{
    [Header("Distance From Player")]
    [SerializeField] private float minPlayerDistance = 4f;
    [SerializeField] private float maxPlayerDistance = 12f;

    [Header("Movement")]
    [SerializeField] private float movementSpeed = 4f;

    [Header("Movement During Attack")]
    [SerializeField, Range(0.1f, 1f)]
    private float attackMovementSpeedMultiplier = 0.5f;

    [Header("Arena Limits")]
    [SerializeField] private Vector2 arenaMinBounds = new Vector2(-10f, -5f);
    [SerializeField] private Vector2 arenaMaxBounds = new Vector2(10f, 5f);
    [SerializeField] private float borderMargin = 0.5f;

    private Rigidbody2D rb;
    private Transform player;

    private bool movementEnabled = false;

    private bool isMoving = false;
    private bool isMovingDuringAttack = false;

    public bool IsMoving => isMoving;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
        }
    }

    public void SetMovementEnabled(bool enabled)
    {
        movementEnabled = enabled;

        if (!enabled)
            isMoving = false;
    }

    private void FixedUpdate()
    {
        if (!movementEnabled)
            return;

        if (player == null)
            return;

        UpdateMovement();
    }

   
    private void UpdateMovement()
    {
        float distanceToPlayer = Vector2.Distance(
            rb.position,
            player.position
        );

        if (distanceToPlayer < minPlayerDistance)
        {
            isMoving = true;
            MoveAwayFromPlayer();
            return;
        }

        if (distanceToPlayer > maxPlayerDistance)
        {
            isMoving = true;
            MoveTowardsPlayer();
            return;
        }

        isMoving = false;
    }

    private void MoveTowardsPlayer()
    {
        Vector2 direction =
            ((Vector2)player.position - rb.position).normalized;

        Move(direction);
    }

    private void MoveAwayFromPlayer()
    {
        Vector2 direction =
            (rb.position - (Vector2)player.position).normalized;

        Move(direction);
    }
    
    private void MoveWithBounds(Vector2 direction)
    {
        Vector2 safeDirection = GetSafeDirection(direction);

        if (safeDirection == Vector2.zero)
        {
            isMoving = false;
            return;
        }

        Move(safeDirection);
    }
    
        private Vector2 GetSafeDirection(Vector2 desiredDirection)
    {
        Vector2 position = rb.position;

        bool nearLeft =
            position.x <= arenaMinBounds.x + borderMargin;

        bool nearRight =
            position.x >= arenaMaxBounds.x - borderMargin;

        bool nearBottom =
            position.y <= arenaMinBounds.y + borderMargin;

        bool nearTop =
            position.y >= arenaMaxBounds.y - borderMargin;
        
        if (nearLeft && nearBottom)
        {
            if (Mathf.Abs(desiredDirection.x) >
                Mathf.Abs(desiredDirection.y))
            {
                return Vector2.up;
            }

            return Vector2.right;
        }

        if (nearLeft && nearTop)
        {
            if (Mathf.Abs(desiredDirection.x) >
                Mathf.Abs(desiredDirection.y))
            {
                return Vector2.down;
            }

            return Vector2.right;
        }

        if (nearRight && nearBottom)
        {
            if (Mathf.Abs(desiredDirection.x) >
                Mathf.Abs(desiredDirection.y))
            {
                return Vector2.up;
            }

            return Vector2.left;
        }
        
        if (nearRight && nearTop)
        {
            if (Mathf.Abs(desiredDirection.x) >
                Mathf.Abs(desiredDirection.y))
            {
                return Vector2.down;
            }

            return Vector2.left;
        }

        if (nearLeft)
        {
          
            if (desiredDirection.x < 0f)
            {
                return new Vector2(
                    0f,
                    desiredDirection.y
                ).normalized;
            }
        }

        if (nearRight)
        {
            if (desiredDirection.x > 0f)
            {
                return new Vector2(
                    0f,
                    desiredDirection.y
                ).normalized;
            }
        }
        
        if (nearBottom)
        {
            if (desiredDirection.y < 0f)
            {
                return new Vector2(
                    desiredDirection.x,
                    0f
                ).normalized;
            }
        }
        
        if (nearTop)
        {
            if (desiredDirection.y > 0f)
            {
                return new Vector2(
                    desiredDirection.x,
                    0f
                ).normalized;
            }
        }
        
        return desiredDirection;
    }

    private void Move(Vector2 direction)
    {
        float speed = movementSpeed;

        if (isMovingDuringAttack)
        {
            speed *= attackMovementSpeedMultiplier;
        }

        Vector2 targetPosition =
            rb.position +
            direction * speed * Time.fixedDeltaTime;

        targetPosition = ClampToArena(targetPosition);

        rb.MovePosition(targetPosition);
    }

    
    private Vector2 ClampToArena(Vector2 position)
    {
        position.x = Mathf.Clamp(
            position.x,
            arenaMinBounds.x,
            arenaMaxBounds.x
        );

        position.y = Mathf.Clamp(
            position.y,
            arenaMinBounds.y,
            arenaMaxBounds.y
        );

        return position;
    }
    
    public void SetMovementState(bool duringAttack)
    {
        isMovingDuringAttack = duringAttack;
    }

    public void StopMovement()
    {
        isMoving = false;
        isMovingDuringAttack = false;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(
            transform.position,
            minPlayerDistance
        );

        Gizmos.DrawWireSphere(
            transform.position,
            maxPlayerDistance
        );
        
        Vector2 center =
            (arenaMinBounds + arenaMaxBounds) / 2f;

        Vector2 size =
            arenaMaxBounds - arenaMinBounds;

        Gizmos.DrawWireCube(
            center,
            size
        );
    }
}