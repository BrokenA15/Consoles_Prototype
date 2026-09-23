using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EelMovement : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform head;

    [Header("Inside Points")]
    [SerializeField]
    private List<Transform> insidePoints =
        new List<Transform>();

    [Header("Outside Points")]
    [SerializeField]
    private List<Transform> outsidePoints =
        new List<Transform>();

    [Header("Movement")]
    [Min(0.01f)]
    [SerializeField] private float movementSpeed = 5f;

    [Min(1)]
    [SerializeField] private int maxInsidePoints = 2;

    [Min(0.01f)]
    [SerializeField] private float reachDistance = 0.1f;

    [Header("Wave")]
    [Min(0f)]
    [SerializeField] private float waveAmplitude = 1f;

    [Min(0.1f)]
    [SerializeField] private float waveFrequency = 2f;

    [Min(0.01f)]
    [SerializeField] private float waveSpeed = 5f;

    [Header("Rotation")]
    [SerializeField] private float rotationOffset = -90f;

    [Min(0.01f)]
    [SerializeField] private float rotationSpeed = 720f;

    [Header("Timing")]
    [Min(0f)]
    [SerializeField] private float waitAtInsidePoint = 0f;

    private Coroutine movementCoroutine;

    private void Start()
    {
        movementCoroutine =
            StartCoroutine(MovementRoutine());
    }

    private IEnumerator MovementRoutine()
    {
        if (head == null)
        {
            Debug.LogError(
                "EelMovement: Head reference is missing."
            );

            yield break;
        }

        if (insidePoints.Count == 0)
        {
            Debug.LogError(
                "EelMovement: No inside points configured."
            );

            yield break;
        }

        if (outsidePoints.Count < 2)
        {
            Debug.LogError(
                "EelMovement: At least 2 outside points are required."
            );

            yield break;
        }

        int outsideIndex = 0;

        while (true)
        {
            int pointsToVisit =
                Mathf.Min(
                    maxInsidePoints,
                    insidePoints.Count
                );

            for (int i = 0; i < pointsToVisit; i++)
            {
                Transform targetPoint =
                    insidePoints[
                        Random.Range(
                            0,
                            insidePoints.Count
                        )
                    ];

                yield return MoveToPoint(
                    targetPoint
                );

                if (waitAtInsidePoint > 0f)
                {
                    yield return new WaitForSeconds(
                        waitAtInsidePoint
                    );
                }
            }

            Transform exitPoint =
                outsidePoints[outsideIndex];

            outsideIndex++;

            if (outsideIndex >= outsidePoints.Count)
                outsideIndex = 0;

            yield return MoveToPoint(
                exitPoint
            );

            Transform teleportPoint =
                outsidePoints[outsideIndex];

            head.position =
                teleportPoint.position;

            outsideIndex++;

            if (outsideIndex >= outsidePoints.Count)
                outsideIndex = 0;
        }
    }

    private IEnumerator MoveToPoint(
     Transform targetPoint
 )
    {
        if (targetPoint == null)
            yield break;

        Vector2 startPosition =
            head.position;

        Vector2 targetPosition =
            targetPoint.position;

        Vector2 movementDirection =
            targetPosition - startPosition;

        float totalDistance =
            movementDirection.magnitude;

        if (totalDistance < 0.001f)
            yield break;

        movementDirection.Normalize();

        Vector2 perpendicularDirection =
            new Vector2(
                -movementDirection.y,
                movementDirection.x
            );

        float traveledDistance = 0f;

        while (traveledDistance < totalDistance)
        {
            traveledDistance +=
                movementSpeed *
                Time.deltaTime;

            float progress =
                Mathf.Clamp01(
                    traveledDistance /
                    totalDistance
                );

            Vector2 centerPosition =
                Vector2.Lerp(
                    startPosition,
                    targetPosition,
                    progress
                );

            float wave =
                Mathf.Sin(
                    progress *
                    Mathf.PI *
                    2f *
                    waveFrequency
                );

            Vector2 waveOffset =
                perpendicularDirection *
                wave *
                waveAmplitude;

            Vector2 newPosition =
                centerPosition +
                waveOffset;

            Vector2 previousPosition =
                head.position;

            head.position =
                newPosition;

            Vector2 direction =
                newPosition -
                previousPosition;

            if (direction.sqrMagnitude > 0.001f)
            {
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

                head.rotation =
                    Quaternion.RotateTowards(
                        head.rotation,
                        targetRotation,
                        rotationSpeed *
                        Time.deltaTime
                    );
            }

            yield return null;
        }

        head.position =
            targetPosition;
    }

    public Transform GetHead()
    {
        return head;
    }
}