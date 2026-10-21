using System.Collections.Generic;
using UnityEngine;

public class CrabEnemySpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private BossHealth bossHealth;
    [SerializeField] private CrabManager crabManager;
    [SerializeField] private GameObject enemyPrefab;

    [Header("Spawn Points")]
    [SerializeField] private Transform[] spawnPoints = new Transform[4];

    [Header("Phase 1")]
    [Min(0.1f)]
    [SerializeField] private float phase1SpawnInterval = 10f;

    [Min(1)]
    [SerializeField] private int phase1EnemiesPerWave = 2;

    [Header("Phase 2")]
    [Min(0.1f)]
    [SerializeField] private float phase2SpawnInterval = 6f;

    [Min(1)]
    [SerializeField] private int phase2EnemiesPerWave = 4;

    private float _spawnTimer;
    private BossHealth.BossPhase _currentPhase;

    private void Start()
    {
        if (crabManager == null)
            crabManager = GetComponent<CrabManager>();
        
        if (bossHealth == null)
            bossHealth = GetComponent<BossHealth>();

        if (bossHealth == null)
        {
            enabled = false;
            return;
        }

        _currentPhase = bossHealth.CurrentPhase;
        _spawnTimer = 0f;
    }

    private void Update()
    {
        if (PauseManager.Instance != null && PauseManager.Instance.IsPaused)
        {
            return;
        }
        
        if (bossHealth == null || bossHealth.IsDead)
            return;
        
        if (crabManager == null || !crabManager.CombatStarted)
            return;
        
        if (bossHealth.CurrentPhase != _currentPhase)
        {
            _currentPhase = bossHealth.CurrentPhase;
            _spawnTimer = 0f;
        }

        float spawnInterval = _currentPhase == BossHealth.BossPhase.Phase2 
            ? phase2SpawnInterval : phase1SpawnInterval;

        int enemiesPerWave = _currentPhase == BossHealth.BossPhase.Phase2
                ? phase2EnemiesPerWave : phase1EnemiesPerWave;

        _spawnTimer += Time.deltaTime;

        if (_spawnTimer >= spawnInterval)
        {
            _spawnTimer = 0f;
            SpawnEnemies(enemiesPerWave);
        }
    }

    private void SpawnEnemies(int amount)
    {
        if (enemyPrefab == null || spawnPoints == null)
            return;

        List<Transform> availablePoints = new List<Transform>();

        foreach (Transform point in spawnPoints)
        {
            if (point != null)
                availablePoints.Add(point);
        }

        if (availablePoints.Count == 0)
        {
            return;
        }

        int enemiesToSpawn = Mathf.Min(amount, availablePoints.Count);

        for (int i = 0; i < enemiesToSpawn; i++)
        {
            int randomIndex = Random.Range(0, availablePoints.Count);
            Transform spawnPoint = availablePoints[randomIndex];

            Instantiate(enemyPrefab, spawnPoint.position, spawnPoint.rotation);

            availablePoints.RemoveAt(randomIndex);
        }
    }
}
