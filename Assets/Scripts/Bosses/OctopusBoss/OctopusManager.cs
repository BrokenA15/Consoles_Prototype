using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OctopusManager : BossManager
{
    [SerializeField] private OctopusAttackController attackController;
    [SerializeField] private Transform octopusTransform;
    [SerializeField] private OctopusTurretSpawner turretSpawner;
    [SerializeField] private Transform arenaCenter;
    [SerializeField] private GameObject tentaclePrefab;
    [SerializeField] private List<Transform> inkPoints = new List<Transform>();

    [SerializeField, Min(1f)] private float finalPhaseHealthThreshold = 100f;
    [SerializeField, Min(1)] private int totalTentaclesToDefeat = 8;
    [SerializeField, Min(0f)] private float delayBetweenWaves = 2f;
    [SerializeField] private Transform arenaReturnPoint;
    [SerializeField, Min(0.1f)] private float returnSpeed = 5f;
    [SerializeField] private Vector3 exitPosition = new Vector3(0f, 12f, 0f);
    [SerializeField, Min(0.1f)] private float exitSpeed = 5f;

    private readonly int[] _waveSizes = { 1, 1, 2, 2, 2 };

    private int _defeatedTentacles;
    private int _lastSpawnPointIndex = -1;
    
    private bool _finalPhaseActive;
    private bool _finalPhaseCompleted;
    
    private Vector3 _returnPosition;
    private Coroutine _returnOctopusRoutine;
    private Coroutine _finalPhaseRoutine;
    
    private readonly HashSet<GameObject> _spawnedObjects = new HashSet<GameObject>();

    protected override Vector2 CombatDetectionPosition => arenaCenter != null 
        ? (Vector2)arenaCenter.position : (Vector2)transform.position;

    protected override void OnBossManagerInitialized()
    {
        if (octopusTransform == null && Health != null) octopusTransform = Health.transform;
        if (arenaCenter == null && octopusTransform != transform) arenaCenter = transform;
        if (turretSpawner == null) turretSpawner = GetComponent<OctopusTurretSpawner>();
    }

    protected override void OnBossManagerStarted()
    {
        if (Health == null || octopusTransform == null || arenaCenter == null)
        {
            enabled = false;
            return;
        }

        if (tentaclePrefab == null || inkPoints == null || inkPoints.Count < 2)
        {
            enabled = false;
            return;
        }
        
        _returnPosition = arenaReturnPoint != null
            ? arenaReturnPoint.position : octopusTransform.position;
        octopusTransform.position = exitPosition;
        Health.ConfigureSpecialPhase(finalPhaseHealthThreshold, BeginFinalPhase);
    }

    protected override bool MoveBossIntoArena()
    {
        if (octopusTransform == null || EntryPoint == null) return false;
        Vector3 targetPosition = EntryPoint.position;
        octopusTransform.position = Vector3.MoveTowards(octopusTransform.position, 
            targetPosition, EntrySpeed * Time.deltaTime);
        
        return Vector3.Distance(octopusTransform.position, targetPosition) <= 0.05f;
    }

    protected override void OnEntryMovementCompleted()
    {
        if(octopusTransform != null && EntryPoint != null)
            octopusTransform.position = EntryPoint.position;
    }

    protected override void OnFightStarted()
    {
        if(turretSpawner != null) turretSpawner.StartSpawning();
    }
    
    private void BeginFinalPhase()
    {
        if (!CombatStarted || _finalPhaseActive || _finalPhaseCompleted || CombatFinished)
        {
            return;
        }
        _finalPhaseActive = true;
        _defeatedTentacles = 0;
        _lastSpawnPointIndex = -1;
        Health.SetDamageBlocked(true);
        if (attackController != null) attackController.StopAttacking();
        attackController?.LockAttacks();
        SetCombatActive(false);
        ClearSpawnedObjects();
        _finalPhaseRoutine = StartCoroutine(FinalPhaseRoutine());
    }

    private IEnumerator FinalPhaseRoutine()
    {
        yield return MoveOctopusOffScreen();

        for (int waveIndex = 0; waveIndex < _waveSizes.Length; waveIndex++)
        {
            if (_finalPhaseCompleted || CombatFinished)
                yield break;

            int amountToSpawn = _waveSizes[waveIndex];
            List<int> usedPointsThisWave = new List<int>();

            for (int i = 0; i < amountToSpawn; i++)
            {
                int spawnPointIndex = GetRandomSpawnPoint(usedPointsThisWave);

                if (spawnPointIndex < 0)
                {
                    _finalPhaseRoutine = null;
                    yield break;
                }

                usedPointsThisWave.Add(spawnPointIndex);
                _lastSpawnPointIndex = spawnPointIndex;

                Transform spawnPoint = inkPoints[spawnPointIndex];

                if (spawnPoint == null) continue;

                GameObject tentacleObject = Instantiate( tentaclePrefab, 
                    spawnPoint.position, spawnPoint.rotation);

                if (tentacleObject == null)
                    continue;

                OctopusTentacle tentacle = tentacleObject.GetComponent<OctopusTentacle>();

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
        if(octopusTransform == null) yield break;
        
        while (Vector3.Distance(octopusTransform.position, exitPosition) > 0.05f)
        {
            if(CombatFinished) yield break;
            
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
        if (availablePoints.Count == 0) return -1;
        return availablePoints[Random.Range(0, availablePoints.Count)];
    }

    public void OnTentacleDefeated(OctopusTentacle tentacle)
    {
        if (!_finalPhaseActive || _finalPhaseCompleted) return;
        _defeatedTentacles++;
        if (_defeatedTentacles >= totalTentaclesToDefeat) CompleteFinalPhase();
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
        _returnOctopusRoutine = StartCoroutine(ReturnOctopusAndCompleteDefeat());
    }

    private IEnumerator ReturnOctopusAndCompleteDefeat()
    {
        while (octopusTransform != null && Vector3.Distance(
                   octopusTransform.position, _returnPosition) > 0.05f)
        {
            if(CombatFinished) yield break;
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
        turretSpawner?.StopSpawning();
        Health.CompleteSpecialDefeat();
    }
    
    public void RegisterSpawnedObject(GameObject spawnedObject)
    {
        if (spawnedObject == null || spawnedObject == gameObject) return;
        _spawnedObjects.Add(spawnedObject);
    }

    public void UnregisterSpawnedObject(GameObject spawnedObject)
    {
        if (spawnedObject == null) return;
        _spawnedObjects.Remove(spawnedObject);
    }

    private void ClearSpawnedObjects()
    {
        List<GameObject> objectsToDestroy = new List<GameObject>(_spawnedObjects);
        _spawnedObjects.Clear();

        foreach (GameObject spawnedObject in objectsToDestroy)
        {
            if (spawnedObject != null) Destroy(spawnedObject);
        }
    }

    protected override void OnCombatFinished()
    {
        _finalPhaseActive = false;
        if (_finalPhaseRoutine != null)
        {
            StopCoroutine(_finalPhaseRoutine);
            _finalPhaseRoutine = null;
        }

        if (_returnOctopusRoutine != null)
        {
            StopCoroutine(_returnOctopusRoutine);
            _returnOctopusRoutine = null;
        }
        turretSpawner?.StopSpawning();
        ClearSpawnedObjects();
    }

    private IEnumerator WaitWhilePaused(float duration)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            if(CombatFinished) yield break;
            if (!IsPaused()) elapsed += Time.deltaTime;

            yield return null;
        }
    }

    private bool IsPaused()
    {
        return PauseManager.Instance != null && PauseManager.Instance.IsPaused;
    }
}
