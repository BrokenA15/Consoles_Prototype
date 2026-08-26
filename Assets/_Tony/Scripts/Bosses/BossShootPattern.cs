using UnityEngine;

public class BossShootPattern : MonoBehaviour
{
    [Header("Pattern")]
    [Range(0f, 360f)]
    [SerializeField] private float angleBetweenBullets = 90f;
    [SerializeField] private float startingAngle = 0f;
    [SerializeField] private float rotationPerShot = 10f;

    public float GetStartingAngle()
    {
        return startingAngle;
    }

    public int GetBulletCount()
    {
        return Mathf.Max(
            1,
            Mathf.FloorToInt(360f / angleBetweenBullets)
        );
    }

    public float GetAngleForBullet(int index)
    {
        float bulletCount = GetBulletCount();

        float actualAngle = 360f / bulletCount;

        return startingAngle + actualAngle * index;
    }

    public void RotatePattern()
    {
        startingAngle += rotationPerShot;

        // Mantener el ángulo entre 0 y 360
        startingAngle %= 360f;
    }
}
