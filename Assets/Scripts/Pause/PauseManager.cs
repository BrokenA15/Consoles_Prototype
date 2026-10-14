using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PauseManager : MonoBehaviour
{
    public static PauseManager Instance { get; private set; }

    [SerializeField]
    private InputActionReference pauseAction;
    public bool IsPaused { get; private set; }

    [SerializeField] private GameObject pauseCanvas; // El objeto HUD o Pause Panel principal
    [SerializeField] private GameObject[] mainPauseButtons; // Arrastra aquí los GameObjects de los botones principales (Resume, Restart, Settings, MainMenu, Controles)
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject controlsPanel;
    [SerializeField] private string mainMenuSceneName = "MainMenu";
    [SerializeField] private string bossSelectorSceneName = "BossSelector";
    [SerializeField] private Button firstSelectedPauseButton;
    [SerializeField] private Button firstSelectedSettingsButton;
    [SerializeField] private Button firstSelectedControlsButton;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (pauseCanvas != null)
        {
            pauseCanvas.SetActive(false);
        }
    }

    private void OnEnable()
    {
        if (pauseAction != null && pauseAction.action != null)
        {
            pauseAction.action.Enable();
            pauseAction.action.started += OnPausePressed;
        }
    }

    private void OnDisable()
    {
        if (pauseAction != null && pauseAction.action != null)
        {
            pauseAction.action.started -= OnPausePressed;
            pauseAction.action.Disable();
        }
    }

    private void OnPausePressed(InputAction.CallbackContext context)
    {
        TogglePause();
    }

    public void TogglePause()
    {
        if (IsPaused)
        {
            ResumeGame();
        }
        else
        {
            PauseGame();
        }
    }

    public void PauseGame()
    {
        if (IsPaused)
            return;

        IsPaused = true;

        if (pauseCanvas != null)
        {
            pauseCanvas.SetActive(true);
        }

        SetMainButtonsActive(true);

        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }

        if (controlsPanel != null)
        {
            controlsPanel.SetActive(false);
        }

        if (firstSelectedPauseButton != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(firstSelectedPauseButton.gameObject);
        }
    }

    public void PauseGameWithoutMenu()
    {
        if (IsPaused)
            return;

        IsPaused = true;
    }

    public void ResumeGame()
    {
        if (!IsPaused)
            return;

        IsPaused = false;

        if (pauseCanvas != null)
        {
            pauseCanvas.SetActive(false);
        }
    }

    public void OpenSettings()
    {
        SetMainButtonsActive(false);

        if (settingsPanel != null)
        {
            settingsPanel.SetActive(true);

            if (firstSelectedSettingsButton != null)
            {
                EventSystem.current.SetSelectedGameObject(null);
                EventSystem.current.SetSelectedGameObject(firstSelectedSettingsButton.gameObject);
            }
        }
    }

    public void CloseSettings()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }

        SetMainButtonsActive(true);

        if (firstSelectedPauseButton != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(firstSelectedPauseButton.gameObject);
        }
    }

    public void OpenControls()
    {
        SetMainButtonsActive(false);

        if (controlsPanel != null)
        {
            controlsPanel.SetActive(true);

            if (firstSelectedControlsButton != null)
            {
                EventSystem.current.SetSelectedGameObject(null);
                EventSystem.current.SetSelectedGameObject(firstSelectedControlsButton.gameObject);
            }
        }
    }

    public void CloseControls()
    {
        if (controlsPanel != null)
        {
            controlsPanel.SetActive(false);
        }

        SetMainButtonsActive(true);

        if (firstSelectedPauseButton != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(firstSelectedPauseButton.gameObject);
        }
    }

    private void SetMainButtonsActive(bool isActive)
    {
        if (mainPauseButtons == null) return;

        foreach (GameObject buttonObj in mainPauseButtons)
        {
            if (buttonObj != null)
            {
                buttonObj.SetActive(isActive);
            }
        }
    }

    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void LoadMainMenu()
    {
        SceneManager.LoadScene(mainMenuSceneName);
    }

    public void LoadBossSelector()
    {
        SceneManager.LoadScene(bossSelectorSceneName);
    }
}