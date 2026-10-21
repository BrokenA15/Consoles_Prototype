using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections;

public class MainMenuController : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject MainMenuPanel;
    public GameObject SettingsPanel;
    public GameObject LoadGamePanel;
    public GameObject ColorBlindnessPanel;
    public GameObject AchievementsPanel;

    [Header("First Selected Buttons")]
    [SerializeField] private Button FirstSelectedMainMenuButton;
    [SerializeField] private Button FirstSelectedSettingsButton;
    [SerializeField] private Button FirstSelectedLoadGameButton;
    [SerializeField] private Button FirstSelectedColorBlindnessButton;
    [SerializeField] private Button FirstSelectedAchievementsButton;

    private void Start()
    {
        BackToMainMenu();
    }

    public void LoadNewScene(string sceneName)
    {
        SceneManager.LoadScene("BossSelector");
    }

    public void OpenSettings()
    {
        if (MainMenuPanel != null) MainMenuPanel.SetActive(false);
        if (SettingsPanel != null)
        {
            SettingsPanel.SetActive(true);
            StartCoroutine(SetSelectedButtonDelayed(FirstSelectedSettingsButton));
        }
    }

    public void OpenLoadGame()
    {
        if (MainMenuPanel != null) MainMenuPanel.SetActive(false);
        if (LoadGamePanel != null)
        {
            LoadGamePanel.SetActive(true);
            StartCoroutine(SetSelectedButtonDelayed(FirstSelectedLoadGameButton));
        }
    }

    public void OpenColorBlindness()
    {
        if (MainMenuPanel != null) MainMenuPanel.SetActive(false);
        if (SettingsPanel != null) SettingsPanel.SetActive(false);
        if (ColorBlindnessPanel != null)
        {
            ColorBlindnessPanel.SetActive(true);
            StartCoroutine(SetSelectedButtonDelayed(FirstSelectedColorBlindnessButton));
        }
    }

    public void OpenAchievements()
    {
        if (MainMenuPanel != null) MainMenuPanel.SetActive(false);
        if (AchievementsPanel != null)
        {
            AchievementsPanel.SetActive(true);
            StartCoroutine(SetSelectedButtonDelayed(FirstSelectedAchievementsButton));
        }
    }

    public void BackToMainMenu()
    {
        if (SettingsPanel != null) SettingsPanel.SetActive(false);
        if (LoadGamePanel != null) LoadGamePanel.SetActive(false);
        if (AchievementsPanel != null) AchievementsPanel.SetActive(false);
        if (ColorBlindnessPanel != null) ColorBlindnessPanel.SetActive(false);

        if (MainMenuPanel != null)
        {
            MainMenuPanel.SetActive(true);
            StartCoroutine(SetSelectedButtonDelayed(FirstSelectedMainMenuButton));
        }
    }

    public void BackToSettings()
    {
        if (ColorBlindnessPanel != null) ColorBlindnessPanel.SetActive(false);
        if (SettingsPanel != null)
        {
            SettingsPanel.SetActive(true);
            StartCoroutine(SetSelectedButtonDelayed(FirstSelectedSettingsButton));
        }
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    private IEnumerator SetSelectedButtonDelayed(Button targetButton)
    {
        yield return null;

        if (targetButton != null && EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(targetButton.gameObject);
        }
    }
}