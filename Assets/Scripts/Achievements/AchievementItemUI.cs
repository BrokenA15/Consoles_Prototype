using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AchievementItemUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Image achievementIcon;
    [SerializeField] private TMP_Text achievementName;
    [SerializeField] private TMP_Text achievementDescription;
    [Header("Locked Panel")]
    [SerializeField] private GameObject lockedPanel;
    private AchievementData currentAchievement;
    
    public void Setup(AchievementData data)
    {
        if (data == null)
            return;

        currentAchievement = data;

        if (achievementIcon != null)
        {
            achievementIcon.sprite = data.Icon;
            achievementIcon.enabled = data.Icon != null;
        }

        if (achievementName != null)
        {
            achievementName.text = data.AchievementName;
        }

        if (achievementDescription != null)
        {
            achievementDescription.text = data.Description;
        }
       
        RefreshLockState();
    }
    
    private void OnEnable()
    {
        AchievementManager manager = AchievementManager.Instance;

        if (manager == null)
            return;

        manager.OnAchievementUnlocked += OnAchievementUnlocked;
        manager.OnAchievementsReset += RefreshLockState;

        RefreshLockState();
    }

    private void OnDisable()
    {
        AchievementManager manager = AchievementManager.Instance;

        if (manager == null)
            return;

        manager.OnAchievementUnlocked -= OnAchievementUnlocked;
        manager.OnAchievementsReset -= RefreshLockState;
    }

    private void OnAchievementUnlocked(AchievementData achievement)
    {
        if (achievement == null || currentAchievement == null)
            return;

        if (achievement.AchievementId == currentAchievement.AchievementId)
        {
            RefreshLockState();
        }
    }

    private void RefreshLockState()
    {
        if (lockedPanel == null || currentAchievement == null)
            return;

        AchievementManager manager = AchievementManager.Instance;

        if (manager == null)
            return;

        bool isUnlocked = manager.IsAchievementUnlocked(
            currentAchievement.AchievementId
        );

        lockedPanel.SetActive(!isUnlocked);
    }
}
