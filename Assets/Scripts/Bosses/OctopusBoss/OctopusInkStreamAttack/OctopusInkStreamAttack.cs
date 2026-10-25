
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
        {
            yield break;
        }

        int pairCount = points.Count / 2;

        for (int i = 0; i < pairCount; i++)
        {
            if (controller == null || controller.BossHealth == null)
            {
                yield break;
            }

            Transform leftPoint = points[i];
            Transform rightPoint = points[points.Count - 1 - i];

            if (leftPoint == null || rightPoint == null)
                continue;

            GameObject leftWarning = CreateVerticalBeam(warningPrefab, leftPoint.position);

            GameObject rightWarning = CreateVerticalBeam(
                warningPrefab, rightPoint.position);

            yield return PauseUtility.WaitForSecondsPausable(warningDuration);

            if (leftWarning != null)
                Destroy(leftWarning);

            if (rightWarning != null)
                Destroy(rightWarning);

            if (controller == null || controller.BossHealth == null)
            {
                yield break;
            }

            GameObject leftStream = CreateVerticalBeam(inkStreamPrefab, leftPoint.position);

            GameObject rightStream = CreateVerticalBeam(inkStreamPrefab, rightPoint.position);

            yield return PauseUtility.WaitForSecondsPausable(streamDuration);

            if (leftStream != null)
                Destroy(leftStream);

            if (rightStream != null)
                Destroy(rightStream);

            if (timeBetweenPairs > 0f &&
                i < pairCount - 1)
            {
                yield return PauseUtility.WaitForSecondsPausable(timeBetweenPairs);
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
