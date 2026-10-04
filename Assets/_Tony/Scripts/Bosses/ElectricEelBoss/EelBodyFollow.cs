using System.Collections.Generic;
using UnityEngine;

public class EelBodyFollow : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform head;
    
    [SerializeField] private EelMovement eelMovement;
    
    [SerializeField]
    private List<Transform> bodyParts =
        new List<Transform>();

    [Header("Body")]
    [Min(0.01f)]
    [SerializeField] private float segmentSpacing = 0.5f;

    [Min(0.01f)]
    [SerializeField] private float recordSpacing = 0.05f;

    [Header("Rotation")]
    [SerializeField] private float rotationOffset = -90f;

    [Min(0.01f)]
    [SerializeField] private float rotationSpeed = 720f;
    
    [Header("Idle Wave")]
    [Min(0f)]
    [SerializeField] private float idleWaveAmplitude = 0.25f;

    [Min(0.1f)]
    [SerializeField] private float idleWaveFrequency = 2f;

    [Min(0f)]
    [SerializeField] private float idleWaveSpeed = 3f;
    
    private List<Vector2> positionHistory =
        new List<Vector2>();

    private void Start()
    {
        if (head == null)
        {
            return;
        }
        
        if (eelMovement == null)
        {
            return;
        }

        InitializeHistory();
    }

    private void Update()
    {
        if (head == null ||
            bodyParts.Count == 0)
        {
            return;
        }

        RecordHeadPosition();
        UpdateBodyPositions();
    }

    private void InitializeHistory()
    {
        positionHistory.Clear();

        Vector2 headPosition = head.position;

        int historySize =
            Mathf.CeilToInt(
                (segmentSpacing *
                 bodyParts.Count) /
                recordSpacing
            ) + 1;

        for (int i = 0; i < historySize; i++)
        {
            positionHistory.Add(
                headPosition
            );
        }
    }

    private void RecordHeadPosition()
    {
        Vector2 currentPosition =
            head.position;

        if (positionHistory.Count == 0)
        {
            positionHistory.Add(
                currentPosition
            );

            return;
        }

        float distance =
            Vector2.Distance(
                positionHistory[0],
                currentPosition
            );

        if (distance >= recordSpacing)
        {
            positionHistory.Insert(0, currentPosition);
        }
    }

    public Vector2 GetBodyCenter()
    {
        Vector2 totalPosition = Vector2.zero;
        int partCount = 0;

        if (head != null)
        {
            totalPosition += (Vector2)head.position;
            partCount++;
        }

        foreach (Transform bodyPart in bodyParts)
        {
            if (bodyPart == null)
                continue;

            totalPosition += (Vector2)bodyPart.position;
            partCount++;
        }

        if (partCount == 0)
            return transform.position;

        return totalPosition / partCount;
    }
    
    private void UpdateBodyPositions()
    {
        for (int i = 0; i < bodyParts.Count; i++)
        {
            Transform bodyPart =
                bodyParts[i];

            if (bodyPart == null)
                continue;

            float targetDistance = segmentSpacing * (i + 1);

            Vector2 targetPosition =
                GetPositionAtDistance(
                    targetDistance
                );

            Vector2 direction =
                GetDirectionAtDistance(
                    targetDistance
                );

            if (direction.sqrMagnitude < 0.001f)
                direction = Vector2.right;

            direction.Normalize();

            Vector2 sideDirection =
                new Vector2(
                    -direction.y,
                    direction.x
                );

            if (!eelMovement.IsMoving)
            {
                float wave =
                    Mathf.Sin(
                        i *
                        idleWaveFrequency +
                        Time.time *
                        idleWaveSpeed
                    );

                Vector2 waveOffset = sideDirection * wave * idleWaveAmplitude;

                targetPosition +=
                    waveOffset;
            }

            bodyPart.position =
                targetPosition;

            RotateBodyPart(
                bodyPart,
                direction
            );
        }
    }

    private Vector2 GetPositionAtDistance(float distance)
    {
        if (positionHistory.Count == 0)
            return head.position;

        float accumulatedDistance = 0f;

        for (int i = 0;
             i < positionHistory.Count - 1;
             i++)
        {
            Vector2 current =
                positionHistory[i];

            Vector2 next =
                positionHistory[i + 1];

            float segmentDistance =
                Vector2.Distance(
                    current,
                    next
                );

            if (accumulatedDistance +
                segmentDistance >=
                distance)
            {
                float remainingDistance =
                    distance -
                    accumulatedDistance;

                float t = 0f;

                if (segmentDistance > 0f)
                {
                    t =
                        remainingDistance /
                        segmentDistance;
                }

                return Vector2.Lerp(current, next, t);
            }

            accumulatedDistance +=
                segmentDistance;
        }

        return positionHistory[
            positionHistory.Count - 1
        ];
    }

    private Vector2 GetDirectionAtDistance(
        float distance
    )
    {
        Vector2 currentPosition =
            GetPositionAtDistance(
                distance
            );

        Vector2 frontPosition =
            GetPositionAtDistance(
                Mathf.Max(
                    0f,
                    distance - recordSpacing
                )
            );

        Vector2 direction =
            frontPosition -
            currentPosition;

        return direction;
    }

    private void RotateBodyPart(
        Transform bodyPart,
        Vector2 direction
    )
    {
        if (direction.sqrMagnitude < 0.001f)
            return;

        float targetAngle =
            Mathf.Atan2(
                direction.y,
                direction.x
            ) * Mathf.Rad2Deg;

        targetAngle +=
            rotationOffset;

        Quaternion targetRotation =
            Quaternion.Euler(
                0f,
                0f,
                targetAngle
            );

        bodyPart.rotation =
            Quaternion.RotateTowards(
                bodyPart.rotation,
                targetRotation,
                rotationSpeed *
                Time.deltaTime
            );
    }
}