using UnityEngine;

public class Bullet : MonoBehaviour
{

    [Header("Bullet")]
    [SerializeField] private float lifetime = 3f;

    private Vector2 direction;
    private float speed;

    private BulletPool pool;
    private float deathTime;

    public void SetPool(BulletPool pool)
    {
        this.pool = pool;
    }

    public void Initialize(Vector2 direction, float speed)
    {
        this.direction = direction.normalized;
        this.speed = speed;

        deathTime = Time.time + lifetime;

        gameObject.SetActive(true);
    }

    private void Update()
    {
        transform.position += (Vector3)(direction * speed * Time.deltaTime);

        if (Time.time >= deathTime)
        {
            ReturnToPool();
        }
    }

    private void ReturnToPool()
    {
        if (pool != null)
        {
            pool.ReturnBullet(this);
        }
        else
        {
            gameObject.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Boss"))
        {
            ReturnToPool();
        }
    }
}
