using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OctopusTurretSpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private BossHealth bossHealth;
    [SerializeField] private GameObject turretPrefab;

    [Header("Spawn Points")]
    [SerializeField] private List<Transform> spawnPoints = new List<Transform>();
    
    [Header("Spawn Settings")]
    [SerializeField, Min(0f)] private float initialSpawnDelay = 10f;
    [SerializeField, Min(0f)] private float respawnDelay = 10f;

    private GameObject _currentTurret;
    private Coroutine _spawnRoutine;
    
    private List<int> availableSpawnPoints = new List<int>();
    private bool _isSpawning;

    public void StartSpawning()
    {
        if (_isSpawning || bossHealth == null || bossHealth.IsDead)
            return;

        _isSpawning = true;
        ResetSpawnPoints();
        
        _spawnRoutine = StartCoroutine(SpawnRoutine());
    }

    public void StopSpawning()
    {
        _isSpawning = false;

        if (_spawnRoutine != null)
        {
            StopCoroutine(_spawnRoutine);
            _spawnRoutine = null;
        }

        if (_currentTurret != null)
        {
            Destroy(_currentTurret);
            _currentTurret = null;
        }
    }

    private IEnumerator SpawnRoutine()
    {
        yield return WaitWhilePaused(initialSpawnDelay);

        while (_isSpawning && !bossHealth.IsDead)
        {
            SpawnTurret();

            while (_currentTurret != null && _isSpawning && !bossHealth.IsDead)
            {
                yield return null;
            }

            if (!_isSpawning || bossHealth.IsDead)
                break;

            yield return WaitWhilePaused(respawnDelay);
        }

        _isSpawning = false;
        _spawnRoutine = null;
    }

    private void SpawnTurret()
    {
        Transform selectedPoint = GetRandomSpawnPoint();
        _currentTurret = Instantiate(turretPrefab,
            selectedPoint.position, selectedPoint.rotation);
    }

    private Transform GetRandomSpawnPoint()
    {
        if (spawnPoints == null || spawnPoints.Count == 0)
            return null;

        if (availableSpawnPoints.Count == 0)
            ResetSpawnPoints();

        if (availableSpawnPoints.Count == 0)
            return null;

        int randomIndex = Random.Range(0, availableSpawnPoints.Count);

        int selectedIndex = availableSpawnPoints[randomIndex];

        availableSpawnPoints.RemoveAt(randomIndex);

        return spawnPoints[selectedIndex];
    }
    
    private void ResetSpawnPoints()
    {
        availableSpawnPoints.Clear();

        for (int i = 0; i < spawnPoints.Count; i++)
        {
            if (spawnPoints[i] != null)
                availableSpawnPoints.Add(i);
        }
    }
    
    private IEnumerator WaitWhilePaused(float duration)
    {
        float elapsed = 0f;

        while (elapsed < duration && _isSpawning && !bossHealth.IsDead)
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

    private void OnDisable()
    {
        StopSpawning();
    }
}
