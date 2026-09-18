using UnityEngine;
using System.Collections.Generic;


public class SharkTrailBloodPool : MonoBehaviour
{
    [Header("Pool")]
    [SerializeField] private SharkTrailBloodDrop bloodPrefab;

    [Min(1)]
    [SerializeField] private int initialPoolSize = 50;

    private readonly List<SharkTrailBloodDrop> bloodDrops =
        new List<SharkTrailBloodDrop>();

    private void Awake()
    {
        for (int i = 0; i < initialPoolSize; i++)
        {
            CreateBloodDrop();
        }
    }

    public SharkTrailBloodDrop GetBloodDrop()
    {
        foreach (SharkTrailBloodDrop bloodDrop in bloodDrops)
        {
            if (!bloodDrop.gameObject.activeSelf)
            {
                bloodDrop.gameObject.SetActive(true);
                return bloodDrop;
            }
        }

        return CreateBloodDrop();
    }

    public void ReturnBloodDrop(
        SharkTrailBloodDrop bloodDrop
    )
    {
        if (bloodDrop == null)
            return;

        bloodDrop.gameObject.SetActive(false);
    }

    private SharkTrailBloodDrop CreateBloodDrop()
    {
        if (bloodPrefab == null)
        {
            Debug.LogWarning(
                "SharkTrailBloodPool: Blood Prefab is missing."
            );

            return null;
        }

        SharkTrailBloodDrop bloodDrop =
            Instantiate(
                bloodPrefab,
                transform
            );

        bloodDrop.SetPool(this);

        bloodDrop.gameObject.SetActive(false);

        bloodDrops.Add(bloodDrop);

        return bloodDrop;
    }
}
