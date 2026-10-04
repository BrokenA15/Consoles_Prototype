using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class LootEntry
{
    [Header("Tipo de Drop (Llena solo uno de los dos)")]
    [Tooltip("Usa esto si es un Arma basada en ScriptableObject")]
    public WeaponData weaponData;

    [Tooltip("Usa esto si es un Prefab directo (Poción, Moneda, Corazón, etc.)")]
    public GameObject gameObjectPrefab;

    public HabilidadSO habilidadData;

    [Header("Probabilidad")]
    public float dropWeight = 10f;
}

[CreateAssetMenu(fileName = "NewLootTable", menuName = "RogueLoot/Loot Table")]
public class LootTable : ScriptableObject
{
    public List<LootEntry> lootEntries = new List<LootEntry>();

    public LootEntry GetRandomEntry()
    {
        if (lootEntries.Count == 0) return null;

        // 1. Calcular el peso total acumulado
        float totalWeight = 0f;
        foreach (var entry in lootEntries)
        {
            totalWeight += entry.dropWeight;
        }

        if (totalWeight <= 0f) return null;

        // 2. Elegir un punto aleatorio dentro del rango del peso total
        float randomValue = Random.Range(0f, totalWeight);
        float accumulatedWeight = 0f;

        // 3. Evaluar qué ítem cayó en ese rango
        foreach (var entry in lootEntries)
        {
            accumulatedWeight += entry.dropWeight;
            if (randomValue <= accumulatedWeight)
            {
                return entry;
            }
        }

        return lootEntries[0]; // Respaldo por seguridad
    }
}