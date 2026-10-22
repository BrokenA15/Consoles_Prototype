using UnityEngine;

public enum AchievementCategory
{
    General,
    Bosses,
    Combat,
    Progression,
    Challenges,
    Secrets
}

[CreateAssetMenu(
    fileName = "Achievement_New", 
    menuName = "Achievements/Achievement Data" 
    )]
public class AchievementData : ScriptableObject
{
    [Header("Identification")]
    [SerializeField] private string achievementId;

    [Header("Display")]
    [SerializeField] private string achievementName;
    
    [TextArea(2, 5)]
    [SerializeField] private string description;

    [SerializeField] private Sprite icon;

    [Header("Classification")]
    [SerializeField] private AchievementCategory category;

    [SerializeField] private bool isSecret;

    public string AchievementId => achievementId;
    public string AchievementName => achievementName;
    public string Description => description;
    public Sprite Icon => icon;
    public AchievementCategory Category => category;
    public bool IsSecret => isSecret;
    
    private void OnValidate()
    {
        if (string.IsNullOrWhiteSpace(achievementId))
        {
            Debug.LogWarning($"El logro '{name}' no tiene un ID asignado.", this);
        }
    }
}
