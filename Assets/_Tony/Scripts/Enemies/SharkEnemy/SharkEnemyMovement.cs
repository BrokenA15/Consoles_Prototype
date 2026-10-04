using UnityEngine;
using Random = UnityEngine.Random;

[RequireComponent(typeof(Rigidbody2D))]
public class SharkEnemyMovement : MonoBehaviour
{
    [Header("Movement")]
    [Min(0f)]
    [SerializeField] private float movementSpeed = 3f;

    [Min(0f)]
    [SerializeField] private float waveAmplitude = 1f;

    [Min(0f)]
    [SerializeField] private float waveFrequency = 3f;

    [Header("Target")]
    [SerializeField] private Transform player;

    private Rigidbody2D rb;
    private float waveTime;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                player = playerObj.transform;
            }
        }
        
        waveTime = Random.Range(0f, Mathf.PI * 2f);
    }

    private void FixedUpdate()
    {
        if (PauseManager.Instance != null && PauseManager.Instance.IsPaused)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
            return;
        }
        
        if (player == null)
            return;
        
        Vector2 currentPosition = rb.position;
        Vector2 toPlayer = (Vector2)player.position - currentPosition;
        
        if (toPlayer.sqrMagnitude <= 0.01f)
            return;
        
        Vector2 forward = toPlayer.normalized;
        Vector2 perpendicular = new Vector2(-forward.y, forward.x);
        waveTime += Time.fixedDeltaTime * waveFrequency;
        float waveOffset = Mathf.Sin(waveTime) * waveAmplitude;

        Vector2 movementDirection = forward + perpendicular * waveOffset;
        movementDirection = movementDirection.normalized;
        Vector2 newPosition = currentPosition + movementDirection * movementSpeed * Time.fixedDeltaTime;

        rb.MovePosition(newPosition);
    }
}
