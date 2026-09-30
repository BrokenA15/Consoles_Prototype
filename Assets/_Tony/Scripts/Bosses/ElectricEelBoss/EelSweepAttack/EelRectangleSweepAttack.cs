using UnityEngine;
using System.Collections;

[CreateAssetMenu(
    fileName = "EelRectangleSweepAttack",
    menuName = "Eel/Attacks/Rectangle Sweep Attack"
)]
public class EelRectangleSweepAttack : EelAttackData
{
    [Header("Prefabs")]
    [SerializeField]
    private GameObject rectangleWarningPrefab;

    [SerializeField]
    private GameObject rectangleHitboxPrefab;

    [Header("Phase 1")]
    [Min(1)]
    [SerializeField]
    private int phase1Repetitions = 4;

    [Header("Phase 2")]
    [Min(1)]
    [SerializeField]
    private int phase2Repetitions = 6;

    [Header("Timing")]
    [Min(0f)]
    [SerializeField]
    private float warningDuration = 1f;

    [Min(0f)]
    [SerializeField]
    private float hitboxDuration = 1f;

    [Header("Rectangle")]
    [Min(0.01f)]
    [SerializeField]
    private float rectangleBaseLength = 1f;

    [Min(0.01f)]
    [SerializeField]
    private float rectangleLength = 30f;

    public override IEnumerator Execute(
        EelAttackController controller
    )
    {
        int repetitionCount =
            GetRepetitionCount(controller);

        for (int i = 0;
             i < repetitionCount;
             i++)
        {
            yield return ExecuteSweep(
                controller
            );
        }
    }

    private int GetRepetitionCount(
        EelAttackController controller
    )
    {
        BossHealth.BossPhase currentPhase =
            controller.BossHealth.CurrentPhase;

        if (currentPhase ==
            BossHealth.BossPhase.Phase1)
        {
            return phase1Repetitions;
        }

        return phase2Repetitions;
    }

    private IEnumerator ExecuteSweep(
        EelAttackController controller
    )
    {
        Transform player =
            controller.PlayerTransform;

        if (player == null)
        {
            Debug.LogWarning(
                "EelRectangleSweepAttack: Player reference is missing."
            );

            yield break;
        }

        Vector2 spawnPosition =
            player.position;

        float randomAngle =
            Random.Range(
                0f,
                360f
            );

        Quaternion rotation =
            Quaternion.Euler(
                0f,
                0f,
                randomAngle
            );

        GameObject rectangleWarning =
            Instantiate(
                rectangleWarningPrefab,
                spawnPosition,
                rotation
            );

        SetRectangleLength(
            rectangleWarning,
            rectangleLength
        );

        yield return new WaitForSeconds(
            warningDuration
        );

        if (rectangleWarning != null)
        {
            Destroy(rectangleWarning);
        }

        GameObject rectangleHitbox =
            Instantiate(
                rectangleHitboxPrefab,
                spawnPosition,
                rotation
            );

        SetRectangleLength(
            rectangleHitbox,
            rectangleLength
        );

        yield return new WaitForSeconds(
            hitboxDuration
        );

        if (rectangleHitbox != null)
        {
            Destroy(rectangleHitbox);
        }
    }
    
    private void SetRectangleLength(
        GameObject rectangle,
        float targetLength
    )
    {
        if (rectangle == null)
            return;

        Transform rectangleTransform =
            rectangle.transform;

        Vector3 currentScale =
            rectangleTransform.localScale;

        float scaleMultiplier =
            targetLength /
            rectangleBaseLength;

        rectangleTransform.localScale =
            new Vector3(
                currentScale.x *
                scaleMultiplier,
                currentScale.y,
                currentScale.z
            );
    }
}
