using UnityEngine;
using System;
using System.Collections.Generic;

public class BestiaryManager : MonoBehaviour
{
    public static BestiaryManager Instance { get; private set; }

    [Header("Bestiary Database")]
    [SerializeField] private List<BestiaryData> entries =
        new List<BestiaryData>();

    public event Action OnBestiaryChanged;

    public IReadOnlyList<BestiaryData> Entries => entries;
    
     private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public bool DiscoverEntry(string entryID)
    {
        BestiaryData entry = GetEntry(entryID);

        if (entry == null)
        {
            Debug.LogWarning($"No existe una ficha de bestiario con ID: {entryID}");

            return false;
        }

        return RegisterEntry(entry);
    }

    public bool DiscoverWeapon(WeaponData weapon)
    {
        if (weapon == null)
            return false;

        foreach (BestiaryData entry in entries)
        {
            if (entry == null)
                continue;

            if (entry.Category != BestiaryCategory.Weapon)
                continue;

            if (entry.Weapon == weapon)
                return RegisterEntry(entry);
        }

        Debug.LogWarning($"El arma '{weapon.name}' no tiene ficha en el bestiario.");

        return false;
    }

    public bool DiscoverAbility(HabilidadSO ability)
    {
        if (ability == null)
            return false;

        foreach (BestiaryData entry in entries)
        {
            if (entry == null)
                continue;

            if (entry.Category != BestiaryCategory.Ability)
                continue;

            if (entry.Ability == ability)
                return RegisterEntry(entry);
        }

        Debug.LogWarning(
            $"La habilidad '{ability.name}' no tiene ficha en el bestiario.");

        return false;
    }

    private bool RegisterEntry(BestiaryData entry)
    {
        if (entry == null)
            return false;

        bool registered = SaveManager.RegisterKnownCreature(entry.EntryID);

        if (registered)
            OnBestiaryChanged?.Invoke();

        return registered;
    }

    public bool IsDiscovered(BestiaryData entry)
    {
        if (entry == null)
            return false;

        return SaveManager.DiscoverCreature(entry.EntryID);
    }

    public BestiaryData GetEntry(string entryID)
    {
        if (string.IsNullOrWhiteSpace(entryID))
            return null;

        foreach (BestiaryData entry in entries)
        {
            if (entry != null && entry.EntryID == entryID)
                return entry;
        }

        return null;
    }

    public int GetDiscoveredCount()
    {
        int count = 0;

        foreach (BestiaryData entry in entries)
        {
            if (IsDiscovered(entry))
                count++;
        }

        return count;
    }
}
