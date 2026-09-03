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
        else
        {
            Debug.LogWarning(
                "BossMovement: No GameObject with the 'Player' tag was found."
            );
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

    private void Move(Vector2 direction)
    {
        float speed = movementSpeed;

        if (isMovingDuringAttack)
        {
            speed *= attackMovementSpeedMultiplier;
        }

        rb.MovePosition(
            rb.position +
            direction * speed * Time.fixedDeltaTime
        );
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
    }
}