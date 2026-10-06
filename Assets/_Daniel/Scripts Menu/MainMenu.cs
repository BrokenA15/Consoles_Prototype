using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject mainMenuPanel;
    public GameObject settingsPanel;
    public GameObject loadGamePanel;
    public GameObject colorBlindnessPanel; // <-- 1. Agregamos el nuevo panel aquí

    // --- SCENE LOADING (For your Boss Selector) ---

    public void LoadNewScene(string sceneName)
    {
        SceneManager.LoadScene("BossSelector");
    }

    // --- PANEL TOGGLING (For Settings, Load Game & Color Blindness) ---

    public void OpenSettings()
    {
        mainMenuPanel.SetActive(false);
        settingsPanel.SetActive(true);
    }

    public void OpenLoadGame()
    {
        mainMenuPanel.SetActive(false);
        loadGamePanel.SetActive(true);
    }

    // <-- 2. Nueva función para abrir el menú de Daltonismo
    public void OpenColorBlindness()
    {
        mainMenuPanel.SetActive(false);
        settingsPanel.SetActive(false); // Lo apago también por si tu botón está dentro de Settings
        colorBlindnessPanel.SetActive(true);
    }

    public void BackToMainMenu()
    {
        // <-- 3. Aseguramos que también se apague al volver al inicio
        settingsPanel.SetActive(false);
        loadGamePanel.SetActive(false);
        colorBlindnessPanel.SetActive(false);

        mainMenuPanel.SetActive(true);
    }

    // (Opcional) Si tu menú de daltonismo se abre desde "Settings", 
    // usa este botón para regresar a "Settings" en lugar del Main Menu
    public void BackToSettings()
    {
        colorBlindnessPanel.SetActive(false);
        settingsPanel.SetActive(true);
    }

    // --- QUIT GAME ---

    public void QuitGame()
    {
        Debug.Log("Game is quitting!");
        Application.Quit();
    }
}