using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(Rigidbody2D))]
public class BossMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float movementSpeed = 4f;

    [Header("Movement Points")]
    [SerializeField] private List<Transform> movementPoints = new List<Transform>();
    [SerializeField] private float pointReachDistance = 0.3f;

    [Header("Movement During Attack")]
    [SerializeField, Range(0.1f, 1f)]
    private float attackMovementSpeedMultiplier = 0.5f;

    [Header("Arena Limits")]
    [SerializeField] private Vector2 arenaMinBounds = new Vector2(-10f, -5f);
    [SerializeField] private Vector2 arenaMaxBounds = new Vector2(10f, 5f);
    [SerializeField] private float borderMargin = 0.5f;

    private Rigidbody2D rb;

    private bool movementEnabled = false;
    private bool isMoving = false;
    private bool isMovingDuringAttack = false;

    private Transform currentMovementPoint;

    public bool IsMoving => isMoving;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void SetMovementEnabled(bool enabled)
    {
        movementEnabled = enabled;

        if (!enabled)
        {
            isMoving = false;
            currentMovementPoint = null;
        }
        else
        {
            ChooseMovementPoint();
        }
    }

    private void FixedUpdate()
    {
        if (!movementEnabled)
            return;

        MoveBetweenPoints();
    }

    private void MoveBetweenPoints()
    {
        if (currentMovementPoint == null)
        {
            ChooseMovementPoint();

            if (currentMovementPoint == null)
            {
                isMoving = false;
                return;
            }
        }

        Vector2 targetPosition = currentMovementPoint.position;

        float distance = Vector2.Distance(
            rb.position,
            targetPosition
        );

        // Llegamos al punto
        if (distance <= pointReachDistance)
        {
            rb.MovePosition(targetPosition);

            isMoving = false;
            currentMovementPoint = null;

            return;
        }

        Vector2 direction =
            (targetPosition - rb.position).normalized;

        isMoving = true;

        MoveWithBounds(direction);
    }

    private void ChooseMovementPoint()
    {
        if (movementPoints == null || movementPoints.Count == 0)
        {
            currentMovementPoint = null;
            return;
        }

        List<Transform> validPoints =
            new List<Transform>();

        foreach (Transform point in movementPoints)
        {
            if (point != null)
                validPoints.Add(point);
        }

        if (validPoints.Count == 0)
        {
            currentMovementPoint = null;
            return;
        }

        // Evitar elegir el mismo punto anterior
        if (validPoints.Count == 1)
        {
            currentMovementPoint = validPoints[0];
            return;
        }

        Transform newPoint;

        do
        {
            newPoint =
                validPoints[
                    Random.Range(0, validPoints.Count)
                ];

        } while (newPoint == currentMovementPoint);

        currentMovementPoint = newPoint;
    }

    private void MoveWithBounds(Vector2 direction)
    {
        Vector2 safeDirection =
            GetSafeDirection(direction);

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

        if (nearLeft && desiredDirection.x < 0f)
        {
            return new Vector2(
                0f,
                desiredDirection.y
            ).normalized;
        }

        if (nearRight && desiredDirection.x > 0f)
        {
            return new Vector2(
                0f,
                desiredDirection.y
            ).normalized;
        }

        if (nearBottom && desiredDirection.y < 0f)
        {
            return new Vector2(
                desiredDirection.x,
                0f
            ).normalized;
        }

        if (nearTop && desiredDirection.y > 0f)
        {
            return new Vector2(
                desiredDirection.x,
                0f
            ).normalized;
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
            direction *
            speed *
            Time.fixedDeltaTime;

        targetPosition =
            ClampToArena(targetPosition);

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
        currentMovementPoint = null;
    }

    private void OnDrawGizmosSelected()
    {
        Vector2 center =
            (arenaMinBounds + arenaMaxBounds) / 2f;

        Vector2 size =
            arenaMaxBounds - arenaMinBounds;

        Gizmos.DrawWireCube(center, size);

        if (movementPoints != null)
        {
            foreach (Transform point in movementPoints)
            {
                if (point == null)
                    continue;

                Gizmos.DrawWireSphere(
                    point.position,
                    0.3f
                );
            }
        }
    }
}