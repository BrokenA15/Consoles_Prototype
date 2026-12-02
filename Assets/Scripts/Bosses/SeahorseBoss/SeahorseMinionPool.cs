using UnityEngine;
using System.Collections.Generic;
using Quaternion = System.Numerics.Quaternion;
using Vector3 = System.Numerics.Vector3;

public class SeahorseMinionPool : MonoBehaviour
{
    [SerializeField] private GameObject minionPrefab;
    [SerializeField] private int initialPoolSize = 16;
    [SerializeField] private float minionLifetime = 12f;
    
    private readonly Queue<SeahorseMinionMovement> _availableMinions = 
        new Queue<SeahorseMinionMovement>();
    private int _createdMinions;
    public int AvailableMinions => _availableMinions.Count;
    public int CreatedMinions => _createdMinions;

    private void Awake()
    {
        initialPoolSize = Mathf.Max(0, initialPoolSize);
        minionLifetime = Mathf.Max(0.1f, minionLifetime);
        for (int i = 0; i < initialPoolSize; i++)
        {
            CreateMinions();
        }
    }

    private SeahorseMinionMovement CreateMinions()
    {
        GameObject instance = Instantiate(minionPrefab, transform);
        SeahorseMinionMovement movement = instance.GetComponent<SeahorseMinionMovement>();
        instance.SetActive(false);
        movement.SetPool(this);
        _createdMinions++;
        _availableMinions.Enqueue(movement);
        return movement;
    }

    public SeahorseMinionMovement GetMinion(UnityEngine.Vector3 position, UnityEngine.Quaternion rotation)
    {
        SeahorseMinionMovement minion = null;
        while (_availableMinions.Count > 0 && minion == null)
        {
            minion = _availableMinions.Dequeue();
        }
        if (minion == null) minion = CreateMinions();
        if (minion == null) return null;
        minion.PrepareForSpawn(position, rotation);
        if (!minion.InitializeMovement(minionLifetime))
        {
            ReturnMinion(minion); 
            return null;
        }
        minion.gameObject.SetActive(true);
        return minion;
    }

    public void ReturnMinion(SeahorseMinionMovement minion)
    {
        if (minion == null) return;
        minion.PrepareForPool();
        minion.transform.SetParent(transform);
        if (minion.gameObject.activeSelf) minion.gameObject.SetActive(false);
        _availableMinions.Enqueue(minion);
    }

    public void OnValidate()
    {
        initialPoolSize = Mathf.Max(0, initialPoolSize);
        minionLifetime = Mathf.Max(0.1f, minionLifetime);
    }
}
