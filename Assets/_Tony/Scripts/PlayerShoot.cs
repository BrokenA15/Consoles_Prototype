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
    [SerializeField] private float shootPointDistance = 0.5f;

    private GameObject boss;
    private float nextShootTime;
    private bool isShooting;

    private void Awake()
    {
        if (shootAction != null && shootAction.action != null)
        {
            
            shootAction.action.AddBinding("<Gamepad>/rightTrigger");
        }
    }

    private void OnEnable()
    {
        shootAction.action.Enable();
        shootAction.action.started += OnShootStarted;
        shootAction.action.canceled += OnShootCanceled;
    }
    
    private void OnDisable()
    {
        shootAction.action.started -= OnShootStarted;
        shootAction.action.canceled -= OnShootCanceled;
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

    private void Update()
    {
       UpdateShootPoint();

        if (isShooting)
        {
            Shoot();
        }
    }

    private void UpdateShootPoint()
    {
        if (boss == null)
            return;

     
        Vector2 direction = boss.transform.position - transform.position;
        direction.Normalize();
      
        shootPoint.position = (Vector2)transform.position + direction * shootPointDistance;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        shootPoint.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    private void OnShootStarted(InputAction.CallbackContext ctx)
    {
        isShooting = true;

        
        Shoot();
    }

    private void OnShootCanceled(InputAction.CallbackContext ctx)
    {
        isShooting = false;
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