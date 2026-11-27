using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(Rigidbody2D))]
public class BossMovement : MonoBehaviour
{
    [SerializeField] private float movementSpeed = 4f;
    [SerializeField] private float entryMovementSpeed = 4f;

 
    [SerializeField] private List<Transform> movementPoints = new List<Transform>();
    [SerializeField] private float pointReachDistance = 0.3f;

    [SerializeField, Range(0.1f, 1f)]
    private float attackMovementSpeedMultiplier = 0.5f;
    
    private Rigidbody2D _rb;

    private bool _movementEnabled = false;
    private bool _isMoving = false;
    private bool _isMovingDuringAttack = false;
    private Vector2 _entryTargetPosition;
    private Transform _currentMovementPoint;
    private bool _isEntering = false;
    private Transform _lastMovementPoint;
    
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
            
            _rb.linearVelocity = Vector2.zero;
            return;
        }
       
        if(!_isEntering && _currentMovementPoint == null) ChooseMovementPoint();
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
            if (_isMovingDuringAttack) ChooseMovementPoint();

            if (_currentMovementPoint == null)
            {
                _isMoving = false;
                _rb.linearVelocity = Vector2.zero;
                return;
            }
        }
        Vector2 targetPosition = _currentMovementPoint.position;

        float distance = Vector2.Distance(_rb.position, targetPosition);
        
        if (distance <= pointReachDistance)
        {
            _rb.MovePosition(targetPosition);
            _isMoving = false;
            _currentMovementPoint = null;

            return;
        }

        Vector2 direction = (targetPosition - _rb.position).normalized;
        _isMoving = true;

        Move(direction);
    }

    private void ChooseMovementPoint()
    {
        if (movementPoints == null || movementPoints.Count == 0)
        {
            _currentMovementPoint = null;
            return;
        }

        List<Transform> validPoints = new List<Transform>();

        foreach (Transform point in movementPoints)
        {
            if (point == null) continue;
            if(Vector2.Distance(_rb.position, point.position) <= pointReachDistance) continue;
            if(point == _lastMovementPoint) continue;
            validPoints.Add(point);
        }

        if (validPoints.Count == 0)
        {
            foreach (Transform point in movementPoints)
            {
                if(point != null) validPoints.Add(point);
            }
        }

        if (validPoints.Count == 0)
        {
            _currentMovementPoint = null;
            return;
        }
        _currentMovementPoint = validPoints[Random.Range(0, validPoints.Count)];
        _lastMovementPoint = _currentMovementPoint;
    }

    private void MoveToEntryPoint()
    {
        Vector2 newPosition = Vector2.MoveTowards(_rb.position,
            _entryTargetPosition, entryMovementSpeed * Time.fixedDeltaTime);
        
        if (Vector2.Distance(newPosition, _entryTargetPosition) <= 0.01f)
        {
            _rb.position = _entryTargetPosition;
            _rb.linearVelocity = Vector2.zero;

            _isEntering = false;
            _isMoving = false;
            _movementEnabled = false;
            _currentMovementPoint = null;
            
            return;
        }
        _rb.MovePosition(newPosition);
    }

    public void StartEntryMovement(Transform target)
    {
        if (target == null) return;

        _entryTargetPosition = target.position;

        _isEntering = true;
        _isMoving = true;
        _movementEnabled = true;
        
        _isMovingDuringAttack = true;
        _currentMovementPoint = null;
        _lastMovementPoint = null;
        
        _rb.linearVelocity = Vector2.zero;
    }

    private void Move(Vector2 direction)
    {
        float speed = movementSpeed;

        if (_isMovingDuringAttack)
        {
            speed *= attackMovementSpeedMultiplier;
        }

        Vector2 targetPosition = _rb.position + direction * speed * Time.fixedDeltaTime;
        
        _rb.MovePosition(targetPosition);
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
        if (movementPoints != null)
        {
            foreach (Transform point in movementPoints)
            {
                if (point == null)
                    continue;

                Gizmos.DrawWireSphere(point.position, 0.3f);
            }
        }
    }
}