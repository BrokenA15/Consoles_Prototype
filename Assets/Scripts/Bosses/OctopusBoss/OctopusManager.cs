using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OctopusManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private BossHealth bossHealth;
    [SerializeField] private OctopusAttackController attackController;
    [SerializeField] private Transform octopusTransform;
    [SerializeField] private Transform playerTransform;
    [SerializeField] private Animator wallAnimator;
    [SerializeField] private OctopusTurretSpawner turretSpawner;
    [SerializeField] private string bossBestiaryID = "";

    [Header("Arena")]
    [SerializeField] private Transform arenaCenter;
    [SerializeField, Min(0.1f)] private float combatRadius = 15f;
    [SerializeField] private string openArenaParameter = "OpenArena";

    [Header("Octopus Entrance")]
    [SerializeField] private Transform entryPoint;
    [SerializeField, Min(0.1f)] private float entrySpeed = 5f;
    [SerializeField, Min(0f)] private float attackStartDelay = 1f;

    [Header("Tentacles")]
    [SerializeField] private GameObject tentaclePrefab;
    [SerializeField] private List<Transform> inkPoints = new List<Transform>();

    [Header("Final Phase")]
    [SerializeField, Min(1f)] private float finalPhaseHealthThreshold = 100f;
    [SerializeField, Min(1)] private int totalTentaclesToDefeat = 8;
    [SerializeField, Min(0f)] private float delayBetweenWaves = 2f;
    [SerializeField] private Transform arenaReturnPoint;
    [SerializeField, Min(0.1f)] private float returnSpeed = 5f;
    
    [Header("Octopus Exit")]
    [SerializeField] private Vector3 exitPosition = new Vector3(0f, 12f, 0f);
    [SerializeField, Min(0.1f)] private float exitSpeed = 5f;

    private readonly int[] _waveSizes = { 1, 1, 2, 2, 2 };

    private int _defeatedTentacles;
    private int _lastSpawnPointIndex = -1;

    private bool _combatStarted;
    private bool _combatFinished;
    private bool _finalPhaseActive;
    private bool _finalPhaseCompleted;
    
    private Vector3 _returnPosition;
    private Coroutine _entryRoutine;
    private Coroutine _returnOctopusRoutine;
    private Coroutine _finalPhaseRoutine;

    public bool CombatStarted => _combatStarted;
    public bool CombatFinished => _combatFinished;
    private readonly HashSet<GameObject> _spawnedObjects = new HashSet<GameObject>();

    private void Awake()
    {
        if (bossHealth == null && octopusTransform != null)
            bossHealth = octopusTransform.GetComponent<BossHealth>();

        if (attackController == null && octopusTransform != null)
        {
            attackController =
                octopusTransform.GetComponent<OctopusAttackController>();
        }

        if (octopusTransform == null && bossHealth != null)
            octopusTransform = bossHealth.transform;

        if (arenaCenter == null)
            arenaCenter = transform;

        if (wallAnimator != null)
            wallAnimator.SetBool(openArenaParameter, false);

        if (attackController != null)
            attackController.enabled = false;
    }

    private void Start()
    {
        if (playerTransform == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");

            if (player != null)
                playerTransform = player.transform;
        }

        if (bossHealth == null ||
            attackController == null ||
            octopusTransform == null ||
            tentaclePrefab == null ||
            inkPoints == null ||
            inkPoints.Count < 2)
        {
            enabled = false;
            return;
        }
        _returnPosition = arenaReturnPoint != null
            ? arenaReturnPoint.position : octopusTransform.position;

        octopusTransform.position = exitPosition;

        bossHealth.ConfigureSpecialPhase(
            finalPhaseHealthThreshold, BeginFinalPhase);
    }

    private void Update()
    {
        if (IsPaused() || _combatFinished)
            return;

        if (bossHealth.IsDead)
        {
            HandleDead();
            return;
        }

        if (!_combatStarted)
            CheckCombatStart();
    }

    private void CheckCombatStart()
    {
        if (playerTransform == null || arenaCenter == null)
            return;

        float distance = Vector2.Distance(
            arenaCenter.position, playerTransform.position);

        if (distance <= combatRadius)
            StartCombat();
    }

    private void StartCombat()
    {
        if (_combatStarted || _combatFinished)
            return;

        _combatStarted = true;

        if (wallAnimator != null)
            wallAnimator.SetBool(openArenaParameter, true);

        _entryRoutine = StartCoroutine(EnterArenaRoutine());
    }

    private IEnumerator EnterArenaRoutine()
    {
        Vector3 targetPosition = entryPoint != null
            ? entryPoint.position : _returnPosition;

        while (octopusTransform != null && Vector3.Distance(
                   octopusTransform.position, targetPosition) > 0.05f)
        {
            if (_combatFinished)
                yield break;

            if (!IsPaused())
            {
                octopusTransform.position = Vector3.MoveTowards( octopusTransform.position,
                    targetPosition, entrySpeed * Time.deltaTime);
            }

            yield return null;
        }

        if (_combatFinished)
            yield break;

        if (octopusTransform != null)
            octopusTransform.position = targetPosition;

        yield return WaitWhilePaused(attackStartDelay);

        if (_combatFinished || bossHealth.IsDead)
        {
            _entryRoutine = null;
            yield break;
        }

        bossHealth.SetState(BossHealth.BossState.Attacking);
        BestiaryManager.Instance?.DiscoverEntry(bossBestiaryID);

        if (attackController != null)
        {
            attackController.enabled = true;
            attackController.StartAttacking();
            turretSpawner.StartSpawning();
        }

        _entryRoutine = null;
    }

    private void HandleDead()
    {
        if (_combatFinished)
            return;

        _combatFinished = true;

        if (_entryRoutine != null)
        {
            StopCoroutine(_entryRoutine);
            _entryRoutine = null;
        }

        if (attackController != null)
            attackController.enabled = false;

        if (_finalPhaseRoutine != null)
        {
            StopCoroutine(_finalPhaseRoutine);
            _finalPhaseRoutine = null;
        }
    }

    public void StopCombat()
    {
        HandleDead();
    }

    private void BeginFinalPhase()
    {
        if (!_combatStarted ||
            _finalPhaseActive ||
            _finalPhaseCompleted ||
            _combatFinished)
        {
            return;
        }
        _finalPhaseActive = true;
        _defeatedTentacles = 0;
        _lastSpawnPointIndex = -1;

        bossHealth.SetDamageBlocked(true);
        if (attackController != null)
        {
            attackController.StopAttacking();
            attackController.enabled = false;
        }

        ClearSpawnedObjects();
        _finalPhaseRoutine = StartCoroutine(FinalPhaseRoutine());
    }

    private IEnumerator FinalPhaseRoutine()
    {
        yield return MoveOctopusOffScreen();

        for (int waveIndex = 0; waveIndex < _waveSizes.Length; waveIndex++)
        {
            if (_finalPhaseCompleted)
                yield break;

            int amountToSpawn = _waveSizes[waveIndex];
            List<int> usedPointsThisWave = new List<int>();

            for (int i = 0; i < amountToSpawn; i++)
            {
                int spawnPointIndex =
                    GetRandomSpawnPoint(usedPointsThisWave);

                if (spawnPointIndex < 0)
                {
                    _finalPhaseRoutine = null;
                    yield break;
                }

                usedPointsThisWave.Add(spawnPointIndex);
                _lastSpawnPointIndex = spawnPointIndex;

                Transform spawnPoint = inkPoints[spawnPointIndex];

                if (spawnPoint == null)
                    continue;

                GameObject tentacleObject = Instantiate( tentaclePrefab,
                    spawnPoint.position, spawnPoint.rotation);

                if (tentacleObject == null)
                    continue;

                OctopusTentacle tentacle =
                    tentacleObject.GetComponent<OctopusTentacle>();

                if (tentacle == null)
                {
                    Destroy(tentacleObject);
                    continue;
                }

                tentacle.SetManager(this);
            }

            if (waveIndex < _waveSizes.Length - 1)
                yield return WaitWhilePaused(delayBetweenWaves);
        }

        _finalPhaseRoutine = null;
    }

    private IEnumerator MoveOctopusOffScreen()
    {
        while (Vector3.Distance(
            octopusTransform.position,
            exitPosition) > 0.05f)
        {
            if (!IsPaused())
            {
                octopusTransform.position = Vector3.MoveTowards(octopusTransform.position,
                    exitPosition, exitSpeed * Time.deltaTime);
            }
            yield return null;
        }
        octopusTransform.position = exitPosition;
    }

    private int GetRandomSpawnPoint(List<int> usedPointsThisWave)
    {
        List<int> availablePoints = new List<int>();

        for (int i = 0; i < inkPoints.Count; i++)
        {
            if (inkPoints[i] == null)
                continue;

            if (usedPointsThisWave.Contains(i))
                continue;

            if (i == _lastSpawnPointIndex)
                continue;
            availablePoints.Add(i);
        }

        if (availablePoints.Count == 0)
        {
            for (int i = 0; i < inkPoints.Count; i++)
            {
                if (inkPoints[i] == null)
                    continue;

                if (usedPointsThisWave.Contains(i))
                    continue;
                availablePoints.Add(i);
            }
        }
        if (availablePoints.Count == 0)
            return -1;
        return availablePoints[Random.Range(0, availablePoints.Count)];
    }

    public void OnTentacleDefeated(OctopusTentacle tentacle)
    {
        if (!_finalPhaseActive || _finalPhaseCompleted)
            return;
        _defeatedTentacles++;
        if (_defeatedTentacles >= totalTentaclesToDefeat)
            CompleteFinalPhase();
    }

    private void CompleteFinalPhase()
    {
        if (_finalPhaseCompleted)
            return;
        _finalPhaseCompleted = true;
        _finalPhaseActive = false;

        if (_finalPhaseRoutine != null)
        {
            StopCoroutine(_finalPhaseRoutine);
            _finalPhaseRoutine = null;
        }
        _returnOctopusRoutine = StartCoroutine(
            ReturnOctopusAndCompleteDefeat());
    }

    private IEnumerator ReturnOctopusAndCompleteDefeat()
    {
        if (attackController != null)
        {
            attackController.StopAttacking();
            attackController.enabled = false;
        }
        while (octopusTransform != null && Vector3.Distance(
                   octopusTransform.position, _returnPosition) > 0.05f)
        {
            if (!IsPaused())
            {
                octopusTransform.position = Vector3.MoveTowards(octopusTransform.position,
                    _returnPosition, returnSpeed * Time.deltaTime);
            }
            yield return null;
        }
        if (octopusTransform != null)
            octopusTransform.position = _returnPosition;

        _returnOctopusRoutine = null;
        turretSpawner.StopSpawning();
        bossHealth.CompleteSpecialDefeat();
    }
    
    public void RegisterSpawnedObject(GameObject spawnedObject)
    {
        if (spawnedObject == null || spawnedObject == gameObject)
            return;
        _spawnedObjects.Add(spawnedObject);
    }

    public void UnregisterSpawnedObject(GameObject spawnedObject)
    {
        if (spawnedObject == null)
            return;
        _spawnedObjects.Remove(spawnedObject);
    }

    private void ClearSpawnedObjects()
    {
        List<GameObject> objectsToDestroy =
            new List<GameObject>(_spawnedObjects);
        _spawnedObjects.Clear();

        foreach (GameObject spawnedObject in objectsToDestroy)
        {
            if (spawnedObject != null)
                Destroy(spawnedObject);
        }
    }
    
    private IEnumerator WaitWhilePaused(float duration)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            if (!IsPaused())
                elapsed += Time.deltaTime;

            yield return null;
        }
    }

    private bool IsPaused()
    {
        return PauseManager.Instance != null && PauseManager.Instance.IsPaused;
    }

    private void OnDrawGizmosSelected()
    {
        Transform center = arenaCenter != null ? arenaCenter : transform;

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(center.position, combatRadius);
    }
}
