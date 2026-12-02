using System.Numerics;
using UnityEngine;
using Quaternion = System.Numerics.Quaternion;
using Vector2 = UnityEngine.Vector2;
using Vector3 = System.Numerics.Vector3;

public class SeahorseMinionMovement : MonoBehaviour
{
    [SerializeField] private float movementSpeed = 5f;
  
    private Rigidbody2D _rb;
    private SeahorseMinionPool _pool;
    private float _lifetime;
    private float _elapsedLifetime;
    private Vector2 _movementDirection;
    private bool _hasDirection;
    private bool _isReturning;

    private bool IsPaused => PauseManager.Instance.IsPaused;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    public void SetPool(SeahorseMinionPool pool)
    {
        _pool = pool;
    }

    public void PrepareForSpawn(UnityEngine.Vector3 position, UnityEngine.Quaternion rotation)
    {
        transform.SetPositionAndRotation(position, rotation);
        _rb.position = position;
        _rb.rotation = rotation.eulerAngles.z;
        _rb.linearVelocity = Vector2.zero;
        _elapsedLifetime = 0f;
        _lifetime = 0f;
        _rb.angularVelocity = 0f;
        _hasDirection = false;
        _isReturning = false;
    }

    public bool InitializeMovement(float lifetime)
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        Vector2 direction = (Vector2)player.transform.position - _rb.position;
        if (direction.sqrMagnitude < 0.001f) direction = transform.up;
        _movementDirection = direction.normalized;
        _lifetime = Mathf.Max(0.1f, lifetime);
        _elapsedLifetime = 0f;

        _hasDirection = true;
        _isReturning = false;
        return true;
    }

    private void Update()
    {
        if (!_hasDirection || _isReturning || IsPaused) return;
        _elapsedLifetime += Time.deltaTime;
        if (_elapsedLifetime >= _lifetime) ReturnToPool();
    }
    
    private void FixedUpdate()
    {
        if (IsPaused)
        {
            _rb.linearVelocity = Vector2.zero;
            return;
        }
        Vector2 nextPosition = _rb.position + _movementDirection * movementSpeed * Time.fixedDeltaTime;
        _rb.MovePosition(nextPosition);
    }

    public void ReturnToPool()
    {
        if (_isReturning) return;
        if (_pool != null) _pool.ReturnMinion(this);
        else gameObject.SetActive(false);
    }

    public void PrepareForPool()
    {
        _hasDirection = false;
        _isReturning = true;
        _elapsedLifetime = 0f;
        _lifetime = 0f;
        _movementDirection = Vector2.zero;
        if (_rb != null)
        {
            _rb.linearVelocity = Vector2.zero;
            _rb.angularVelocity = 0f;
        }
    }
}
