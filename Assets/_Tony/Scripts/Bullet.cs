using UnityEngine;

public class Bullet : MonoBehaviour
{

    [SerializeField] private float lifetime = 3.5f;
    private Vector2 direction;
    private float speed;

    public void Initialize(Vector2 direction, float speed)
    {
        this.direction = direction.normalized;
        this.speed = speed;

        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        transform.Translate(direction * speed * Time.deltaTime);
    }
}
