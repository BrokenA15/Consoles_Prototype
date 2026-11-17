using UnityEngine;

public class BaitFishFacing : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Transform movementRoot;

    [Header("Facing")]
    [SerializeField] private bool spriteFacesRightByDefault = true;

    [SerializeField, Min(0f)]
    private float movementThreshold = 0.0001f;

    private Vector3 _previousPosition;

    private void Awake()
    {
        if (movementRoot == null)
            movementRoot = transform;

        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        _previousPosition = movementRoot.position;
    }

    private void LateUpdate()
    {
        if (movementRoot == null || spriteRenderer == null)
            return;

        Vector3 currentPosition = movementRoot.position;
        Vector3 movementDirection = currentPosition - _previousPosition;

        _previousPosition = currentPosition;

        if (Mathf.Abs(movementDirection.x) <= movementThreshold)
            return;

        bool movingRight = movementDirection.x > 0f;

        spriteRenderer.flipX = spriteFacesRightByDefault
            ? !movingRight : movingRight;
    }
}