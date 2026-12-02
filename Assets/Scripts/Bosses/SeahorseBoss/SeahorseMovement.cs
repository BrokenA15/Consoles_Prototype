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
        FinalPreparation,
        Moving,
        WaitingAtSpecialDestination
    }
    
    [SerializeField] private float movementSpeed = 4f;
    [SerializeField] private float entryMovementSpeed = 4f;

    [SerializeField] private List<Transform> movementPoints = new List<Transform>();
    [SerializeField] private float pointReachDistance = 0.3f;
    [SerializeField] private float pointWaitDuration = 1f;
    [SerializeField] private Transform centerPoint;
    [SerializeField] private Transform[] wallPoints = new Transform[4];
    [SerializeField] private float specialDestinationWaitDuration = 2f;
    [SerializeField] private Transform visualTransform;
    [SerializeField] private float shakeMagnitude = 0.12f;
    [SerializeField] private float movementShakeMagnitude = 0.04f;
    [SerializeField] private float phase1PreparationDuration = 1f;
    [SerializeField] private float phase2PreparationDuration = 0.5f;
    [SerializeField] private float finalPreparationDuration = 1f;
    [SerializeField] private BossHealth bossHealth;
    
    private Rigidbody2D _rb;

    private MovementState _currentState = MovementState.Disabled;

    private Transform _currentMovementPoint;
    private Transform _lastMovementPoint;
    private Transform _lastWallPoint;

    private Vector2 _entryTargetPosition;
    private Vector2 _movementStartPosition;
    private Vector2 _movementTargetPosition;

    private float _stateElapsed;
    private float _currentPreparationDuration;

    private float _movementElapsed;
    private float _movementDuration;

    private Vector3 _visualOriginalLocalPosition;
    private int _lastSelectedWallPointIndex = -1;
    private bool _isSpecialMovement;
    private bool _specialMovementCompleted = true;
    private bool _hasReachedSpecialDestination;
    
    public bool IsEntering => _currentState == MovementState.Entering;
    public bool IsMoving => _currentState == MovementState.Moving ||
                            _currentState == MovementState.Entering;

    public bool IsPreparing => _currentState == MovementState.PreparationShake ||
                               _currentState == MovementState.FinalPreparation;
    
    public bool HasReachedSpecialDestination => _hasReachedSpecialDestination;
    public int LastSelectedWallPointIndex => _lastSelectedWallPointIndex;
    public bool IsSpecialMovementActive => _isSpecialMovement;
    public bool IsSpecialMovementComplete => _specialMovementCompleted;

    private bool IsPaused => PauseManager.Instance != null && PauseManager.Instance.IsPaused;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        bossHealth = GetComponentInParent<BossHealth>();
        _visualOriginalLocalPosition = visualTransform.localPosition;
    }

    private void OnValidate()
    {
        movementSpeed = Mathf.Max(0.01f, movementSpeed);
        entryMovementSpeed = Mathf.Max(0.01f, entryMovementSpeed);
        pointReachDistance = Mathf.Max(0.01f, pointReachDistance);
        pointWaitDuration = Mathf.Max(0f, pointWaitDuration);
        movementShakeMagnitude = Mathf.Max(0f, movementShakeMagnitude);
        
        specialDestinationWaitDuration = Mathf.Max(0f, specialDestinationWaitDuration);
        phase1PreparationDuration = Mathf.Max(0f, phase1PreparationDuration);
        phase2PreparationDuration = Mathf.Max(0f, phase2PreparationDuration);
        finalPreparationDuration = Mathf.Max(0f, finalPreparationDuration);
    }
    
    private void Update()
    {
        if (IsPaused) return;
        
        switch (_currentState)
        {
            case MovementState.Moving:
                UpdateMovementShake();
                break;
            
            case MovementState.WaitingAtPoint:
                UpdatePointWaiting();
                break;
            
            case MovementState.PreparationShake:
                UpdatePreparationShake();
                break;
            
            case MovementState.FinalPreparation:
                UpdateFinalPreparation();
                break;
            
            case MovementState.WaitingAtSpecialDestination:
                UpdateSpecialDestinationWaiting();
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

    private void UpdateMovementShake()
    {
        Vector2 offset = Random.insideUnitCircle * movementShakeMagnitude;
        visualTransform.localPosition = _visualOriginalLocalPosition + new Vector3(offset.x, offset.y, 0f);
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
            case MovementState.FinalPreparation:  
            case MovementState.WaitingAtSpecialDestination:
                _rb.linearVelocity = Vector2.zero;
                break;
        }
    }

    public void StartEntryMovement(Transform target)
    {
        if (target == null)
            return;

        _entryTargetPosition = target.position;
        _isSpecialMovement = false;
        _specialMovementCompleted = true;
        _currentMovementPoint = null;
        if (_rb != null) _rb.linearVelocity = Vector2.zero;
        RestoreVisualPosition();
        _currentState = MovementState.Entering;
    }
    
    private void BeginNextPointCycle()
    {
        _isSpecialMovement = false;
        _specialMovementCompleted = true;
        _hasReachedSpecialDestination = false;
        ChooseMovementPoint();
        if (_currentMovementPoint == null)
        {
            StopMovement();
            return;
        }

        _stateElapsed = 0f;
        _currentState = MovementState.WaitingAtPoint;
        if (pointWaitDuration <= 0f) BeginPreparationShake();
    }
    
    private void ChooseMovementPoint()
    {
        _currentMovementPoint = null;
        if (movementPoints == null || movementPoints.Count == 0) return;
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
                if(point == null || point == _lastMovementPoint) continue;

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

    public bool MoveToCenter()
    {
        return MoveToPoint(centerPoint);
    }
    
    public bool MoveToPoint(Transform destination)
    {
        StartSpecialMovement(destination);
        return true;
    }
    
    public bool MoveToRandomWallPoint()
    {
        Transform selectedPoint = ChooseRandomWallPoint();
        _lastWallPoint = selectedPoint;
        return MoveToPoint(selectedPoint);
    }

    private Transform ChooseRandomWallPoint()
    {
        _lastSelectedWallPointIndex = -1;
        List<int> availableIndexes = new List<int>();
        
        for (int i = 0; i < wallPoints.Length; i++)
        {
            if (wallPoints[i] != null && wallPoints[i] != _lastWallPoint) availableIndexes.Add(i);
        }
        
        if (availableIndexes.Count == 0)
        {
            for (int i = 0; i < wallPoints.Length; i++)
            {
                if (wallPoints[i] != null) availableIndexes.Add(i);
            }
        }
        
        if (availableIndexes.Count == 0) return null;
        int randomPosition = Random.Range(0, availableIndexes.Count);
        _lastSelectedWallPointIndex = availableIndexes[randomPosition];
        return wallPoints[_lastSelectedWallPointIndex];
    }

    private int CountValidWallPoints()
    {
        int count = 0;
        foreach (Transform point in wallPoints)
        {
            if (point != null) count++;
        }
        return count;
    }

    private void StartSpecialMovement(Transform destination)
    {
        _rb.linearVelocity = Vector2.zero;
        _currentMovementPoint = destination;
        _isSpecialMovement = true;
        _specialMovementCompleted = false;
        _hasReachedSpecialDestination = false;
        _stateElapsed = 0f;
        _currentState = MovementState.WaitingAtPoint;
        
        RestoreVisualPosition();
        if(pointWaitDuration <= 0f) BeginPreparationShake();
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
            if (_isSpecialMovement)
            {
                StopMovement();
                return;
            }
            
            BeginNextPointCycle();
            return;
        }
        _stateElapsed = 0f;
        _currentPreparationDuration = phase1PreparationDuration;

        if (bossHealth.CurrentPhase == BossHealth.BossPhase.Phase2)
            _currentPreparationDuration = phase2PreparationDuration;

        if (visualTransform != null) _visualOriginalLocalPosition = visualTransform.localPosition;
        _currentState = MovementState.PreparationShake;

        if (_currentPreparationDuration <= 0f) BeginFinalPreparation();
    }

    private void UpdatePreparationShake()
    {
        UpdateVisualShake();
        _stateElapsed += Time.deltaTime;
        
        if(_stateElapsed >= _currentPreparationDuration) BeginFinalPreparation();
    }

    private void BeginFinalPreparation()
    {
        if (_currentMovementPoint == null)
        {
            RestoreVisualPosition();
            if(_isSpecialMovement) StopMovement();
            else BeginPreparationShake();
            return;
        }
        _stateElapsed = 0f;
        _currentState = MovementState.FinalPreparation;
        if (finalPreparationDuration <= 0f) BeginPointMovement();
    }

    private void UpdateFinalPreparation()
    {
        UpdateVisualShake();
        _stateElapsed += Time.deltaTime;
        if(_stateElapsed >= finalPreparationDuration) BeginPointMovement();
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
            if (_isSpecialMovement) StopMovement();
            else BeginNextPointCycle();
            return;
        }
        RestoreVisualPosition();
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
            if (_isSpecialMovement) StopMovement();
            else BeginNextPointCycle();
            return;
        }
        _movementElapsed += Time.fixedDeltaTime;
        float progress = Mathf.Clamp01(_movementElapsed / _movementDuration);

        float easedProgress = Mathf.SmoothStep(0f,1f, progress);
        Vector2 newPosition = Vector2.Lerp(_movementStartPosition, _movementTargetPosition, easedProgress);
        _rb.MovePosition(newPosition);

        if (progress >= 1f)
        {
            _rb.MovePosition(_movementTargetPosition);
            CompletePointMovement();
        }
    }

    private void CompletePointMovement()
    {
        if (_rb != null) _rb.linearVelocity = Vector2.zero;
        _currentMovementPoint = null;
        RestoreVisualPosition();
        if (_isSpecialMovement)
        {
            _hasReachedSpecialDestination = true;
            _stateElapsed = 0f;
            _currentState = MovementState.WaitingAtSpecialDestination;
            return;
        }
        BeginNextPointCycle();
    }

    private void UpdateSpecialDestinationWaiting()
    {
        _stateElapsed += Time.fixedDeltaTime;
        if (_stateElapsed < specialDestinationWaitDuration) return;
        _isSpecialMovement = false;
        _specialMovementCompleted = true;
        _stateElapsed = 0f;
        _currentState = MovementState.Disabled;
        if (_rb != null) _rb.linearVelocity = Vector2.zero;
        RestoreVisualPosition();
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
            _currentState = MovementState.Disabled;
        }
    }

    public void StopMovement()
    {
        _currentState = MovementState.Disabled;
        _currentMovementPoint = null;
        _isSpecialMovement = false;
        _specialMovementCompleted = true;
        _hasReachedSpecialDestination = false;
        _stateElapsed = 0f;
        if (_rb != null) _rb.linearVelocity = Vector2.zero;
        RestoreVisualPosition();
    }
}
