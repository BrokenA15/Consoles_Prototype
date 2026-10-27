using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Localization;

public class AchievementItemUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Image achievementIcon;
    [SerializeField] private TMP_Text achievementName;
    [SerializeField] private TMP_Text achievementDescription;
    
    [Header("Localization")]
    [SerializeField] private string localizationTableName;
    
    [Header("Locked Panel")]
    [SerializeField] private GameObject lockedPanel;
    private AchievementData _currentAchievement;
    private LocalizedString _localizedName;
    private LocalizedString _localizedDescription;

    public void Setup(AchievementData data)
    {
        if (data == null)
            return;

        _currentAchievement = data;

        if (achievementIcon != null)
        {
            achievementIcon.sprite = data.Icon;
            achievementIcon.enabled = data.Icon != null;
        }

        RefreshLocalizedTexts();
        RefreshLockState();
        
    }
    
    private void OnEnable()
    {
        AchievementManager manager = AchievementManager.Instance;

        if (manager != null)
        {
            manager.OnAchievementUnlocked += OnAchievementUnlocked;
            manager.OnAchievementsReset += RefreshLockState;
        }
        RefreshLocalizedTexts();
        RefreshLockState();
    }

    private void OnDisable()
    {
        UnsubscribeLocalizedTexts();
        AchievementManager manager = AchievementManager.Instance;

        if (manager != null)
        {
            manager.OnAchievementUnlocked -= OnAchievementUnlocked;
            manager.OnAchievementsReset -= RefreshLockState;
        }
    }
    
      private void RefreshLocalizedTexts()
    {
        UnsubscribeLocalizedTexts();

        if (_currentAchievement == null)
            return;

        if (string.IsNullOrWhiteSpace(localizationTableName))
        {
            ShowOriginalTexts();
            return;
        }

        if (achievementName != null)
        {
            string nameKey = _currentAchievement.AchievementName;
            if (!string.IsNullOrWhiteSpace(nameKey))
            {
                _localizedName = new LocalizedString(
                    localizationTableName, nameKey);

                _localizedName.StringChanged += UpdateAchievementName;
                _localizedName.RefreshString();
            }
            else
            {
                achievementName.text = string.Empty;
            }
        }

        if (achievementDescription != null)
        {
            string descriptionKey = _currentAchievement.Description;
            if (!string.IsNullOrWhiteSpace(descriptionKey))
            {
                _localizedDescription = new LocalizedString(
                    localizationTableName, descriptionKey);

                _localizedDescription.StringChanged += UpdateAchievementDescription;
                _localizedDescription.RefreshString();
            }
            else
            {
                achievementDescription.text = string.Empty;
            }
        }
    }

    private void UpdateAchievementName(string localizedText)
    {
        if (achievementName != null)
            achievementName.text = localizedText;
    }

    private void UpdateAchievementDescription(string localizedText)
    {
        if (achievementDescription != null)
            achievementDescription.text = localizedText;
    }

    private void ShowOriginalTexts()
    {
        if (achievementName != null)
        {
            achievementName.text = _currentAchievement.AchievementName;
        }

        if (achievementDescription != null)
        {
            achievementDescription.text = _currentAchievement.Description;
        }
    }

    private void UnsubscribeLocalizedTexts()
    {
        if (_localizedName != null)
        {
            _localizedName.StringChanged -= UpdateAchievementName;
            _localizedName = null;
        }

        if (_localizedDescription != null)
        {
            _localizedDescription.StringChanged -= UpdateAchievementDescription;
            _localizedDescription = null;
        }
    }

    private void OnAchievementUnlocked(AchievementData achievement)
    {
        if (achievement == null || _currentAchievement == null)
            return;

        if (achievement.AchievementId == _currentAchievement.AchievementId)
        {
            RefreshLockState();
        }
    }

    private void RefreshLockState()
    {
        if (lockedPanel == null || _currentAchievement == null)
            return;

        AchievementManager manager = AchievementManager.Instance;

        if (manager == null)
            return;

        bool isUnlocked = manager.IsAchievementUnlocked(
            _currentAchievement.AchievementId
        );

        lockedPanel.SetActive(!isUnlocked);
    }
}
