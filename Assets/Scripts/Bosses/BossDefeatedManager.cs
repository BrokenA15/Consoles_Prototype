
using System;
using UnityEngine;

public class BossDefeatedManager : MonoBehaviour
{
    [Serializable]
    public class BossDefeatedEntry
    {
        [Tooltip("Identificador único del jefe, por ejemplo BossCrab")]
        public string bossID;

        [Tooltip("Texto DEFEATED de este jefe")]
        public GameObject defeatedText;
    }

    [Header("Jefes")]
    [SerializeField] private BossDefeatedEntry[] bosses;

    private void OnEnable()
    {
        RefreshDefeatedTexts();
    }

    // =========================================================
    // GUARDAR DERROTA
    // =========================================================

    public static void RegisterDefeat(string bossID)
    {
        SaveManager.GuardarJefeDerrotado(bossID);
    }

    // =========================================================
    // CONSULTAR DERROTA
    // =========================================================

    public static bool IsBossDefeated(string bossID)
    {
        return SaveManager.JefeDerrotado(bossID);
    }

    // =========================================================
    // ACTUALIZAR TEXTOS DE LA SELECCIÓN DE JEFES
    // =========================================================

    public void RefreshDefeatedTexts()
    {
        if (bosses == null)
            return;

        foreach (BossDefeatedEntry boss in bosses)
        {
            if (boss == null || boss.defeatedText == null)
                continue;

            boss.defeatedText.SetActive(
                IsBossDefeated(boss.bossID)
            );
        }
    }

    // =========================================================
    // BORRAR PROGRESO DE JEFES DE LA PARTIDA ACTUAL
    // =========================================================

    public void ClearAllDefeats()
    {
        if (SaveManager.slotActual < 1 ||
            SaveManager.slotActual > 3)
        {
            Debug.LogWarning(
                "No hay una partida seleccionada para borrar el progreso."
            );
            return;
        }

        foreach (BossDefeatedEntry boss in bosses)
        {
            if (boss == null || string.IsNullOrEmpty(boss.bossID))
                continue;

            string key =
                $"Slot{SaveManager.slotActual}_{boss.bossID}_Defeated";

            PlayerPrefs.DeleteKey(key);
        }

        PlayerPrefs.Save();
        RefreshDefeatedTexts();
    }
}
