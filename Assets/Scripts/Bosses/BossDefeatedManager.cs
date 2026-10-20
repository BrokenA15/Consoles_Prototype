
using System;
using UnityEngine;

public class BossDefeatedManager : MonoBehaviour
{
    [Serializable]
    public class BossDefeatedEntry
    {
        [Tooltip("Clave de PlayerPrefs asociada al jefe")]
        public string playerPrefsKey;

        [Tooltip("Texto DEFEATED de este jefe")]
        public GameObject defeatedText;
    }

    [Header("Jefes")]
    [SerializeField] private BossDefeatedEntry[] bosses;

    private void OnEnable()
    {
        RefreshDefeatedTexts();
    }

    public static void RegisterDefeat(string playerPrefsKey)
    {
        if (string.IsNullOrEmpty(playerPrefsKey))
            return;

        PlayerPrefs.SetInt(playerPrefsKey, 1);
        PlayerPrefs.Save();
    }

    public static bool IsBossDefeated(string playerPrefsKey)
    {
        if (string.IsNullOrEmpty(playerPrefsKey))
            return false;

        return PlayerPrefs.GetInt(playerPrefsKey, 0) == 1;
    }

    public void RefreshDefeatedTexts()
    {
        if (bosses == null)
            return;

        foreach (BossDefeatedEntry boss in bosses)
        {
            if (boss == null || boss.defeatedText == null)
                continue;

            boss.defeatedText.SetActive(
                IsBossDefeated(boss.playerPrefsKey)
            );
        }
    }

    public void ClearAllDefeats()
    {
        if (bosses == null)
            return;

        foreach (BossDefeatedEntry boss in bosses)
        {
            if (boss == null ||
                string.IsNullOrEmpty(boss.playerPrefsKey))
                continue;

            PlayerPrefs.DeleteKey(boss.playerPrefsKey);
        }

        PlayerPrefs.Save();
        RefreshDefeatedTexts();
    }
}
