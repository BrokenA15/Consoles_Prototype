using UnityEngine;

public class RestartAchievementsButton : MonoBehaviour
{
    public void RestartAchievements()
    {
        AchievementManager manager = AchievementManager.Instance;

        if (manager == null)
        {
            Debug.LogWarning(
                "No se encontró AchievementManager para reiniciar los logros.",
                this
            );
            return;
        }

        manager.ResetAllAchievements();
    }
}
