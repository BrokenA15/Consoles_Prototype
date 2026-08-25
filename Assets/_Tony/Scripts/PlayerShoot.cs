using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShoot : MonoBehaviour
{
    
    [Header("Shoot")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform shootPoint;
    [SerializeField] private float bulletSpeed = 10f;
    [SerializeField] private float fireRate = 0.2f;
    [SerializeField] private InputActionReference shootAction;
    
    private GameObject boss;
    private float nextShootTime;

    private void OnEnable()
    {
        shootAction.action.Enable();
        shootAction.action.performed += OnShoot;
    }
    
    private void OnDisable()
    {
        shootAction.action.performed -= OnShoot;
        shootAction.action.Disable();
    }
    
    private void Start()
    {
        boss = GameObject.FindGameObjectWithTag("Boss");

        if (boss == null)
        {
            Debug.LogWarning("No se encontró ningún objeto con el Tag 'Boss'.");
        }
    }

    private void OnShoot(InputAction.CallbackContext ctx)
    {
        Shoot();
    }
    private void Shoot()
    {
        
        if (Time.time < nextShootTime)
            return;

        if (boss == null)
        {
            boss = GameObject.FindGameObjectWithTag("Boss");

            if (boss == null)
                return;
        }

        nextShootTime = Time.time + fireRate;
        
        Vector2 direction = boss.transform.position - shootPoint.position;
        direction.Normalize();
        
        GameObject bullet = Instantiate(
            bulletPrefab,
            shootPoint.position,
            Quaternion.identity
        );
        
        Bullet bulletScript = bullet.GetComponent<Bullet>();

        if (bulletScript != null)
        {
            bulletScript.Initialize(direction, bulletSpeed);
        }
    }
    
}
