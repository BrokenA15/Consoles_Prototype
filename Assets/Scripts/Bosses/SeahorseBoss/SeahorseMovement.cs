using UnityEngine;
using System.Collections.Generic;
using Random = UnityEngine.Random;

    
public class SeahorseMovement : MonoBehaviour
{
    private enum MovementState
    {
        Disabled,
        Entering,
        WaitingAtPoint,
        PreparationShake,
        ArrowWarning,
        Moving
    }
    
    [SerializeField] private float movementSpeed = 4f;
    [SerializeField] private float entryMovementSpeed = 4f;

    [SerializeField] private List<Transform> movementPoints = new List<Transform>();
    [SerializeField] private float pointReachDistance = 0.3f;
    [SerializeField] private float pointWaitDuration = 1f;
    [SerializeField] private Transform visualTransform;
    [SerializeField] private float shakeMagnitude = 0.12f;
    [SerializeField] private float phase1PreparationDuration = 1f;
    [SerializeField] private float phase2PreparationDuration = 0.5f;
    [SerializeField] private float arrowWarningDuration = 1f;

    [SerializeField] private BossHealth bossHealth;
    [SerializeField] private GameObject nextPointArrow;
    [SerializeField] private GameObject arrowPivot;
    [SerializeField] private float arrowRotationOffset;
    
    private Rigidbody2D _rb;

    private MovementState _currentState = MovementState.Disabled;

    private Transform _currentMovementPoint;
    private Transform _lastMovementPoint;

    private Vector2 _entryTargetPosition;
    private Vector2 _movementStartPosition;
    private Vector2 _movementTargetPosition;

    private float _stateElapsed;
    private float _currentPreparationDuration;

    private float _movementElapsed;
    private float _movementDuration;

    private Vector3 _visualOriginalLocalPosition;

    private bool _arrowIsVisible;

    public bool IsEntering => _currentState == MovementState.Entering;

    public bool IsMoving => _currentState == MovementState.Moving ||
                            _currentState == MovementState.Entering;

    public bool IsPreparing => _currentState == MovementState.PreparationShake ||
                               _currentState == MovementState.ArrowWarning;

    private bool IsPaused => PauseManager.Instance != null && PauseManager.Instance.IsPaused;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        bossHealth = GetComponent<BossHealth>();
        _visualOriginalLocalPosition = visualTransform.localPosition;
        SetArrowVisible(false);
    }

    private void OnValidate()
    {
        movementSpeed = Mathf.Max(0.01f, movementSpeed);
        entryMovementSpeed = Mathf.Max(0.01f, entryMovementSpeed);
        pointReachDistance = Mathf.Max(0.01f, pointReachDistance);
        
        pointWaitDuration = Mathf.Max(0f, pointWaitDuration);
        arrowWarningDuration = Mathf.Max(0f, arrowWarningDuration);
    }
    
    private void Update()
    {
        if (IsPaused) return;
        
        switch (_currentState)
        {
            case MovementState.WaitingAtPoint:
                UpdatePointWaiting();
                break;
            
            case MovementState.PreparationShake:
                UpdatePreparationShake();
                break;
            
            case MovementState.ArrowWarning:
                UpdateArrowWarning();
                break;
            
        }
        
    }

    public void SetMovementEnabled(bool enabled)
    {
        if (!enabled)
        {
            StopMovement();
            return;
        }
       
        if(_currentState != MovementState.Disabled) return;
        
        BeginNextPointCycle();
    }
    
    private void FixedUpdate()
    {
        if (_currentState == MovementState.Disabled || _rb == null) return;

        if (IsPaused)
        {
            _rb.linearVelocity =  Vector2.zero;
            return;
        }

        switch (_currentState)
        {
            case MovementState.Entering:
                MoveToEntryPoint();
                break;
            
            case MovementState.Moving:
                UpdatePointMovement();
                break;
            
            case MovementState.WaitingAtPoint:
            case MovementState.PreparationShake:
            case MovementState.ArrowWarning:  
                _rb.linearVelocity = Vector2.zero;
                break;
        }
    }

    public void StartEntryMovement(Transform target)
    {
        if (target == null)
            return;

        _entryTargetPosition = target.position;

        _currentMovementPoint = null;
        RestoreVisualPosition();
        SetArrowVisible(false);
        _currentState = MovementState.Entering;
    }
    
    private void BeginNextPointCycle()
    {
        ChooseMovementPoint();
        if (_currentMovementPoint == null)
        {
            StopMovement();
            return;
        }

        _stateElapsed = 0f;
        SetArrowVisible(false);
        _currentState = MovementState.WaitingAtPoint;

        if (pointWaitDuration <= 0f) BeginPreparationShake();
    }
    
    private void ChooseMovementPoint()
    {
        if (movementPoints == null || movementPoints.Count == 0)
        {
            _currentMovementPoint = null;
            return;
        }

        int alternativeCount = 0;

        foreach (Transform point in movementPoints)
        {
            if (point != null && point != _lastMovementPoint) alternativeCount++;
        }

        if (alternativeCount == 0)
        {
            foreach (Transform point in movementPoints)
            {
                if (point != null)
                {
                   _currentMovementPoint = point;
                   break;
                }
            }
        }
        else
        {
            int selectedIndex = Random.Range(0, alternativeCount);

            foreach (Transform point in movementPoints)
            {
                if(point == null || point == _lastMovementPoint)
                    continue;

                if (selectedIndex == 0)
                {
                    _currentMovementPoint = point;
                    break;
                }
                selectedIndex--;
            }
        }
        _lastMovementPoint = _currentMovementPoint;
    }

    private void UpdatePointWaiting()
    {
        _stateElapsed += Time.deltaTime;

        if (_stateElapsed >= pointWaitDuration) BeginPreparationShake();
    }

    private void BeginPreparationShake()
    {
        if (_currentMovementPoint == null)
        {
            BeginNextPointCycle();
            return;
        }
        _stateElapsed = 0f;
        _currentPreparationDuration = phase1PreparationDuration;

        if (bossHealth.CurrentPhase == BossHealth.BossPhase.Phase2)
            _currentPreparationDuration = phase2PreparationDuration;

        if (visualTransform != null) _visualOriginalLocalPosition = visualTransform.localPosition;
        SetArrowVisible(false);
        
        _currentState = MovementState.PreparationShake;

        if (_currentPreparationDuration <= 0f) BeginArrowWarning();
    }

    private void UpdatePreparationShake()
    {
        UpdateVisualShake();
        _stateElapsed += Time.deltaTime;
        
        if(_stateElapsed >= _currentPreparationDuration) BeginArrowWarning();
    }

    private void BeginArrowWarning()
    {
        if (_currentMovementPoint == null)
        {
            RestoreVisualPosition();
            BeginNextPointCycle();
            return;
        }
        _stateElapsed = 0f;

        _currentState = MovementState.ArrowWarning;
        SetArrowVisible(true);
        UpdateNextPointArrow();
        
        if (arrowWarningDuration <= 0f)
            BeginPointMovement();
    }

    private void UpdateArrowWarning()
    {
        UpdateVisualShake();
        _stateElapsed += Time.deltaTime;
        
        UpdateNextPointArrow();
        if(_stateElapsed >= arrowWarningDuration) BeginPointMovement();
    }

    private void UpdateVisualShake()
    {  
        Vector2 offset = Random.insideUnitCircle * shakeMagnitude;
        visualTransform.localPosition = _visualOriginalLocalPosition + new Vector3(offset.x, offset.y, 0f);
    }
    
    private void RestoreVisualPosition()
    {
        visualTransform.localPosition = _visualOriginalLocalPosition;
    }

    private void BeginPointMovement()
    {
        if (_currentMovementPoint == null)
        {
            BeginNextPointCycle();
            return;
        }
        RestoreVisualPosition();
        SetArrowVisible(false);
        
        _movementStartPosition = _rb.position;
        _movementTargetPosition = _currentMovementPoint.position;
        
        float distance = Vector2.Distance(_movementStartPosition, _movementTargetPosition);

        if (distance <= pointReachDistance)
        {
            _rb.MovePosition(_movementTargetPosition);
            CompletePointMovement();
            return;
        }
        _movementElapsed = 0f;
        _movementDuration = distance / movementSpeed;
        _currentState = MovementState.Moving;
    }

    private void UpdatePointMovement()
    {
        if (_currentMovementPoint == null)
        {
            BeginNextPointCycle();
            return;
        }
        _movementElapsed += Time.fixedDeltaTime;
        float progress = Mathf.Clamp01(_movementElapsed / _movementDuration);

        float easedProgress = progress * progress;
        Vector2 newPosition = Vector2.Lerp(_movementStartPosition, _movementTargetPosition, easedProgress);
        
        _rb.MovePosition(newPosition);

        if (progress >= 1f)
        {
            _rb.MovePosition(_movementTargetPosition);
            CompletePointMovement();
            _currentMovementPoint = null;
        }
    }

    private void CompletePointMovement()
    {
        _currentMovementPoint = null;
        BeginNextPointCycle();
    }
    
    private void MoveToEntryPoint()
    {
        Vector2 newPosition = Vector2.MoveTowards(_rb.position,
            _entryTargetPosition, entryMovementSpeed * Time.fixedDeltaTime);

        _rb.MovePosition(newPosition);

        if (Vector2.Distance(newPosition, _entryTargetPosition) <= 0.01f)
        {
            _rb.position = _entryTargetPosition;
            RestoreVisualPosition();
            SetArrowVisible(false);
            _currentState = MovementState.Disabled;
        }
    }

    private void UpdateNextPointArrow()
    {
        if (_currentState != MovementState.ArrowWarning || 
            _currentMovementPoint == null || arrowPivot == null) return;
        
        Vector3 seahorsePosition= _rb.position;
        Vector3 targetPosition = _currentMovementPoint.position;
        Vector3 midpoint = Vector3.Lerp(seahorsePosition, targetPosition, 0.5f);
        
        midpoint.z = arrowPivot.transform.position.z;
        arrowPivot.transform.position = midpoint;
        
        Vector2 direction= targetPosition - seahorsePosition;

        if (direction.sqrMagnitude < 0.001f) return;
        
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        arrowPivot.transform.rotation = Quaternion.Euler(0f, 0f, angle + arrowRotationOffset);
    }

    private void SetArrowVisible(bool visible)
    {
        if (nextPointArrow == null)
            return;

        if (_arrowIsVisible == visible)
            return;

        _arrowIsVisible = visible;
        nextPointArrow.SetActive(visible);
    }

    public void StopMovement()
    {
        _currentState = MovementState.Disabled;
        _currentMovementPoint = null;
        if (_rb != null) _rb.linearVelocity = Vector2.zero;
        
        RestoreVisualPosition();
        SetArrowVisible(false);
    }

    private void OnDrawGizmosSelected()
    {
        foreach (Transform point in movementPoints) 
        {
            if (point == null)
                continue;
            Gizmos.DrawWireSphere(point.position, 0.3f);
        }
    }
}
