using UnityEngine;

public class MoveObjects : MonoBehaviour
{
    [Header("Points")]
    [SerializeField] private Transform pointA;
    [SerializeField] private Transform pointB;

    [Header("Movement")]
    [SerializeField] private float speed = 2f;

    private bool movingToB = true;

    private void Update()
    {
        Transform target = movingToB ? pointB : pointA;

        transform.position = Vector2.MoveTowards(
            transform.position,
            target.position,
            speed * Time.deltaTime
        );

        // ¿Llegamos al punto?
        if (Vector2.Distance(transform.position, target.position) < 0.01f)
        {
            movingToB = !movingToB;
        }
    }
}
