using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(Rigidbody2D))]
public class BossMovement : MonoBehaviour
{
    

    [Header("Arena Movement Points")]
    [SerializeField] private List<Transform> movementPoints;

    [Header("Movement Point Distance")]
    [SerializeField] private float minMoveDistance = 3f;
    [SerializeField] private float maxMoveDistance = 8f;

    [Header("Distance From Player")]
    [SerializeField] private float minPlayerDistance = 4f;
    [SerializeField] private float idealPlayerDistance = 7f;

    [Header("Movement")]
    [SerializeField] private float minMovementSpeed = 2f;
    [SerializeField] private float maxMovementSpeed = 4f;

    [Header("Movement During Attack")]
    [SerializeField, Range(0.1f, 1f)]
    private float attackMovementSpeedMultiplier = 0.5f;

    [Header("Avoid Repeating Positions")]
    [SerializeField] private int recentPointsToRemember = 2;

    private Rigidbody2D rb;
    private Transform player;
    private Transform targetPoint;
    private Transform previousPoint;
    private float currentMovementSpeed;

    private List<Transform> recentPoints = new List<Transform>();

    private bool isMoving = false;
    private bool isMovingDuringAttack = false;

    public bool IsMoving => isMoving;
    
    private void Awake()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
        }

        rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        if (!isMoving || targetPoint == null)
            return;

        MoveTowardsTarget();
    }

    private void MoveTowardsTarget()
    {
        Vector2 currentPosition = rb.position;
        Vector2 targetPosition = targetPoint.position;

        Vector2 direction = (targetPosition - currentPosition).normalized;

        float distance = Vector2.Distance(
            currentPosition,
            targetPosition
        );

        float movementSpeed = currentMovementSpeed;

        if (isMovingDuringAttack)
        {
            movementSpeed *= attackMovementSpeedMultiplier;
        }

        rb.MovePosition(
            currentPosition +
            direction * movementSpeed * Time.fixedDeltaTime
        );

        if (distance <= 0.1f)
        {
            rb.MovePosition(targetPosition);

            RegisterRecentPoint(targetPoint);

            previousPoint = targetPoint;
            
            isMoving = false;
            isMovingDuringAttack = false;

            Debug.Log("Boss reached: " + targetPoint.name);
        }
    }

    public void MoveToNewPosition(bool duringAttack = false)
    {
        
        if (isMoving)
        {
            return;
        }
        
        Transform newPoint = ChooseBestPoint();
        

        targetPoint = newPoint;

        isMovingDuringAttack = duringAttack;

        float distance = Vector2.Distance(
            transform.position,
            targetPoint.position
        );

        currentMovementSpeed = CalculateMovementSpeed(distance);

        isMoving = true;

        Debug.Log(
            "Boss moving to: " +
            targetPoint.name +
            " | Distance: " +
            distance +
            " | Speed: " +
            currentMovementSpeed
        );
    }
    
    private Transform ChooseBestPoint()
    {
        List<Transform> candidates = new List<Transform>();

        foreach (Transform point in movementPoints)
        {
            if (point == null)
                continue;

            if (point == targetPoint)
                continue;
            
            if (point == previousPoint)
                continue;
            
            float bossDistance = Vector2.Distance(
                transform.position,
                point.position
            );

            if (bossDistance < minMoveDistance ||
                bossDistance > maxMoveDistance)
            {
                continue;
            }

            if (recentPoints.Contains(point))
                continue;

            float playerDistance = Vector2.Distance(
                player.position,
                point.position
            );

            if (playerDistance < minPlayerDistance)
                continue;

            candidates.Add(point);
        }

        if (candidates.Count == 0)
        {
            return FindPointWithoutHistoryRestriction();
        }

       
        candidates.Sort((a, b) =>
        {
            float distanceA = Vector2.Distance(
                player.position,
                a.position
            );

            float distanceB = Vector2.Distance(
                player.position,
                b.position
            );

            float scoreA = Mathf.Abs(
                distanceA - idealPlayerDistance
            );

            float scoreB = Mathf.Abs(
                distanceB - idealPlayerDistance
            );

            return scoreA.CompareTo(scoreB);
        });

       
        int topCount = Mathf.Min(3, candidates.Count);

        return candidates[Random.Range(0, topCount)];
    }
    
    private Transform FindPointWithoutHistoryRestriction()
    {
        List<Transform> candidates = new List<Transform>();

        foreach (Transform point in movementPoints)
        {
            if (point == null)
                continue;

            if (point == targetPoint)
                continue;
            
            if (point == previousPoint)
                continue;

            float bossDistance = Vector2.Distance(
                transform.position,
                point.position
            );

            if (bossDistance < minMoveDistance ||
                bossDistance > maxMoveDistance)
            {
                continue;
            }

            float playerDistance = Vector2.Distance(
                player.position,
                point.position
            );

            if (playerDistance < minPlayerDistance)
                continue;

            candidates.Add(point);
        }

        if (candidates.Count == 0)
            return null;

        return candidates[Random.Range(0, candidates.Count)];
    }

    private float CalculateMovementSpeed(float distance)
    {
        float percentage = Mathf.InverseLerp(
            minMoveDistance,
            maxMoveDistance,
            distance
        );
        
        return Mathf.Lerp(
            maxMovementSpeed,
            minMovementSpeed,
            percentage
        );
    }
    
    private void RegisterRecentPoint(Transform point)
    {
        if (point == null)
            return;

        if (recentPoints.Contains(point))
            return;

        recentPoints.Add(point);

        while (recentPoints.Count > recentPointsToRemember)
        {
            recentPoints.RemoveAt(0);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(
            transform.position,
            minMoveDistance
        );

        Gizmos.DrawWireSphere(
            transform.position,
            maxMoveDistance
        );

        Gizmos.DrawWireSphere(
            transform.position,
            minPlayerDistance
        );
    }
}
