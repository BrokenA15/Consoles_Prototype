
using System.Collections.Generic;
using UnityEngine;

public class CrabMovement : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform playerTransform;
    [SerializeField] private Transform arenaCenter;
    [SerializeField] private Transform rotationTarget;

    [Header("Arena")]
    [Min(1f)]
    [SerializeField] private float arenaWidth = 20f;
    [Min(1f)]
    [SerializeField] private float arenaHeight = 12f;
    [Min(0f)]
    [SerializeField] private float wallMargin = 1f;
    [Min(0f)]
    [SerializeField] private float cornerRadius = 2f;

    [Header("Movement")]
    [Min(0f)]
    [SerializeField] private float movementSpeed = 3f;
    [SerializeField] private float slowMovementSpeed = 0.75f;
    [Min(0f)]
    [SerializeField] private float wallDetectionDistance = 2f;
    [SerializeField] private bool movementEnabled = true;
    
    [Header("Chase Delay")]
    [SerializeField, Min(0f)] private float chaseDelay = 1f;
    [SerializeField, Min(0f)] private float centerTolerance = 0.5f;
    [Min(0f)]
    [SerializeField] private float minimumChaseDelay = 1f;
    [Min(0f)]
    [SerializeField] private float maximumChaseDelay = 4f;
    
    [Header("Attack Range")]
    [Min(0f)]
    [SerializeField] private float attackRange = 5f;

    [Header("Rotation")]
    [Min(0f)]
    [SerializeField] private float rotationSpeed = 360f;
    [SerializeField] private float rotationOffset = -90f;

    [Header("Path Precision")]
    [Range(4, 32)]
    [SerializeField] private int cornerSegments = 16;

    private readonly List<Vector2> pathPoints = new();
    private readonly List<float> cumulativeDistances = new();

    private float totalPathLength;
    private float pathDistance;
    
    private bool waitingToFollowPlayer;
    private float followDelayTimer;
    
    private bool wasPlayerInAttackRange;
    private bool waitingToResumeChase;
    private float chaseDelayTimer;
    private float currentChaseDelay;
    private bool hasCenteredPlayer;
    public bool MovementEnabled => movementEnabled;
    public float AttackRange => attackRange;

    private void Awake()
    {
        if (rotationTarget == null)
        {
            rotationTarget = transform;
        }

        BuildPath();
    }

    private void Start()
    {
        if (playerTransform == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");

            if (player != null)
            {
                playerTransform = player.transform;
            }
        }

        if (totalPathLength > 0f)
        {
            pathDistance = GetClosestPathDistance(
                transform.position
            );

            UpdatePosition();
        }
    }

    private void Update()
    {
        if (!movementEnabled)
        {
            return;
        }
    
        if (PauseManager.Instance != null && PauseManager.Instance.IsPaused)
        {
            return;
        }
    
        if (playerTransform == null || totalPathLength <= 0f)
        {
            return;
        }
    
        Vector2 playerPosition = playerTransform.position;
    
        float distanceToPlayer = Vector2.Distance(transform.position,playerPosition);
    
        bool playerInAttackRange = distanceToPlayer <= attackRange;
    
        if (playerInAttackRange)
        {
            wasPlayerInAttackRange = true;
            waitingToResumeChase = false;
            chaseDelayTimer = 0f;
    
            float targetDistance = GetCenteredTargetDistance(playerPosition);
            float distanceDifference = targetDistance - pathDistance;

            if (distanceDifference > totalPathLength * 0.5f)
            {
                distanceDifference -= totalPathLength;
            }
            else if (distanceDifference < -totalPathLength * 0.5f)
            {
                distanceDifference += totalPathLength;
            }
            
            if (Mathf.Abs(distanceDifference) <= centerTolerance)
            {
                hasCenteredPlayer = true;
                waitingToFollowPlayer = false;
                followDelayTimer = 0f;
            }
            else
            {
                if (!hasCenteredPlayer)
                {
                    MoveAlongPath(targetDistance, slowMovementSpeed);
                }
                else
                {
                    if (!waitingToFollowPlayer)
                    {
                        waitingToFollowPlayer = true;
                        followDelayTimer = 0f;
                    }

                    followDelayTimer += Time.deltaTime;

                    if (followDelayTimer >= chaseDelay)
                    {
                        MoveAlongPath(targetDistance, slowMovementSpeed);
                    }
                }
            }

            return;
        }
        waitingToFollowPlayer = false;
        followDelayTimer = 0f;
        hasCenteredPlayer = false;
    
        if (wasPlayerInAttackRange && !waitingToResumeChase)
        {
            wasPlayerInAttackRange = false;
            waitingToResumeChase = true;
    
            float minDelay = Mathf.Min(minimumChaseDelay,maximumChaseDelay);
    
            float maxDelay = Mathf.Max(minimumChaseDelay, maximumChaseDelay);
    
            currentChaseDelay = Random.Range(minDelay, maxDelay);
            chaseDelayTimer = 0f;
        }
    
        if (waitingToResumeChase)
        {
            chaseDelayTimer += Time.deltaTime;
            if (chaseDelayTimer < currentChaseDelay)
            {
                return;
            }
    
            waitingToResumeChase = false;
        }
    
        float chaseTargetDistance;
    
        if (TryGetWallTarget(playerPosition, out float wallTarget))
        {
            chaseTargetDistance = wallTarget;
        }
        else
        {
            chaseTargetDistance = GetClosestPathDistance(playerPosition);
        }
    
        MoveAlongPath(chaseTargetDistance, movementSpeed);
    }

    private void MoveAlongPath(float targetDistance, float speed)
    {
        float distanceDifference = targetDistance - pathDistance;
    
        if (distanceDifference > totalPathLength * 0.5f)
        {
            distanceDifference -= totalPathLength;
        }
        else if (distanceDifference < -totalPathLength * 0.5f)
        {
            distanceDifference += totalPathLength;
        }
    
        if (Mathf.Abs(distanceDifference) <= 0.001f)
        {
            return;
        }
    
        float direction = Mathf.Sign(distanceDifference);
    
        float movement = Mathf.Min(speed * Time.deltaTime,Mathf.Abs(distanceDifference));
    
        pathDistance = Mathf.Repeat(pathDistance + movement * direction,totalPathLength);
    
        UpdatePosition();
        UpdateRotation(direction);
    }

    private void BuildPath()
    {
        pathPoints.Clear();
        cumulativeDistances.Clear();

        float halfWidth = Mathf.Max(
            0.1f,
            (arenaWidth - wallMargin * 2f) * 0.5f
        );

        float halfHeight = Mathf.Max(
            0.1f,
            (arenaHeight - wallMargin * 2f) * 0.5f
        );

        float radius = Mathf.Clamp(
            cornerRadius,
            0f,
            Mathf.Min(halfWidth, halfHeight)
        );

        AddPoint(new Vector2(-halfWidth + radius, halfHeight));
        AddPoint(new Vector2(halfWidth - radius, halfHeight));

        AddArc(
            new Vector2(halfWidth - radius, halfHeight - radius),
            radius, 90f, 0f
        );

        AddPoint(new Vector2(halfWidth, -halfHeight + radius));

        AddArc(
            new Vector2(halfWidth - radius, -halfHeight + radius),
            radius, 0f, -90f
        );

        AddPoint(new Vector2(-halfWidth + radius, -halfHeight));

        AddArc(
            new Vector2(-halfWidth + radius, -halfHeight + radius),
            radius, -90f, -180f
        );

        AddPoint(new Vector2(-halfWidth, halfHeight - radius));

        AddArc(
            new Vector2(-halfWidth + radius, halfHeight - radius),
            radius, 180f, 90f
        );

        CalculatePathDistances();
    }

    private bool TryGetWallTarget(Vector2 playerPosition, out float targetDistance)
    {
        targetDistance = pathDistance;

        Vector2 center = arenaCenter != null ? arenaCenter.position : Vector2.zero;

        float halfWidth = Mathf.Max(0.1f, (arenaWidth - wallMargin * 2f) * 0.5f);

        float halfHeight = Mathf.Max(0.1f, (arenaHeight - wallMargin * 2f) * 0.5f);
        float radius = Mathf.Clamp(cornerRadius, 0f, Mathf.Min(halfWidth, halfHeight));

        float left = center.x - halfWidth;
        float right = center.x + halfWidth;
        float top = center.y + halfHeight;
        Vector2 targetPoint;

        if (playerPosition.y >= top - wallDetectionDistance)
        {
            targetPoint = new Vector2(Mathf.Clamp(playerPosition.x,
                    center.x - halfWidth + radius,
                    center.x + halfWidth - radius), top);
        }
        else if (playerPosition.x <= left + wallDetectionDistance)
        {
            targetPoint = new Vector2(left, Mathf.Clamp(playerPosition.y,
                    center.y - halfHeight + radius,
                    center.y + halfHeight - radius));
        }
        else if (playerPosition.x >= right - wallDetectionDistance)
        {
            targetPoint = new Vector2(right, Mathf.Clamp(playerPosition.y,
                    center.y - halfHeight + radius,
                    center.y + halfHeight - radius));
        }
        else
        {
            return false;
        }

        targetDistance = GetClosestPathDistance(targetPoint);
        return true;
    }
    
    private float GetCenteredTargetDistance(Vector2 playerPosition)
    {
        Vector2 center = arenaCenter != null
        ? arenaCenter.position : Vector2.zero;

        float halfWidth = Mathf.Max(0.1f, (arenaWidth - wallMargin * 2f) * 0.5f);
        float halfHeight = Mathf.Max(0.1f, (arenaHeight - wallMargin * 2f) * 0.5f);

        float radius = Mathf.Clamp(
        cornerRadius, 0f, Mathf.Min(halfWidth, halfHeight));

        float left = center.x - halfWidth;
        float right = center.x + halfWidth;
        float top = center.y + halfHeight;
        float bottom = center.y - halfHeight;

        Vector2 crabPosition = transform.position;

        float distanceTop = Mathf.Abs(crabPosition.y - top);
        float distanceRight = Mathf.Abs(crabPosition.x - right);
        float distanceBottom = Mathf.Abs(crabPosition.y - bottom);
        float distanceLeft = Mathf.Abs(crabPosition.x - left);

        Vector2 targetPoint;

        if (distanceTop <= distanceRight && distanceTop <= distanceBottom &&
        distanceTop <= distanceLeft)
        {
            targetPoint = new Vector2(Mathf.Clamp(playerPosition.x,
                left + radius, right - radius), top);
        }
        else if (distanceRight <= distanceBottom && distanceRight <= distanceLeft)
        {
            targetPoint = new Vector2(right, Mathf.Clamp(playerPosition.y,
                bottom + radius, top - radius));
        }
        else if (distanceBottom <= distanceLeft)
        {
            targetPoint = new Vector2(Mathf.Clamp(playerPosition.x,
                left + radius, right - radius), bottom);
        }
        else
        {
            targetPoint = new Vector2(left, Mathf.Clamp(playerPosition.y,
                bottom + radius, top - radius)); 
        }

        return GetClosestPathDistance(targetPoint);
    }
    
    private void AddPoint(Vector2 point)
    {
        if (pathPoints.Count > 0 &&
            Vector2.Distance(pathPoints[^1], point) < 0.001f)
        {
            return;
        }

        pathPoints.Add(point);
    }

    private void AddArc(
        Vector2 center,
        float radius,
        float startAngle,
        float endAngle
    )
    {
        for (int i = 1; i <= cornerSegments; i++)
        {
            float t = (float)i / cornerSegments;
            float angle = Mathf.Lerp(startAngle, endAngle, t)
                * Mathf.Deg2Rad;

            Vector2 point = center + new Vector2(
                Mathf.Cos(angle),
                Mathf.Sin(angle)
            ) * radius;

            AddPoint(point);
        }
    }

    private void CalculatePathDistances()
    {
        cumulativeDistances.Clear();
        cumulativeDistances.Add(0f);
        totalPathLength = 0f;

        for (int i = 0; i < pathPoints.Count; i++)
        {
            Vector2 a = pathPoints[i];
            Vector2 b = pathPoints[(i + 1) % pathPoints.Count];

            totalPathLength += Vector2.Distance(a, b);
            cumulativeDistances.Add(totalPathLength);
        }
    }

    private Vector2 GetWorldPathPoint(Vector2 localPoint)
    {
        Vector3 center = arenaCenter != null
            ? arenaCenter.position
            : Vector3.zero;

        return new Vector2(
            center.x + localPoint.x,
            center.y + localPoint.y
        );
    }

    private float GetClosestPathDistance(Vector3 worldPosition)
    {
        float closestDistance = 0f;
        float shortestDistanceSquared = float.MaxValue;

        Vector2 queryPosition = worldPosition;

        for (int i = 0; i < pathPoints.Count; i++)
        {
            Vector2 a = GetWorldPathPoint(pathPoints[i]);
            Vector2 b = GetWorldPathPoint(
                pathPoints[(i + 1) % pathPoints.Count]
            );

            Vector2 closestPoint = GetClosestPointOnSegment(
                queryPosition, a, b
            );

            float distanceSquared =
                (queryPosition - closestPoint).sqrMagnitude;

            if (distanceSquared < shortestDistanceSquared)
            {
                shortestDistanceSquared = distanceSquared;

                float segmentLength = Vector2.Distance(a, b);
                float segmentProgress = segmentLength > 0f
                    ? Vector2.Distance(a, closestPoint) / segmentLength
                    : 0f;

                closestDistance = cumulativeDistances[i]
                    + segmentLength * segmentProgress;
            }
        }

        return Mathf.Repeat(closestDistance, totalPathLength);
    }

    private Vector2 GetClosestPointOnSegment(
        Vector2 point,
        Vector2 a,
        Vector2 b
    )
    {
        Vector2 segment = b - a;

        float lengthSquared = segment.sqrMagnitude;

        if (lengthSquared <= 0.0001f)
        {
            return a;
        }

        float t = Mathf.Clamp01(
            Vector2.Dot(point - a, segment) / lengthSquared
        );

        return a + segment * t;
    }

    private void UpdatePosition()
    {
        if (pathPoints.Count < 2)
        {
            return;
        }

        int segmentIndex = 0;

        for (int i = 0; i < pathPoints.Count; i++)
        {
            if (pathDistance <= cumulativeDistances[i + 1])
            {
                segmentIndex = i;
                break;
            }
        }

        Vector2 a = GetWorldPathPoint(pathPoints[segmentIndex]);

        Vector2 b = GetWorldPathPoint(
            pathPoints[(segmentIndex + 1) % pathPoints.Count]
        );

        float segmentLength =
            cumulativeDistances[segmentIndex + 1]
            - cumulativeDistances[segmentIndex];

        float progress = segmentLength > 0f
            ? (pathDistance - cumulativeDistances[segmentIndex])
                / segmentLength
            : 0f;

        Vector2 position = Vector2.Lerp(a, b, progress);

        transform.position = new Vector3(
            position.x,
            position.y,
            transform.position.z
        );
    }

    private void UpdateRotation(float direction)
    {
        if (pathPoints.Count < 2 || rotationTarget == null)
        {
            return;
        }

        int segmentIndex = 0;

        for (int i = 0; i < pathPoints.Count; i++)
        {
            if (pathDistance <= cumulativeDistances[i + 1])
            {
                segmentIndex = i;
                break;
            }
        }

        Vector2 tangent = GetWorldPathPoint(
            pathPoints[(segmentIndex + 1) % pathPoints.Count]
        ) - GetWorldPathPoint(pathPoints[segmentIndex]);
        
        if (tangent.sqrMagnitude <= 0.0001f)
        {
            return;
        }

        float targetAngle = Mathf.Atan2(tangent.y, tangent.x)
            * Mathf.Rad2Deg + rotationOffset;

        float angle = Mathf.MoveTowardsAngle(rotationTarget.eulerAngles.z, 
            targetAngle, rotationSpeed * Time.deltaTime);
        rotationTarget.rotation = Quaternion.Euler(0f, 0f, angle);
    }
    
    public void SetMovementEnabled(bool enabled)
    {
        movementEnabled = enabled;
    }

    public void SetAttackRange(float range)
    {
        attackRange = Mathf.Max(0f, range);
    }

    private void OnValidate()
    {
        cornerSegments = Mathf.Clamp(cornerSegments, 4, 32);
        if (Application.isPlaying)
        {
            BuildPath();
        }
    }

    private void OnDrawGizmosSelected()
    {
        float halfWidth = Mathf.Max(0.1f, (arenaWidth - wallMargin * 2f) * 0.5f);

        float halfHeight = Mathf.Max(0.1f, (arenaHeight - wallMargin * 2f) * 0.5f);

        float radius = Mathf.Clamp(cornerRadius, 0f, Mathf.Min(halfWidth, halfHeight));

        Vector3 center = arenaCenter != null ? arenaCenter.position : transform.position;
        Gizmos.color = Color.cyan;
        Vector2 previous = GetRoundedRectanglePoint(0f, halfWidth, halfHeight, radius);

        for (int i = 1; i <= 128; i++)
        {
            Vector2 current = GetRoundedRectanglePoint((float)i / 128f, halfWidth, 
                halfHeight, radius);
            Gizmos.DrawLine(center + (Vector3)previous, center + (Vector3)current);
            previous = current;
        }

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }

    private Vector2 GetRoundedRectanglePoint(
        float t, float halfWidth, float halfHeight, float radius)
    {
        float straightTop = 2f * (halfWidth - radius);
        float straightSide = 2f * (halfHeight - radius);
        float arcLength = radius * Mathf.PI * 0.5f;

        float perimeter = 2f * (straightTop + straightSide) + 4f * arcLength;

        if (perimeter <= 0f)
        {
            return Vector2.zero;
        }

        float distance = t * perimeter;
        float[] lengths =
        {
            straightTop, arcLength, straightSide, arcLength, 
            straightTop, arcLength, straightSide, arcLength 
        };

        for (int i = 0; i < lengths.Length; i++)
        {
            float length = lengths[i];
            if (distance <= length || i == lengths.Length - 1)
            {
                float progress = length > 0f ? Mathf.Clamp01(distance / length) : 0f;
                return GetPathPointForSection(i, progress, halfWidth, halfHeight, radius);
            }
            distance -= length;
        }
        return Vector2.zero;
    }

    private Vector2 GetPathPointForSection(
        int section,
        float t,
        float halfWidth,
        float halfHeight,
        float radius
    )
    {
        switch (section)
        {
            case 0:
                return Vector2.Lerp(
                    new Vector2(-halfWidth + radius, halfHeight),
                    new Vector2(halfWidth - radius, halfHeight), t
                );

            case 1:
                return GetArcPoint(
                    new Vector2(halfWidth - radius, halfHeight - radius),
                    radius, 90f, 0f, t
                );

            case 2:
                return Vector2.Lerp(
                    new Vector2(halfWidth, halfHeight - radius),
                    new Vector2(halfWidth, -halfHeight + radius), t
                );

            case 3:
                return GetArcPoint(
                    new Vector2(halfWidth - radius, -halfHeight + radius),
                    radius, 0f, -90f, t
                );

            case 4:
                return Vector2.Lerp(
                    new Vector2(halfWidth - radius, -halfHeight),
                    new Vector2(-halfWidth + radius, -halfHeight), t
                );

            case 5:
                return GetArcPoint(
                    new Vector2(-halfWidth + radius, -halfHeight + radius),
                    radius, -90f, -180f, t
                );

            case 6:
                return Vector2.Lerp(
                    new Vector2(-halfWidth, -halfHeight + radius),
                    new Vector2(-halfWidth, halfHeight - radius), t
                );

            default:
                return GetArcPoint(
                    new Vector2(-halfWidth + radius, halfHeight - radius),
                    radius, 180f, 90f, t
                );
        }
    }

    private Vector2 GetArcPoint(
        Vector2 center,
        float radius,
        float startAngle,
        float endAngle,
        float t
    )
    {
        float angle = Mathf.Lerp(startAngle, endAngle, t)
            * Mathf.Deg2Rad;

        return center + new Vector2(
            Mathf.Cos(angle),
            Mathf.Sin(angle)) * radius;
    }
}
