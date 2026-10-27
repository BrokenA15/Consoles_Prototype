
using System.Collections;
using UnityEngine;

[CreateAssetMenu(
    fileName = "OctopusInkStreamAttack",
    menuName = "Octopus/Attacks/Ink Stream"
)]
public class OctopusInkStreamAttack : OctopusAttackData
{
    [Header("Prefabs")]
    [SerializeField] private GameObject warningPrefab;
    [SerializeField] private GameObject inkStreamPrefab;

    [Header("Timing")]
    [SerializeField, Min(0f)] private float warningDuration = 1f;
    [SerializeField, Min(0.01f)] private float streamDuration = 0.75f;
    [SerializeField, Min(0f)] private float timeBetweenPairs = 0.1f;
    [SerializeField, Min(0.1f)]
    private float totalAttackDuration = 5f;

    [Header("Arena")]
    [SerializeField, Min(0.1f)] private float arenaHeight = 12f;

    [SerializeField, Min(0.01f)] private float rectangleBaseLength = 1f;

  public override IEnumerator Execute(OctopusAttackController controller)
{
    if (controller == null ||
        warningPrefab == null ||
        inkStreamPrefab == null)
    {
        yield break;
    }

    var points = controller.InkPoints;

    if (points == null || points.Count < 2)
        yield break;

    int pairCount = points.Count / 2;
    int timingCycles = Mathf.CeilToInt(pairCount / 2f);

    float baseCycleDuration = warningDuration + streamDuration;
    float baseAttackDuration = timingCycles * baseCycleDuration;

    float timingMultiplier = baseAttackDuration > 0f
            ? totalAttackDuration / baseAttackDuration : 1f;

    float scaledWarningDuration = warningDuration * timingMultiplier;
    float scaledStreamDuration = streamDuration * timingMultiplier;

    GameObject previousLeftStream = null;
    GameObject previousRightStream = null;

    for (int i = 0; i < pairCount; i++)
    {
        if (controller == null || controller.BossHealth == null)
            yield break;

        Transform leftPoint = points[i];
        Transform rightPoint = points[points.Count - 1 - i];

        if (leftPoint == null || rightPoint == null)
            continue;

        GameObject leftWarning =
            CreateVerticalBeam(warningPrefab, leftPoint.position);

        GameObject rightWarning =
            CreateVerticalBeam(warningPrefab, rightPoint.position);

        yield return PauseUtility.WaitForSecondsPausable(scaledWarningDuration);

        if (leftWarning != null)
            Destroy(leftWarning);

        if (rightWarning != null)
            Destroy(rightWarning);

        if (controller == null || controller.BossHealth == null)
            yield break;

        GameObject leftStream = CreateVerticalBeam(inkStreamPrefab, leftPoint.position);

        GameObject rightStream = CreateVerticalBeam(inkStreamPrefab, rightPoint.position);

        if (previousLeftStream != null)
            Destroy(previousLeftStream);

        if (previousRightStream != null)
            Destroy(previousRightStream);

        previousLeftStream = leftStream;
        previousRightStream = rightStream;

        if (i < pairCount - 1)
        {
            Transform nextLeftPoint = points[i + 1];
            Transform nextRightPoint = points[points.Count - 2 - i];

            if (nextLeftPoint != null && nextRightPoint != null)
            {
                GameObject nextLeftWarning = CreateVerticalBeam(
                    warningPrefab, nextLeftPoint.position);

                GameObject nextRightWarning = CreateVerticalBeam(
                        warningPrefab, nextRightPoint.position);

                yield return PauseUtility.WaitForSecondsPausable(scaledStreamDuration);

                if (nextLeftWarning != null)
                    Destroy(nextLeftWarning);

                if (nextRightWarning != null)
                    Destroy(nextRightWarning);

                if (controller == null || controller.BossHealth == null)
                    yield break;

                GameObject nextLeftStream = CreateVerticalBeam(
                        inkStreamPrefab, nextLeftPoint.position);

                GameObject nextRightStream = CreateVerticalBeam(
                    inkStreamPrefab, nextRightPoint.position);

                if (previousLeftStream != null)
                    Destroy(previousLeftStream);

                if (previousRightStream != null)
                    Destroy(previousRightStream);

                previousLeftStream = nextLeftStream;
                previousRightStream = nextRightStream;
                i++;
            }
        }
        else
        {
            yield return PauseUtility.WaitForSecondsPausable(scaledStreamDuration);

            if (previousLeftStream != null)
                Destroy(previousLeftStream);

            if (previousRightStream != null)
                Destroy(previousRightStream);
        }
    }
}

    private GameObject CreateVerticalBeam(GameObject prefab, Vector3 startPosition)
    {
        Vector3 position = startPosition + Vector3.up * (arenaHeight * 0.5f);

        GameObject beam = Instantiate(prefab, position,
            Quaternion.Euler(0f, 0f, 90f));

        Vector3 scale = beam.transform.localScale;
        scale.x *= arenaHeight / rectangleBaseLength;
        beam.transform.localScale = scale;

        return beam;
    }
}
