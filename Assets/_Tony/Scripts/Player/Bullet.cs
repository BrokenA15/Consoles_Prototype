using UnityEngine;

public class Bullet : MonoBehaviour
{

    public enum BulletTeam
    {
        Player,
        Boss
    }
    
    [Header("Bullet")]
    [SerializeField] private BulletTeam team;
    [SerializeField] private float lifetime = 3f;

    [Header("Boss Bullet")]
    [SerializeField] private int hitsRequired = 2;
    
    [Header("Slow Down")]
    [SerializeField] private float slowDownDuration = 1f;
    [SerializeField] private float finalSpeedMultiplier = 0f;
    
       private Vector2 direction;
       private float speed;
       private float originalSpeed;
   
       private BulletPool pool;
       private float deathTime;
       private float slowDownStartTime;
       private int currentHits;

    public void SetPool(BulletPool pool)
    {
        this.pool = pool;
    }

    public void Initialize(Vector2 direction, float speed)
    {
        
        this.direction = direction.normalized;

        this.speed = speed;
        this.originalSpeed = speed;

        deathTime = Time.time + lifetime;
        slowDownStartTime = deathTime - slowDownDuration;
        currentHits = 0;
        
        gameObject.SetActive(true);
    }


    private void Update()
    {
        UpdateSpeed();

        transform.position += (Vector3)(direction * speed * Time.deltaTime);

        if (Time.time >= deathTime)
        {
            ReturnToPool();
        }
    }

    private void UpdateSpeed()
    {
        if (Time.time < slowDownStartTime)
            return;

        float elapsed = Time.time - slowDownStartTime;

        float progress = elapsed / slowDownDuration;
        progress = Mathf.Clamp01(progress);

        float targetSpeed = originalSpeed * finalSpeedMultiplier;

        speed = Mathf.Lerp(
            originalSpeed,
            targetSpeed,
            progress
        );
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
        if (team == BulletTeam.Player && collision.CompareTag("Boss") || team == BulletTeam.Player && collision.CompareTag("BossBullet"))
        {

            ReturnToPool();
        }


        if (team == BulletTeam.Boss)
        {
            if (collision.CompareTag("Player"))
            {
                ReturnToPool();
            }

            if (collision.CompareTag("PlayerBullet"))
            {
                TakeHit();
            }
        }
    }
    private void TakeHit()
    {
        currentHits++;

        if (currentHits >= hitsRequired)
        {
            ReturnToPool();
        }
    }
}
  
