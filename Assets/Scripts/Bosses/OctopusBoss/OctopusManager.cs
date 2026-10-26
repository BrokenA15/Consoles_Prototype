
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OctopusManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private BossHealth bossHealth;
    [SerializeField] private OctopusAttackController attackController;
    [SerializeField] private Transform octopusTransform;

    [Header("Tentacles")]
    [SerializeField] private GameObject tentaclePrefab;
    [SerializeField] private List<Transform> inkPoints = new List<Transform>();

    [Header("Final Phase")]
    [SerializeField, Min(1f)] private float finalPhaseHealthThreshold = 100f;
    [SerializeField, Min(1)] private int totalTentaclesToDefeat = 8;
    [SerializeField, Min(0f)] private float delayBetweenWaves = 2f;

    [Header("Octopus Exit")]
    [SerializeField] private Vector3 exitPosition = new Vector3(0f, 12f, 0f);
    [SerializeField, Min(0.1f)] private float exitSpeed = 5f;

    private readonly int[] _waveSizes = { 1, 1, 2, 2, 2 };

    private int _defeatedTentacles;
    private int _lastSpawnPointIndex = -1;

    private bool _finalPhaseActive;
    private bool _finalPhaseCompleted;

    private Coroutine _finalPhaseRoutine;

    private void Awake()
    {
        if (bossHealth == null && octopusTransform != null)
            bossHealth = octopusTransform.GetComponent<BossHealth>();

        if (attackController == null && octopusTransform != null)
            attackController =
                octopusTransform.GetComponent<OctopusAttackController>();

        if (octopusTransform == null && bossHealth != null)
            octopusTransform = bossHealth.transform;
    }

    private void Start()
    {
        if (bossHealth == null)
        {
            enabled = false;
            return;
        }

        if (attackController == null)
        {
            enabled = false;
            return;
        }

        if (octopusTransform == null)
        {
            enabled = false;
            return;
        }

        if (tentaclePrefab == null)
        {
            enabled = false;
            return;
        }

        if (inkPoints == null || inkPoints.Count < 2)
        {
            enabled = false;
            return;
        }

        bossHealth.ConfigureSpecialPhase(
            finalPhaseHealthThreshold, BeginFinalPhase);
    }

    private void BeginFinalPhase()
    {
        if (_finalPhaseActive || _finalPhaseCompleted)
            return;

        _finalPhaseActive = true;
        _defeatedTentacles = 0;
        _lastSpawnPointIndex = -1;

        bossHealth.SetDamageBlocked(true);
        attackController.StopAttacking();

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
                int spawnPointIndex = GetRandomSpawnPoint(usedPointsThisWave);

                if (spawnPointIndex < 0)
                {
                    yield break;
                }

                usedPointsThisWave.Add(spawnPointIndex);
                _lastSpawnPointIndex = spawnPointIndex;

                Transform spawnPoint = inkPoints[spawnPointIndex];

                if (spawnPoint == null)
                {
                    continue;
                }

                GameObject tentacleObject = Instantiate(tentaclePrefab,
                    spawnPoint.position, spawnPoint.rotation);

                if (tentacleObject == null)
                {
                    continue;
                }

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
        while (Vector3.Distance(octopusTransform.position, exitPosition) > 0.05f)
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

        bossHealth.CompleteSpecialDefeat();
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
}
