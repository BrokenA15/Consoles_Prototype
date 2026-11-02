using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class InkBomb : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField, Min(0f)] private float defaultSpeed = 4f;

    [Header("Lifetime")]
    [SerializeField, Min(0.1f)] private float defaultLifetime = 6f;

    [Header("Explosion")]
    [SerializeField] private Bullet[] childBullets = new Bullet[4];
    [SerializeField, Min(0f)] private float childBulletSpeed = 5f;
    [SerializeField, Min(0f)] private float childBulletDamage = 10f;

    [Header("Diagonal Directions")]
    [SerializeField] private float startingAngle = 45f;

    private Rigidbody2D _rb;
    private Vector2 _direction;
    private float _currentSpeed;
    private float _remainingLifetime;
    private float _currentDamage;
    private bool _isActive;
    private Vector3[] _childBulletOriginalScales;
    
    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();

        _rb.bodyType = RigidbodyType2D.Kinematic;
        _rb.gravityScale = 0f;

        _childBulletOriginalScales = new Vector3[childBullets.Length];

        for (int i = 0; i < childBullets.Length; i++)
        {
            if (childBullets[i] != null)
            {
                _childBulletOriginalScales[i] =
                    childBullets[i].transform.localScale;
            }
        }
        
        PrepareChildBullets();
    }

    private void OnEnable()
    {
        if (_rb == null)
            return;

        _isActive = false;
        _remainingLifetime = defaultLifetime;
        _currentSpeed = defaultSpeed;
        _currentDamage = 0f;
        _direction = Vector2.zero;

        PrepareChildBullets();
    }

    private void PrepareChildBullets()
    {
        if (childBullets == null)
            return;

        foreach (Bullet bullet in childBullets)
        {
            if (bullet == null)
                continue;

            bullet.transform.SetParent(transform, false);
            bullet.transform.localPosition = Vector3.zero;
            bullet.transform.localScale = _childBulletOriginalScales[
                System.Array.IndexOf(childBullets, bullet)];
            bullet.gameObject.SetActive(false);
        }
    }

    public void Activate(Vector2 launchDirection, float speed, float lifetime, float damage)
    {
        if (!gameObject.activeSelf)
            gameObject.SetActive(true);

        _direction = launchDirection.sqrMagnitude > 0f
            ? launchDirection.normalized : Vector2.right;

        _currentSpeed = Mathf.Max(0f, speed);
        _remainingLifetime = Mathf.Max(0.1f, lifetime);
        _currentDamage = Mathf.Max(0f, damage);

        _isActive = true;
    }

    private void FixedUpdate()
    {
        if (!_isActive || IsPaused())
            return;

        _rb.MovePosition(
            _rb.position + _direction * _currentSpeed * Time.fixedDeltaTime
        );

        _remainingLifetime -= Time.fixedDeltaTime;

        if (_remainingLifetime <= 0f)
        {
            Explode();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!_isActive || IsPaused())
            return;

        if (!CanBounceAgainst(collision.collider))
            return;

        if (collision.contactCount > 0)
        {
            Vector2 normal = collision.GetContact(0).normal;
            Bounce(normal);
        }
        else
        {
            BounceAwayFrom(collision.collider);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!_isActive || IsPaused())
            return;

        if (!CanBounceAgainst(other))
            return;

        BounceAwayFrom(other);
    }

    private bool CanBounceAgainst(Collider2D other)
    {
        return other.CompareTag("Wall")
            || other.CompareTag("BossBullet");
    }

    private void Bounce(Vector2 normal)
    {
        if (normal.sqrMagnitude <= 0.001f)
        {
            _direction = -_direction;
            return;
        }

        _direction = Vector2.Reflect(_direction, normal).normalized;
    }

    private void BounceAwayFrom(Collider2D other)
    {
        Vector2 closestPoint = other.ClosestPoint(_rb.position);
        Vector2 normal = _rb.position - closestPoint;

        if (normal.sqrMagnitude <= 0.001f)
        {
            _direction = -_direction;
            return;
        }

        Bounce(normal.normalized);
    }

    private void Explode()
    {
        if (!_isActive)
            return;

        _isActive = false;

        if (childBullets != null)
        {
            for (int i = 0; i < childBullets.Length; i++)
            {
                Bullet bullet = childBullets[i];

                if (bullet == null)
                    continue;

                float angle = startingAngle + (360f / childBullets.Length) * i;
                float radians = angle * Mathf.Deg2Rad;

                Vector2 bulletDirection = new Vector2(
                    Mathf.Cos(radians), Mathf.Sin(radians));

                bullet.transform.SetParent(null);
                bullet.transform.position = transform.position;

                bullet.InitializeBoss(bulletDirection,
                    childBulletSpeed, childBulletDamage);
            }
        }

        gameObject.SetActive(false);
    }

    private bool IsPaused()
    {
        return PauseManager.Instance != null && PauseManager.Instance.IsPaused;
    }
}
