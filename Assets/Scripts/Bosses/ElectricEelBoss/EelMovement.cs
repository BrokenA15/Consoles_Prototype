using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EelMovement : MonoBehaviour
{
    [SerializeField] private Transform head;
    [SerializeField] private BossManager bossManager;
    [SerializeField]
    private List<Transform> insidePoints = new List<Transform>();

    [SerializeField]
    private List<Transform> outsidePoints = new List<Transform>();

    [Min(0.01f)]
    [SerializeField] private float movementSpeed = 5f;
    [Min(1)]
    [SerializeField] private int maxInsidePoints = 2;
    [Min(0f)]
    [SerializeField] private float waveAmplitude = 1f;
    [Min(0.1f)]
    [SerializeField] private float waveFrequency = 2f;
    [SerializeField] private float rotationOffset = -90f;
    [Min(0.01f)]
    [SerializeField] private float rotationSpeed = 720f;
    [Min(0f)]
    [SerializeField] private float waitAtInsidePoint = 0f;
    
    private bool _movementLocked;
    private Coroutine _movementCoroutine;
    public bool IsMoving { get; private set; }
    
    private bool IsPaused => PauseManager.Instance != null && PauseManager.Instance.IsPaused;

    private void Awake()
    {
        if(bossManager == null) bossManager = GetComponent<BossManager>();
    }
    
    private void OnEnable()
    {
        if (bossManager == null) return;
        bossManager.OnCombatStateChanged += HandleCombatStateChanged;
        if (bossManager.IsCombatActive) StartMovement();
    }
    
    private void OnDisable()
    {
        if (bossManager != null) bossManager.OnCombatStateChanged -= HandleCombatStateChanged;
        StopMovement();
    }

    private void HandleCombatStateChanged(bool active)
    {
        if(active) StartMovement();
        else StopMovement();
    }
    
    private void StartMovement()
    {
        if (_movementLocked || _movementCoroutine != null)
            return;

        _movementCoroutine = StartCoroutine(MovementRoutine());
    }
    
    private void StopMovement()
    {
        if (_movementCoroutine != null) StopCoroutine(_movementCoroutine);
        _movementCoroutine = null;
        IsMoving = false;
    }
    
    public void StopMovementPermanently()
    {
        _movementLocked = true;
        StopMovement();
    }
    
    private IEnumerator MovementRoutine()
    {
        if (head == null || insidePoints.Count == 0 || outsidePoints.Count < 2)
        {
            _movementCoroutine = null;
            IsMoving = false;
            yield break;
        }
        int outsideIndex = 0;

        while (true)
        {
            int pointsToVisit = Mathf.Min(maxInsidePoints, insidePoints.Count);

            for (int i = 0; i < pointsToVisit; i++)
            {
                Transform targetPoint = insidePoints[Random.Range(0, insidePoints.Count)];
                yield return MoveToPoint(targetPoint);

                if (waitAtInsidePoint > 0f)
                {
                    yield return PauseUtility.WaitForSecondsPausable(waitAtInsidePoint);
                }
            }
            Transform exitPoint = outsidePoints[outsideIndex];
            outsideIndex++;
            
            if (outsideIndex >= outsidePoints.Count)
                outsideIndex = 0;

            yield return MoveToPoint(exitPoint);

            while (IsPaused)
                yield return null;
            
            Transform teleportPoint = outsidePoints[outsideIndex];

            head.position = teleportPoint.position;
            outsideIndex++;

            if (outsideIndex >= outsidePoints.Count)
                outsideIndex = 0;
        }
    }

    private IEnumerator MoveToPoint(Transform targetPoint)
    {
        if (targetPoint == null)
            yield break;

        Vector2 startPosition = head.position;
        Vector2 targetPosition = targetPoint.position;

        Vector2 movementDirection = targetPosition - startPosition;

        float totalDistance = movementDirection.magnitude;

        if (totalDistance < 0.001f)
            yield break;

        movementDirection.Normalize();

        Vector2 perpendicularDirection = new Vector2(-movementDirection.y, movementDirection.x);

        float traveledDistance = 0f;
        IsMoving = true;
        
        while (traveledDistance < totalDistance)
        {
            if (IsPaused)
            {
                yield return null;
                continue;
            }
            traveledDistance += movementSpeed * Time.deltaTime;

            float progress = Mathf.Clamp01(traveledDistance / totalDistance);
            Vector2 centerPosition = Vector2.Lerp(startPosition, targetPosition, progress);
            float wave = Mathf.Sin(progress * Mathf.PI * 2f * waveFrequency);

            Vector2 waveOffset = perpendicularDirection * wave * waveAmplitude;
            Vector2 newPosition = centerPosition + waveOffset;
            Vector2 previousPosition = head.position;

            head.position = newPosition;

            Vector2 direction = newPosition - previousPosition;

            if (direction.sqrMagnitude > 0.001f)
            {
                float targetAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

                targetAngle += rotationOffset;

                Quaternion targetRotation = Quaternion.Euler(0f, 0f, targetAngle);

                head.rotation = Quaternion.RotateTowards(head.rotation, 
                        targetRotation, rotationSpeed * Time.deltaTime);
            }
            yield return null;
        }
        while (IsPaused)
            yield return null;
   
        head.position = targetPosition;
        IsMoving = false;
    }

    public Transform GetHead()
    {
        return head;
    }
}