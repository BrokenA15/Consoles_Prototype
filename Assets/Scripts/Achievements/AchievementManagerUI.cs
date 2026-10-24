using UnityEngine;

public class AchievementManagerUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform content;
    [SerializeField] private AchievementItemUI achievementItemPrefab;

    private void Start()
    {
        BuildAchievementList();
    }
    
    private void OnEnable()
    {
        if (AchievementManager.Instance != null)
        {
            BuildAchievementList();
        }
    }

    public void BuildAchievementList()
    {
        AchievementManager manager = AchievementManager.Instance;
        
        if (content == null || achievementItemPrefab == null)
        {
            return;
        }

       

        if (manager == null)
        {
            return;
        }

        for (int i = content.childCount - 1; i >= 0; i--)
        {
            Destroy(content.GetChild(i).gameObject);
        }

        foreach (AchievementData achievement in manager.Achievements)
        {
            if (achievement == null)
                continue;

            AchievementItemUI item = Instantiate(
                achievementItemPrefab,
                content
            );

            item.Setup(achievement);
        }
    }
}
