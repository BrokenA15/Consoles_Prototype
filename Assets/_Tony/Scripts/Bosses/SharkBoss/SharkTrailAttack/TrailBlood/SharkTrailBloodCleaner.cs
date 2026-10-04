using UnityEngine;

public class SharkTrailBloodCleaner : MonoBehaviour
{
    [Header("Cleaning")]
    [Min(0.01f)]
    [SerializeField] private float cleanRadius = 0.8f;

    [SerializeField] private LayerMask bloodLayer;

    private readonly Collider2D[] results =
        new Collider2D[30];

    private void Update()
    {
        if (PauseManager.Instance != null && PauseManager.Instance.IsPaused)
        {
            return;
        }
        
        int count =
            Physics2D.OverlapCircleNonAlloc(
                transform.position, cleanRadius, results, bloodLayer);

        for (int i = 0; i < count; i++)
        {
            if (results[i] == null)
                continue;

            SharkTrailBloodDrop bloodDrop = results[i].GetComponent<SharkTrailBloodDrop>();

            if (bloodDrop != null)
            {
                bloodDrop.Remove();
            }

            results[i] = null;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(
            transform.position,
            cleanRadius
        );
    }
}
