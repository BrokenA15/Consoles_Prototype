using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class LootEntry
{
    public WeaponData weapon;
    public float dropWeight;
}

[CreateAssetMenu(fileName = "NewLootTable", menuName = "RogueLoot/Loot Table")]
public class LootTable : ScriptableObject
{
    public List<LootEntry> lootEntries = new List<LootEntry>();

    public WeaponData GetRandomWeapon()
    {
        if (lootEntries.Count == 0) return null;

        // 1. Calcular el peso total acumulado
        float totalWeight = 0f;
        foreach (var entry in lootEntries)
        {
            totalWeight += entry.dropWeight;
        }

        // 2. Elegir un punto aleatorio dentro del rango del peso total
        float randomValue = Random.Range(0f, totalWeight);
        float accumulatedWeight = 0f;

        // 3. Evaluar qué ítem cayó en ese rango
        foreach (var entry in lootEntries)
        {
            accumulatedWeight += entry.dropWeight;
            if (randomValue <= accumulatedWeight)
            {
                return entry.weapon;
            }
        }

        return lootEntries[0].weapon; // Respaldo por seguridad
    }
}