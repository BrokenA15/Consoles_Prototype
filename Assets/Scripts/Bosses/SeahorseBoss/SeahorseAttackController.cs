using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class SeahorseAttackController : MonoBehaviour
{
    public enum WarningDirectionAxis
    {
        Up,
        Down
    }
    
    [SerializeField] private BossManager bossManager;
    [SerializeField] private BossHealth bossHealth;
    [SerializeField] private BulletPool bulletPool;
    [SerializeField] private Transform bulletOrigin;
    [SerializeField] private GameObject[] coneWarnings = new GameObject[8];
    [SerializeField] private WarningDirectionAxis warningDirectionAxis = WarningDirectionAxis.Up;
    [SerializeField] private List<SeahorseAttackData> attacks = new List<SeahorseAttackData>();

    [Header("Radial Attack")]
    [SerializeField] private GameObject radialWarning;

    private BossHealth.BossPhase _currentPhase = BossHealth.BossPhase.Phase1;

    public BossHealth.BossPhase CurrentPhase => _currentPhase;

    private Coroutine _attackCoroutine;
    private bool _combatActive;
    private SeahorseAttackData _currentAttack;
    public bool IsCombatActive => _combatActive;
    public bool IsBossDead => bossHealth != null && bossHealth.IsDead;
    public BossHealth BossHealth => bossHealth;
    public BulletPool BulletPool => bulletPool;
    public int WarningCount => coneWarnings != null ? coneWarnings.Length : 0;
    private Transform AttackOrigin => bulletOrigin != null ? bulletOrigin : transform;

    private void Awake()
    {
        HideAllWarnings();
        SetRadialWarningActive(false);

    }

    private void OnEnable()
    {
        bossManager.OnCombatStateChanged += HandleCombatStateChanged;
        bossManager.OnBossPhaseChanged += HandleBossPhaseChanged;
        if (bossManager.IsCombatActive) HandleCombatStateChanged(true);
    }
    
    private void OnDisable()
    {
        bossManager.OnCombatStateChanged -= HandleCombatStateChanged;
        bossManager.OnBossPhaseChanged -= HandleBossPhaseChanged;
        StopAttacking();
    }

    private void HandleBossPhaseChanged(BossHealth.BossPhase phase)
    {
        _currentPhase = phase;
    }

    private void HandleCombatStateChanged(bool active)
    {
        if (active) StartAttacking();
        else StopAttacking();
    }

    public void StartAttacking()
    {
        if (_combatActive) return;
        _combatActive = true;
        _attackCoroutine = StartCoroutine(AttackRoutine());
    }

    public void StopAttacking()
    {
        _combatActive = false;
        if (_attackCoroutine != null)
        {
            StopCoroutine(_attackCoroutine);
            _attackCoroutine = null;
        }
        _attackCoroutine = null;
        _currentAttack = null;
        HideAllWarnings();
    }

    private IEnumerator AttackRoutine()
    {
        while (_combatActive && !IsBossDead)
        {
            _currentAttack = SelectRandomAttack();
            if (_currentAttack == null)
            {
                yield return null;
                continue;
            }

            yield return _currentAttack.Execute(this);
            if (!_combatActive || IsBossDead) break;

            if (_currentAttack.Cooldown > 0f) yield return PauseUtility.WaitForSecondsPausable(_currentAttack.Cooldown);
        }
        _attackCoroutine = null;
        _currentAttack = null;
        HideAllWarnings();
        if(IsBossDead) _combatActive = false;
    }

    private SeahorseAttackData SelectRandomAttack()
    {
        float totalWeight = 0f;
        foreach (SeahorseAttackData attack in attacks)
        {
            totalWeight += attack.Weight;
        }
        if (totalWeight <= 0f) return null;
        float randomValue = Random.Range(0f, totalWeight);

        foreach (SeahorseAttackData attack in attacks)
        {
            randomValue -= attack.Weight;
            if (randomValue <= 0f) return attack;
        }
        return null;
    }
    
    public void SetWarningActive(int index, bool active)
    {
        GameObject warning = coneWarnings[index];
        if (warning != null && warning.activeSelf != active) warning.SetActive(active);
    }

    public void HideAllWarnings()
    {
        foreach (GameObject warning in coneWarnings)
        {
            if(warning != null) warning.SetActive(false);
        }
    }

    public Vector2 GetWarningDirection(int index)
    {
        if (index < 0 || index >= coneWarnings.Length || 
            coneWarnings[index] == null) return Vector2.up;
        Transform warningTransform = coneWarnings[index].transform;
        Vector3 direction = warningDirectionAxis == WarningDirectionAxis.Up 
            ? warningTransform.up : -warningTransform.up;
        direction = -direction;
        return new Vector2(direction.x, direction.y).normalized;
    }

    public void SpawnShotgunVolley(int warningIndex, int bulletsPerVolley,
        float spreadAngle, float bulletSpeed, float bulletDamage)
    {
        if (bulletPool == null)
            return;
        Vector2 forward = GetWarningDirection(warningIndex);
        if (forward.sqrMagnitude < 0.001f) return;
        
        Transform origin = AttackOrigin;
        int bulletCount = Mathf.Max(1, bulletsPerVolley);
        float halfSpread =  spreadAngle * 0.5F;
        for (int i = 0; i < bulletCount; i++)
        {
            float angleOffset = 0f;
            if (bulletCount > 1)
                angleOffset = Mathf.Lerp(-halfSpread, halfSpread, i / (float)(bulletCount -1));
            Vector2 direction = (Quaternion.Euler(0, 0, angleOffset) 
                                 * (Vector3)forward).normalized;
            Bullet bullet = bulletPool.GetBossBullet();
            if (bullet == null) continue;
            bullet.transform.position = origin.position;
            bullet.InitializeBoss(direction, bulletSpeed, bulletDamage);
        }
    }

    public void SetRadialWarningActive(bool active)
    {
        if (radialWarning != null)
            radialWarning.SetActive(active);
    }

    public void SpawnRadialBurst(
    int bulletCount,
    float rotationOffset,
    float bulletSpeed,
    float bulletDamage)
    {
       

        Transform origin = AttackOrigin;

        bulletCount = Mathf.Max(1, bulletCount);

        float angleStep = 360f / bulletCount;

        for (int i = 0; i < bulletCount; i++)
        {
            float angle = angleStep * i + rotationOffset;
            float radians = angle * Mathf.Deg2Rad;

            Vector2 direction = new Vector2(
                Mathf.Cos(radians),
                Mathf.Sin(radians)
            ).normalized;

            Bullet bullet = bulletPool.GetBossBullet();

            if (bullet == null)
                continue;

            bullet.transform.position = origin.position;
            bullet.InitializeBoss(direction, bulletSpeed, bulletDamage);
        }
    }
}
