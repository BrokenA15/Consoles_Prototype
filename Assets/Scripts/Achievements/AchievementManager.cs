using System;
using System.Collections.Generic;
using UnityEngine;

public class AchievementManager : MonoBehaviour
{
     public static AchievementManager Instance { get; private set; }

    private const string SaveKeyPrefix = "Achievement_";

    [Header("Achievement Database")]
    [SerializeField] private List<AchievementData> achievements = new();

    public event Action<AchievementData> OnAchievementUnlocked;

    public IReadOnlyList<AchievementData> Achievements => achievements;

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
    
    public bool UnlockAchievement(AchievementData achievement)
    {
        if (achievement == null)
        {
            Debug.LogWarning("No se puede desbloquear un logro nulo.", this);

            return false;
        }

        if (string.IsNullOrWhiteSpace(achievement.AchievementId))
        {
            Debug.LogWarning($"El logro '{achievement.name}' no tiene un ID válido.", achievement);

            return false;
        }

        if (!ContainsAchievement(achievement.AchievementId))
        {
            Debug.LogWarning($"El logro '{achievement.AchievementId}' " 
                             + "no está registrado en AchievementManager.", achievement);

            return false;
        }

        string saveKey = GetSaveKey(achievement.AchievementId);

        if (PlayerPrefs.GetInt(saveKey, 0) == 1)
        {
            return false;
        }

        PlayerPrefs.SetInt(saveKey, 1);
        PlayerPrefs.Save();

        Debug.Log($"Logro desbloqueado: {achievement.AchievementName}", achievement);

        OnAchievementUnlocked?.Invoke(achievement);

        return true;
    }
    
    public bool UnlockAchievement(string achievementId)
    {
        AchievementData achievement = GetAchievement(achievementId);

        if (achievement == null)
        {
            Debug.LogWarning(
                $"No se encontró el logro con ID '{achievementId}'.",
                this
            );

            return false;
        }

        return UnlockAchievement(achievement);
    }

 
    public bool IsAchievementUnlocked(string achievementId)
    {
        if (string.IsNullOrWhiteSpace(achievementId))
        {
            return false;
        }

        return PlayerPrefs.GetInt(GetSaveKey(achievementId), 0) == 1;
    }
    
    public bool IsAchievementUnlocked(AchievementData achievement)
    {
        return achievement != null && IsAchievementUnlocked(achievement.AchievementId);
    }
    
    public AchievementData GetAchievement(string achievementId)
    {
        if (string.IsNullOrWhiteSpace(achievementId))
        {
            return null;
        }

        foreach (AchievementData achievement in achievements)
        {
            if (achievement != null && achievement.AchievementId == achievementId)
            {
                return achievement;
            }
        }

        return null;
    }
    
    public List<AchievementData> GetUnlockedAchievements()
    {
        List<AchievementData> unlockedAchievements = new();

        foreach (AchievementData achievement in achievements)
        {
            if (achievement != null &&
                IsAchievementUnlocked(achievement))
            {
                unlockedAchievements.Add(achievement);
            }
        }

        return unlockedAchievements;
    }
    
    public int GetUnlockedAchievementCount()
    {
        int count = 0;

        foreach (AchievementData achievement in achievements)
        {
            if (achievement != null &&
                IsAchievementUnlocked(achievement))
            {
                count++;
            }
        }

        return count;
    }

    private bool ContainsAchievement(string achievementId)
    {
        return GetAchievement(achievementId) != null;
    }

    private string GetSaveKey(string achievementId)
    {
        return SaveKeyPrefix + achievementId;
    }

    private void OnValidate()
    {
        HashSet<string> registeredIds = new();

        foreach (AchievementData achievement in achievements)
        {
            if (achievement == null)
            {
                continue;
            }

            string id = achievement.AchievementId;

            if (string.IsNullOrWhiteSpace(id))
            {
                Debug.LogWarning($"El asset '{achievement.name}' no tiene un ID.", achievement);
                continue;
            }

            if (!registeredIds.Add(id))
            {
                Debug.LogWarning($"ID de logro duplicado en el catálogo: '{id}'.", achievement);
            }
        }
    }

    public void ResetAllAchievements()
    {
        foreach (AchievementData achievement in achievements)
        {
            if (achievement == null)
                continue;

            string key = "Achievement_" + achievement.AchievementId;
            PlayerPrefs.DeleteKey(key);
        }

        PlayerPrefs.Save();

    }
}
