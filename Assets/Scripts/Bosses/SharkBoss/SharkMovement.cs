using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class SharkMovement : MonoBehaviour
{
    [SerializeField] private Vector2 arenaMinBounds = new Vector2(-10f, -5f);
    [SerializeField] private Vector2 arenaMaxBounds = new Vector2(10f, 5f);

    [SerializeField] private float outsideDistance = 3f;
    [SerializeField] private SpriteRenderer sharkRenderer;
    [SerializeField] private Collider2D sharkCollider;
    [SerializeField] private Collider2D contactHitbox;

    private Rigidbody2D _rb;
    private bool _isMovingToEntry;
    private Vector2 _entryTargetPosition;
    private float _entryMovementSpeed;
    public bool IsMovingToEntry => _isMovingToEntry;
    
    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        if(!_isMovingToEntry) return;
        if (IsPaused())
        {
            _rb.linearVelocity = Vector2.zero;
            return;
        }
        
        Vector2 newPosition = Vector2.MoveTowards(_rb.position, 
            _entryTargetPosition, _entryMovementSpeed * Time.fixedDeltaTime);

        if (Vector2.Distance(newPosition, _entryTargetPosition) <= 0.01f)
        {
            _rb.position = _entryTargetPosition;
            _rb.linearVelocity = Vector2.zero;
            _isMovingToEntry = false;
            return;
        }
        _rb.MovePosition(newPosition);
    }

    public void StartEntryMovement(Vector2 targetPosition, float speed)
    {
        _entryTargetPosition = targetPosition;
        _entryMovementSpeed = Mathf.Max(0.01f, speed);
        _isMovingToEntry = true;
        _rb.linearVelocity  = Vector2.zero;
    }
    
    private bool IsPaused()
    {
        return PauseManager.Instance != null && PauseManager.Instance.IsPaused;
    }

    public void MoveTo(Vector2 targetPosition, float speed)
    {
        if (IsPaused())
        {
            _rb.linearVelocity = Vector2.zero;
            return;
        }
        Vector2 newPosition = Vector2.MoveTowards(
            _rb.position,
            targetPosition,
            speed * Time.fixedDeltaTime
        );
        _rb.MovePosition(newPosition);
    }

    public bool HasReached(Vector2 targetPosition, float distance = 0.1f)
    {
        return Vector2.Distance(
            _rb.position,
            targetPosition
        ) <= distance;
    }

    public void SetPosition(Vector2 position)
    {
        if (IsPaused()) return;

        _isMovingToEntry = false;
        
        _rb.linearVelocity = Vector2.zero;
        _rb.position = position; 
        transform.position = position;
    }
    
    public void SetSharkVisible(bool visible)
    {
        if (sharkRenderer != null)
            sharkRenderer.enabled = visible;

        if (sharkCollider != null)
            sharkCollider.enabled = visible;
    }

    public void SetContactHitbox(bool active)
    {
        if (contactHitbox != null)
            contactHitbox.enabled = active;
    }

    public Vector2 GetOutsidePosition(Vector2 direction)
    {
        Vector2 position = _rb.position;

        if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
        {
            float x;
            if (direction.x > 0f)
                x = arenaMaxBounds.x + outsideDistance;
            else
                x = arenaMinBounds.x - outsideDistance;
            return new Vector2(x, position.y);
        }

        float y;

        if (direction.y > 0f)
            y = arenaMaxBounds.y + outsideDistance;
        else
            y = arenaMinBounds.y - outsideDistance;

        return new Vector2(position.x, y);
    }

    public Vector2 GetArenaMinBounds()
    {
        return arenaMinBounds;
    }

    public Vector2 GetArenaMaxBounds()
    {
        return arenaMaxBounds;
    }

    public float GetOutsideDistance()
    {
        return outsideDistance;
    }
    
    private void OnDrawGizmosSelected()
    {
        Vector2 arenaCenter =
            (arenaMinBounds + arenaMaxBounds) / 2f;

        Vector2 arenaSize =
            arenaMaxBounds - arenaMinBounds;

        Gizmos.color = Color.green;

        Gizmos.DrawWireCube(
            arenaCenter,
            arenaSize
        );
        
        Vector2 outsideMinBounds = new Vector2(
            arenaMinBounds.x - outsideDistance,
            arenaMinBounds.y - outsideDistance
        );

        Vector2 outsideMaxBounds = new Vector2(
            arenaMaxBounds.x + outsideDistance,
            arenaMaxBounds.y + outsideDistance
        );

        Vector2 outsideCenter =
            (outsideMinBounds + outsideMaxBounds) / 2f;

        Vector2 outsideSize =
            outsideMaxBounds - outsideMinBounds;

        Gizmos.color = Color.red;

        Gizmos.DrawWireCube(
            outsideCenter,
            outsideSize
        );
        
        Gizmos.color = Color.yellow;

        Gizmos.DrawSphere(
            arenaMinBounds,
            0.15f
        );

        Gizmos.DrawSphere(
            arenaMaxBounds,
            0.15f
        );
        
        Gizmos.color = Color.cyan;

        Gizmos.DrawSphere(
            arenaCenter,
            0.15f
        );
    }
}
