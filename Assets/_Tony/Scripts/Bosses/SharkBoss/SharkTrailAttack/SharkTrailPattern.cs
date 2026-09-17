using UnityEngine;
using System.Collections.Generic;


public class SharkTrailPattern : MonoBehaviour
{
    [Header("Pattern")]
    [SerializeField] private string patternName = "New Pattern";

    [SerializeField] private List<SharkTrailPoint> points =
        new List<SharkTrailPoint>();

    [Header("Gizmo")]
    [SerializeField] private bool showPath = true;

    [SerializeField] private float lineWidth = 0.05f;

    public string PatternName => patternName;

    public IReadOnlyList<SharkTrailPoint> Points =>
        points;

    private void OnDrawGizmos()
    {
        if (!showPath)
            return;

        if (points == null ||
            points.Count < 2)
            return;

        for (int i = 0; i < points.Count - 1; i++)
        {
            if (points[i] == null ||
                points[i + 1] == null)
            {
                continue;
            }

            Vector3 start =
                points[i].transform.position;

            Vector3 end =
                points[i + 1].transform.position;

            Gizmos.DrawLine(
                start,
                end
            );
        }
    }
}
