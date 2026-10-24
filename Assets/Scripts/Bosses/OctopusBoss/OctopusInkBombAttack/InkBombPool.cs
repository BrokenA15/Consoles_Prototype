using System.Collections.Generic;
using UnityEngine;

public class InkBombPool : MonoBehaviour
{
    [Header("Pool")]
    [SerializeField] private InkBomb bombPrefab;
    [SerializeField, Min(1)] private int initialPoolSize = 6;

    private readonly List<InkBomb> _bombs = new List<InkBomb>();

    private void Awake()
    {
        if (bombPrefab == null)
        {
            return;
        }

        for (int i = 0; i < initialPoolSize; i++)
        {
            CreateBomb();
        }
    }

    private InkBomb CreateBomb()
    {
        InkBomb bomb = Instantiate(bombPrefab, transform);
        bomb.gameObject.SetActive(false);
        _bombs.Add(bomb);

        return bomb;
    }

    public InkBomb GetBomb()
    {
        foreach (InkBomb bomb in _bombs)
        {
            if (bomb != null && !bomb.gameObject.activeSelf)
            {
                bomb.gameObject.SetActive(true);
                return bomb;
            }
        }
        return null;
    }
}