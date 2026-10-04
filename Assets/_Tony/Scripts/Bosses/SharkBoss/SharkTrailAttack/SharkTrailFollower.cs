using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class SharkTrailFollower : MonoBehaviour
{
    [Header("Movement")]
    [Min(0.01f)]
    [SerializeField] private float movementSpeed = 15f;

    [Min(0.01f)]
    [SerializeField] private float pointTolerance = 0.05f;

    private SharkTrailPattern currentPattern;

    private Coroutine movementCoroutine;

    private bool IsPaused()
    {
        return PauseManager.Instance != null && PauseManager.Instance.IsPaused;
    }
    public void FollowPattern( SharkTrailPattern pattern )
    {
        if (pattern == null)
            return;

        if (movementCoroutine != null)
        {
            StopCoroutine(movementCoroutine);
        }

        currentPattern = pattern;

        movementCoroutine =
            StartCoroutine(
                FollowPatternRoutine()
            );
    }

    private IEnumerator FollowPatternRoutine()
    {
        if (currentPattern == null)
            yield break;

        IReadOnlyList<SharkTrailPoint> points =
            currentPattern.Points;

        for (int i = 0; i < points.Count; i++)
        {
            if (points[i] == null)
                continue;

            Vector3 targetPosition =
                points[i].transform.position;

            while (
                Vector2.Distance(
                    transform.position,
                    targetPosition
                ) > pointTolerance
            )
            {
                transform.position =
                    Vector2.MoveTowards(
                        transform.position,
                        targetPosition,
                        movementSpeed *
                        Time.deltaTime
                    );

                yield return null;
            }
            if (!IsPaused())
            {
                transform.position = targetPosition;
            }
        }
        movementCoroutine = null;
    }
    
    public IEnumerator FollowPatternAndWait(SharkTrailPattern pattern, float speed)
    {
        if (pattern == null)
            yield break;

        IReadOnlyList<SharkTrailPoint> points =
            pattern.Points;

        for (int i = 0; i < points.Count; i++)
        {
            if (points[i] == null)
                continue;

            Vector3 targetPosition = points[i].transform.position;

            while (Vector2.Distance(transform.position, targetPosition) > pointTolerance)
            {
                if (!IsPaused())
                {
                    transform.position = Vector2.MoveTowards(transform.position,
                            targetPosition, speed * Time.deltaTime);
                }
                yield return null;
            }
            if (!IsPaused())
            {
                transform.position = targetPosition;
            }
        }
    }
}
