using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SharkTrailAttack : SharkAttack
{
    private SharkTrailAttackData data;

    public SharkTrailAttack(
        SharkAttackController controller,
        SharkTrailAttackData data
    ) : base(controller)
    {
        this.data = data;
    }

    public override IEnumerator Execute()
    {
        yield return new WaitForSeconds(
            data.PreparationTime
        );

        SharkTrailPattern pattern =
            GetRandomPattern();

        if (pattern == null)
            yield break;

        Vector2 originalPosition =
            controller.SharkTransform.position;

        Vector2 outsidePosition =
            controller.SharkMovement.GetOutsidePosition(
                Vector2.left
            );

        // ---------------------------------
        // 1. Shark exits the arena
        // ---------------------------------

        while (
            !controller.SharkMovement.HasReached(
                outsidePosition
            )
        )
        {
            controller.SharkMovement.MoveTo(
                outsidePosition,
                data.SharkExitSpeed
            );

            yield return new WaitForFixedUpdate();
        }

        controller.SharkMovement.SetPosition(
            outsidePosition
        );

        controller.SharkMovement.SetSharkVisible(
            false
        );

        // ---------------------------------
        // 2. Validate pattern
        // ---------------------------------

        IReadOnlyList<SharkTrailPoint> points =
            pattern.Points;

        if (points == null ||
            points.Count == 0 ||
            points[0] == null)
        {
            Debug.LogWarning(
                "SharkTrailAttack: Pattern has no valid starting point."
            );

            yield break;
        }

        Vector2 startPosition =
            points[0].transform.position;

        // ---------------------------------
        // 3. Spawn bait
        // ---------------------------------

        if (data.BaitPrefab == null)
        {
            Debug.LogWarning(
                "SharkTrailAttack: Bait Prefab is missing."
            );

            yield break;
        }

        GameObject bait =
            Object.Instantiate(
                data.BaitPrefab,
                startPosition,
                Quaternion.identity
            );

        SharkTrailBlood blood =
            bait.GetComponent<SharkTrailBlood>();

        if (blood != null)
        {
            blood.SetBloodPool(
                controller.SharkTrailBloodPool
            );
        }
        
        SharkTrailFollower follower =
            bait.GetComponent<SharkTrailFollower>();

        if (follower == null)
        {
            Debug.LogWarning(
                "SharkTrailAttack: Bait prefab needs a SharkTrailFollower."
            );

            Object.Destroy(bait);
            yield break;
        }

        // ---------------------------------
        // 4. Bait follows the route
        // ---------------------------------

        yield return follower.FollowPatternAndWait(
            pattern,
            data.BaitSpeed
        );

        // ---------------------------------
        // 5. Remove bait
        // ---------------------------------

        Object.Destroy(bait);

        // ---------------------------------
        // 6. Shark appears at route start
        // ---------------------------------

        controller.SharkMovement.SetPosition(
            startPosition
        );

        controller.SharkMovement.SetSharkVisible(
            true
        );

        yield return null;

        // ---------------------------------
        // 7. Shark follows same route
        // ---------------------------------

        yield return FollowSharkPattern(
            pattern
        );

        // ---------------------------------
        // 8. Shark exits
        // ---------------------------------

        controller.SharkMovement.SetSharkVisible(
            false
        );

        controller.SharkMovement.SetPosition(
            outsidePosition
        );

        // ---------------------------------
        // 9. Return to original position
        // ---------------------------------

        while (
            !controller.SharkMovement.HasReached(
                originalPosition
            )
        )
        {
            controller.SharkMovement.MoveTo(
                originalPosition,
                data.SharkReturnSpeed
            );

            yield return new WaitForFixedUpdate();
        }

        controller.SharkMovement.SetPosition(
            originalPosition
        );

        controller.SharkMovement.SetSharkVisible(
            true
        );
    }

    private IEnumerator FollowSharkPattern(
        SharkTrailPattern pattern
    )
    {
        IReadOnlyList<SharkTrailPoint> points =
            pattern.Points;

        for (int i = 0; i < points.Count; i++)
        {
            if (points[i] == null)
                continue;

            Vector2 targetPosition =
                points[i].transform.position;

            while (
                !controller.SharkMovement.HasReached(
                    targetPosition,
                    data.PointTolerance
                )
            )
            {
                controller.SharkMovement.MoveTo(
                    targetPosition,
                    data.SharkTrailSpeed
                );

                yield return new WaitForFixedUpdate();
            }

            controller.SharkMovement.SetPosition(
                targetPosition
            );
        }
    }

    private SharkTrailPattern GetRandomPattern()
    {
        IReadOnlyList<SharkTrailPattern> patterns =
            controller.TrailPatterns;

        if (patterns == null ||
            patterns.Count == 0)
        {
            Debug.LogWarning(
                "SharkTrailAttack: No trail patterns assigned."
            );

            return null;
        }

        List<SharkTrailPattern> validPatterns =
            new List<SharkTrailPattern>();

        foreach (SharkTrailPattern pattern in patterns)
        {
            if (pattern != null &&
                pattern.Points != null &&
                pattern.Points.Count >= 2)
            {
                validPatterns.Add(pattern);
            }
        }

        if (validPatterns.Count == 0)
        {
            Debug.LogWarning(
                "SharkTrailAttack: No valid trail patterns found."
            );

            return null;
        }

        return validPatterns[
            Random.Range(
                0,
                validPatterns.Count
            )
        ];
    }
}