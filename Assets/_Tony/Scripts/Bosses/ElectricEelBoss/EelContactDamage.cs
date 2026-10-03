using UnityEngine;
using System.Collections.Generic;

public class EelContactDamage : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private EelBodyFollow eelBodyFollow;

    [Header("Damage")]
    [Min(0f)]
    [SerializeField] private float damage = 10f;

    [Header("Knockback")]
    [Min(0f)]
    [SerializeField] private float knockbackForce = 8f;

    [Min(0f)]
    [SerializeField] private float knockbackDuration = 0.15f;

    [Header("Hitbox")]
    [Min(0.01f)]
    [SerializeField] private float hitboxRadius = 0.5f;

    [SerializeField] private LayerMask playerLayer;

    private readonly List<GameObject> hitboxes =
        new List<GameObject>();

    private Transform head;
    private List<Transform> bodyParts;
    
    void Start()
    {
        if (eelBodyFollow == null)
        {
            eelBodyFollow = GetComponent<EelBodyFollow>();
        }

        if (eelBodyFollow == null)
        {
            return;
        }

        head = eelBodyFollow.GetHead();

        bodyParts = eelBodyFollow.GetBodyParts();

        CreateHitboxes();
    }

    private void LateUpdate()
    {
        UpdateHitboxes();
    }
    
    private void CreateHitboxes()
    {
        ClearHitboxes();
        if (head != null)
        {
            CreateHitbox("HeadContact", head);
        }

        if (bodyParts == null)
            return;

        for (int i = 0; i < bodyParts.Count; i++)
        {
            if (bodyParts[i] == null)
                continue;

            CreateHitbox("BodyContact_" + i, bodyParts[i]);
        }
    }
    
    private void CreateHitbox(string hitboxName, Transform target)
    {
        GameObject hitbox = new GameObject(hitboxName);

        hitbox.transform.SetParent(transform);

        hitbox.transform.position = target.position;

        CircleCollider2D collider = hitbox.AddComponent<CircleCollider2D>();

        collider.isTrigger = true;
        collider.radius = hitboxRadius;

        EelContactHitbox contactHitbox = hitbox.AddComponent<EelContactHitbox>();

        contactHitbox.Initialize(this);

        hitboxes.Add(hitbox);
    }
    
    private void UpdateHitboxes()
    {
        int hitboxIndex = 0;

        if (head != null && hitboxIndex < hitboxes.Count)
        {
            hitboxes[hitboxIndex].transform.position = head.position;
            hitboxIndex++;
        }

        if (bodyParts == null)
            return;

        for (int i = 0; i < bodyParts.Count; i++)
        {
            if (bodyParts[i] == null)
                continue;

            if (hitboxIndex >= hitboxes.Count)
                break;

            hitboxes[hitboxIndex].transform.position = bodyParts[i].position;
            hitboxIndex++;
        }
    }
    
    public void DealContactDamage(Collider2D other, Vector2 hitboxPosition)
    {
        if (!other.CompareTag("Player"))
            return;

        PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();

        MovimientoJugador playerMovement = other.GetComponent<MovimientoJugador>();

        if (playerHealth == null || playerMovement == null)
        {
            return;
        }

        playerHealth.TakeDamage(damage);

        Vector2 knockbackDirection = ((Vector2)other.transform.position - hitboxPosition).normalized;

        if (knockbackDirection.sqrMagnitude < 0.001f)
        {
            knockbackDirection = Vector2.up;
        }
        playerMovement.ApplyKnockback(knockbackDirection, knockbackForce, knockbackDuration);
    }

    private void ClearHitboxes()
    {
        foreach (GameObject hitbox in hitboxes)
        {
            if (hitbox != null)
            {
                Destroy(hitbox);
            }
        }
        hitboxes.Clear();
    }

    private void OnDestroy()
    {
        ClearHitboxes();
    }
}
