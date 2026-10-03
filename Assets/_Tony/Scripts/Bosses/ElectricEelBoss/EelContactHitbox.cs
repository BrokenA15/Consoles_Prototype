using UnityEngine;

public class EelContactHitbox : MonoBehaviour
{
    private EelContactDamage contactDamage;

    public void Initialize(EelContactDamage owner)
    {
        contactDamage = owner;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (contactDamage == null)
            return;
        contactDamage.DealContactDamage(other, transform.position);
    }
}
