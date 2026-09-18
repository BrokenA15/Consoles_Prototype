using UnityEngine;
using UnityEngine.SceneManagement; // Crucial for changing scenes!

public class MainMenuController : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject mainMenuPanel;
    public GameObject settingsPanel;
    public GameObject loadGamePanel; // This is your 'LoadGameScreen' from the image

    // --- SCENE LOADING (For your Boss Selector) ---
    
    public void LoadNewScene(string sceneName) // You wouldn't technically need the (string sceneName) here anymore if you hardcode it
    {
        // The quotation marks tell C# this is a text name, not a variable
        SceneManager.LoadScene("BossSelector");
    }

    // --- PANEL TOGGLING (For Settings & Load Game) ---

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

    public void BackToMainMenu()
    {
        // Closes both panels just to be safe, and turns the main menu back on
        settingsPanel.SetActive(false);
        loadGamePanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }

    // --- QUIT GAME ---

    public void QuitGame()
    {
        Debug.Log("Game is quitting!"); 
        Application.Quit(); 
    }
}