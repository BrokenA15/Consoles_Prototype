using UnityEngine;

public class SharkTrailPoint : MonoBehaviour
{
    [Header("Gizmo")]
    [SerializeField] private float gizmoSize = 0.25f;

    private void OnDrawGizmos()
    {
        Gizmos.DrawSphere(
            transform.position,
            gizmoSize
        );
    }
}
