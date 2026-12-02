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
    [SerializeField] private SeahorseMovement seahorseMovement;
    [SerializeField] private BulletPool bulletPool;
    [SerializeField] private Transform bulletOrigin;
    [SerializeField] private GameObject[] coneWarnings = new GameObject[8];
    [SerializeField] private GameObject radialWarning;
    [SerializeField] private GameObject seahorseMinionPrefab;
    [SerializeField] private SeahorseMinionPool minionPool;
    [SerializeField] private Transform[] minionSpawnPoints = new Transform[4];
    [SerializeField] private WarningDirectionAxis warningDirectionAxis = WarningDirectionAxis.Up;
    [SerializeField] private SeahorsePassiveMinionSpawnAttack passiveMinionAttack;
    [SerializeField] private SeahorseWallChargeAttack wallChargeAttack;
    [SerializeField] private Animator[] wallSpikeAnimators = new Animator[4];
    [SerializeField] private string wallSpikeBoolParameter = "ActivateSpikes";
    [SerializeField] private List<SeahorseAttackData> attacks = new List<SeahorseAttackData>();

    private BossHealth.BossPhase _currentPhase = BossHealth.BossPhase.Phase1;
    private readonly List<int> _availableMinionSpawnPoints = new List<int>();

    public BossHealth.BossPhase CurrentPhase
    {
        get
        {
            if (bossManager != null) return bossManager.CurrentBossPhase;
            if (bossHealth != null) return bossHealth.CurrentPhase;
            return _currentPhase;
        }
    }

    private Coroutine _attackCoroutine;
    private bool _combatActive;
    private int _lastMinionSpawnPointIndex = -1;
    private SeahorseAttackData _currentAttack;
    private Coroutine _passiveAttackCoroutine;
    private Coroutine _wallChargeCoroutine;
    private bool _wallChargeAttackStarted;
    private bool _passiveAttackStarted;
    public bool IsCombatActive => _combatActive;
    public bool IsBossDead => bossHealth != null && bossHealth.IsDead;
    public BossHealth BossHealth => bossHealth;
    public BulletPool BulletPool => bulletPool;
    public int WarningCount => coneWarnings != null ? coneWarnings.Length : 0;
    private Transform AttackOrigin => bulletOrigin != null ? bulletOrigin : transform;
    public bool IsSeahorsePerformingSpecialMovement =>
        seahorseMovement != null && seahorseMovement.IsSpecialMovementActive;
    public bool HasSeahorseCompletedSpecialMovement =>
        seahorseMovement == null || seahorseMovement.IsSpecialMovementComplete;
    public bool HasSeahorseReachedSpecialDestination => seahorseMovement.HasReachedSpecialDestination;
    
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

    public bool MoveSeahorseToCenter()
    {
        return seahorseMovement != null && seahorseMovement.MoveToCenter();
    }
    
    public bool MoveSeahorseToRandomWallPoint()
    {
        return seahorseMovement != null && seahorseMovement.MoveToRandomWallPoint();
    }
    
    public bool MoveSeahorseToPoint(Transform destination)
    {
        return seahorseMovement != null && seahorseMovement.MoveToPoint(destination);
    }
    
    public void ResumeSeahorseMovement()
    {
        seahorseMovement.StopMovement();
        seahorseMovement.SetMovementEnabled(true);
    }
    
    public void StopSeahorseMovement()
    {
        seahorseMovement.StopMovement();
    }

    
    private void HandleBossPhaseChanged(BossHealth.BossPhase phase)
    {
        _currentPhase = phase;
        if (phase == BossHealth.BossPhase.Phase2)
        {
            TryStartPassiveAttack();
            TryStartWallChargeAttack();
        }
        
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
        TryStartPassiveAttack();
        TryStartWallChargeAttack();
    }

    public void StopAttacking()
    {
        _combatActive = false;
        if (_attackCoroutine != null)
        {
            StopCoroutine(_attackCoroutine);
            _attackCoroutine = null;
        }
        if (_passiveAttackCoroutine != null)
        {
            StopCoroutine(_passiveAttackCoroutine);
            _passiveAttackCoroutine = null;
        }
        if (_wallChargeCoroutine != null)
        {
            StopCoroutine(_wallChargeCoroutine);
            _wallChargeCoroutine = null;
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
        if (index < 0 || index >= coneWarnings.Length || coneWarnings[index] == null) return Vector2.up;
        Transform warningTransform = coneWarnings[index].transform;
        Vector3 direction = warningDirectionAxis == WarningDirectionAxis.Up 
            ? warningTransform.up : -warningTransform.up;
        direction = -direction;
        return new Vector2(direction.x, direction.y).normalized;
    }

    public void SpawnShotgunVolley(int warningIndex, int bulletsPerVolley,
        float spreadAngle, float bulletSpeed, float bulletDamage)
    {
        if (bulletPool == null) return;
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
            Vector2 direction = (Quaternion.Euler(0, 0, angleOffset) * (Vector3)forward).normalized;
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

    public void SpawnRadialBurst(int bulletCount,
    float rotationOffset, float bulletSpeed, float bulletDamage)
    {
        Transform origin = AttackOrigin;
        bulletCount = Mathf.Max(1, bulletCount);

        float angleStep = 360f / bulletCount;
        for (int i = 0; i < bulletCount; i++)
        {
            float angle = angleStep * i + rotationOffset;
            float radians = angle * Mathf.Deg2Rad;
            Vector2 direction = new Vector2(Mathf.Cos(radians), Mathf.Sin(radians)).normalized;

            Bullet bullet = bulletPool.GetBossBullet();
            if (bullet == null) continue;
            bullet.transform.position = origin.position;
            bullet.InitializeBoss(direction, bulletSpeed, bulletDamage);
        }
    }

    public void SpawnMinionAtRandomPoints()
    {
        if (minionSpawnPoints.Length == 0) return;
        if (_availableMinionSpawnPoints.Count == 0) RefillMinionSpawnPoints();
        if (_availableMinionSpawnPoints.Count == 0) return;
        
        int randomPosition = Random.Range(0, _availableMinionSpawnPoints.Count);
        int selectedIndex = _availableMinionSpawnPoints[randomPosition];
        Transform spawnPoint = minionSpawnPoints[selectedIndex];
        if (spawnPoint == null)
        {
            _availableMinionSpawnPoints.RemoveAt(randomPosition);
            return;
        }
        SeahorseMinionMovement spawnedMinion = minionPool.GetMinion(spawnPoint.position, spawnPoint.rotation);
        _availableMinionSpawnPoints.RemoveAt(randomPosition);
        _lastMinionSpawnPointIndex = selectedIndex;
    }

    private void TryStartPassiveAttack()
    {
        if (!_combatActive) return;
        if (_passiveAttackStarted) return;
        if (passiveMinionAttack == null) return;

        if (CurrentPhase != BossHealth.BossPhase.Phase2) return;
        _passiveAttackStarted = true;
        _passiveAttackCoroutine = StartCoroutine(PassiveAttackRoutine());
    }

    private void TryStartWallChargeAttack()
    {
        if (!_combatActive) return;
        if (_wallChargeAttackStarted) return;
        if (wallChargeAttack == null) return;

        if (CurrentPhase != BossHealth.BossPhase.Phase2) return;
        _wallChargeAttackStarted = true;
        _wallChargeCoroutine = StartCoroutine(WallChargeAttackRoutine());
    }

    public void ResetWallSpikeAnimations()
    {
        foreach (Animator animator in wallSpikeAnimators)
        {
            if (animator != null) animator.SetBool(wallSpikeBoolParameter, false);
        }
    }

    public bool ActivateSelectedWallSpikes()
    {
        bool activatedAny = false;
        foreach (Animator animator in wallSpikeAnimators)
        {
            if (animator == null) continue;
            animator.SetBool(wallSpikeBoolParameter, true);
            activatedAny = true;
        }
        return activatedAny;
    }
    
    private void RefillMinionSpawnPoints()
    {
        _availableMinionSpawnPoints.Clear();
        for (int i = 0; i < minionSpawnPoints.Length; i++)
        {
            if (minionSpawnPoints[i] == null || i == _lastMinionSpawnPointIndex) continue;
            _availableMinionSpawnPoints.Add(i);
        }

        if (_availableMinionSpawnPoints.Count == 0)
        {
            for (int i = 0; i < minionSpawnPoints.Length; i++)
            {
                if (minionSpawnPoints[i] != null) _availableMinionSpawnPoints.Add(i);
            }
        }
    }
    
    private IEnumerator PassiveAttackRoutine()
    {
        yield return passiveMinionAttack.Execute(this);
        _passiveAttackCoroutine = null;
    }
    
    private IEnumerator WallChargeAttackRoutine()
    {
        yield return wallChargeAttack.Execute(this);
        _wallChargeCoroutine = null;
    }
    
}
