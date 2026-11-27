using UnityEngine;

public class RestartAchievementsButton : MonoBehaviour
{
    public void RestartAchievements()
    {
        AchievementManager manager = AchievementManager.Instance;
        manager.ResetAllAchievements();
    }
}
