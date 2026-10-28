using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(Rigidbody2D))]
public class BossMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float movementSpeed = 4f;
    [SerializeField] private float entryMovementSpeed = 4f;

 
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

    private Rigidbody2D _rb;

    private bool _movementEnabled = false;
    private bool _isMoving = false;
    private bool _isMovingDuringAttack = false;
    private Vector2 _entryTargetPosition;
    private Transform _currentMovementPoint;
    private bool _isEntering = false;

    public bool IsEntering => _isEntering;
    public bool IsMoving => _isMoving;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    public void SetMovementEnabled(bool enabled)
    {
        _movementEnabled = enabled;

        if (!enabled)
        {
            _isMoving = false;
            _currentMovementPoint = null;
        }
        else
        {
            ChooseMovementPoint();
        }
    }

    private void FixedUpdate()
    {
        if (!_movementEnabled)
            return;

        if (PauseManager.Instance != null && PauseManager.Instance.IsPaused)
        {
            _rb.linearVelocity =  Vector2.zero;
            return;
        }
        if (_isEntering)
        {
            MoveToEntryPoint();
            return;
        }
        
        MoveBetweenPoints();
    }

    private void MoveBetweenPoints()
    {
        if (_currentMovementPoint == null)
        {
            ChooseMovementPoint();

            if (_currentMovementPoint == null)
            {
                _isMoving = false;
                return;
            }
        }

        Vector2 targetPosition = _currentMovementPoint.position;

        float distance = Vector2.Distance(
            _rb.position,
            targetPosition
        );
        
        if (distance <= pointReachDistance)
        {
            _rb.MovePosition(targetPosition);

            _isMoving = false;
            _currentMovementPoint = null;

            return;
        }

        Vector2 direction =
            (targetPosition - _rb.position).normalized;

        _isMoving = true;

        MoveWithBounds(direction);
    }

    private void ChooseMovementPoint()
    {
        if (movementPoints == null || movementPoints.Count == 0)
        {
            _currentMovementPoint = null;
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
            _currentMovementPoint = null;
            return;
        }
        
        if (validPoints.Count == 1)
        {
            _currentMovementPoint = validPoints[0];
            return;
        }
        Transform newPoint;
        do
        {
            newPoint = validPoints[Random.Range(0, validPoints.Count)];

        } while (newPoint == _currentMovementPoint);

        _currentMovementPoint = newPoint;
    }

    private void MoveToEntryPoint()
    {
        Vector2 newPosition = Vector2.MoveTowards(_rb.position,
            _entryTargetPosition, entryMovementSpeed * Time.fixedDeltaTime);

        _rb.MovePosition(newPosition);

        if (Vector2.Distance(newPosition, _entryTargetPosition) <= 0.01f)
        {
            _rb.position = _entryTargetPosition;

            _isEntering = false;
            _isMoving = false;
            _movementEnabled = false;
        }
    }
    
    private void MoveWithBounds(Vector2 direction)
    {
        Vector2 safeDirection =
            GetSafeDirection(direction);

        if (safeDirection == Vector2.zero)
        {
            _isMoving = false;
            return;
        }

        Move(safeDirection);
    }

    public void StartEntryMovement(Transform target)
    {
        if (target == null)
            return;

        _entryTargetPosition = target.position;

        _isEntering = true;
        _isMoving = true;

        _currentMovementPoint = null;
        _movementEnabled = true;
    }
    
    private Vector2 GetSafeDirection(Vector2 desiredDirection)
    {
        Vector2 position = _rb.position;

        bool nearLeft = position.x <= arenaMinBounds.x + borderMargin;

        bool nearRight = position.x >= arenaMaxBounds.x - borderMargin;

        bool nearBottom = position.y <= arenaMinBounds.y + borderMargin;

        bool nearTop = position.y >= arenaMaxBounds.y - borderMargin;

        if (nearLeft && nearBottom)
        {
            if (Mathf.Abs(desiredDirection.x) > Mathf.Abs(desiredDirection.y))
            {
                return Vector2.up;
            }

            return Vector2.right;
        }

        if (nearLeft && nearTop)
        {
            if (Mathf.Abs(desiredDirection.x) > Mathf.Abs(desiredDirection.y))
            {
                return Vector2.down;
            }

            return Vector2.right;
        }

        if (nearRight && nearBottom)
        {
            if (Mathf.Abs(desiredDirection.x) > Mathf.Abs(desiredDirection.y))
            {
                return Vector2.up;
            }

            return Vector2.left;
        }

        if (nearRight && nearTop)
        {
            if (Mathf.Abs(desiredDirection.x) > Mathf.Abs(desiredDirection.y))
            {
                return Vector2.down;
            }

            return Vector2.left;
        }

        if (nearLeft && desiredDirection.x < 0f)
        {
            return new Vector2(0f, desiredDirection.y).normalized;
        }

        if (nearRight && desiredDirection.x > 0f)
        {
            return new Vector2(0f, desiredDirection.y).normalized;
        }

        if (nearBottom && desiredDirection.y < 0f)
        {
            return new Vector2(desiredDirection.x, 0f).normalized;
        }

        if (nearTop && desiredDirection.y > 0f)
        {
            return new Vector2(desiredDirection.x, 0f).normalized;
        }

        return desiredDirection;
    }

    private void Move(Vector2 direction)
    {
        float speed = movementSpeed;

        if (_isMovingDuringAttack)
        {
            speed *= attackMovementSpeedMultiplier;
        }

        Vector2 targetPosition = _rb.position + direction * speed * Time.fixedDeltaTime;

        targetPosition = ClampToArena(targetPosition);

        _rb.MovePosition(targetPosition);
    }

    private Vector2 ClampToArena(Vector2 position)
    {
        position.x = Mathf.Clamp(position.x, arenaMinBounds.x, arenaMaxBounds.x);

        position.y = Mathf.Clamp(position.y, arenaMinBounds.y, arenaMaxBounds.y);

        return position;
    }

    public void SetMovementState(bool duringAttack)
    {
        _isMovingDuringAttack = duringAttack;
    }

    public void StopMovement()
    {
        _isEntering = false;
        _isMoving = false;
        _isMovingDuringAttack = false;
        _currentMovementPoint = null;
        _rb.linearVelocity = Vector2.zero;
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