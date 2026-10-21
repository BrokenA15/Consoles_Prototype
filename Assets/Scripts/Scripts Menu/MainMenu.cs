using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.InputSystem;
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

    private Button currentActiveDefaultButton;

    private void Start()
    {
        // Restablece siempre la visibilidad del cursor al iniciar la escena para evitar que se oculte por herencia de la escena anterior
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        BackToMainMenu();
    }

    private void Update()
    {
        CheckInputDeviceSwitch();
        EnsureEventSystemHasSelection();
    }

    private void CheckInputDeviceSwitch()
    {
        if (Gamepad.current != null)
        {
            bool gamepadUsed = Gamepad.current.leftStick.ReadValue().sqrMagnitude > 0.1f ||
                                Gamepad.current.rightStick.ReadValue().sqrMagnitude > 0.1f ||
                                Gamepad.current.dpad.ReadValue().sqrMagnitude > 0.1f ||
                                IsAnyGamepadButtonPressed();

            if (gamepadUsed)
            {
                if (Cursor.visible)
                {
                    Cursor.visible = false;
                    Cursor.lockState = CursorLockMode.None;
                }
            }
        }

        if ((Mouse.current != null && Mouse.current.delta.ReadValue().sqrMagnitude > 0.05f) ||
            (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame))
        {
            if (!Cursor.visible)
            {
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;
            }
        }
    }

    private bool IsAnyGamepadButtonPressed()
    {
        if (Gamepad.current == null) return false;

        return Gamepad.current.buttonSouth.wasPressedThisFrame ||
               Gamepad.current.buttonNorth.wasPressedThisFrame ||
               Gamepad.current.buttonEast.wasPressedThisFrame ||
               Gamepad.current.buttonWest.wasPressedThisFrame ||
               Gamepad.current.leftShoulder.wasPressedThisFrame ||
               Gamepad.current.rightShoulder.wasPressedThisFrame ||
               Gamepad.current.leftTrigger.wasPressedThisFrame ||
               Gamepad.current.rightTrigger.wasPressedThisFrame ||
               Gamepad.current.selectButton.wasPressedThisFrame ||
               Gamepad.current.startButton.wasPressedThisFrame ||
               Gamepad.current.dpad.up.wasPressedThisFrame ||
               Gamepad.current.dpad.down.wasPressedThisFrame ||
               Gamepad.current.dpad.left.wasPressedThisFrame ||
               Gamepad.current.dpad.right.wasPressedThisFrame;
    }

    private void EnsureEventSystemHasSelection()
    {
        if (EventSystem.current == null) return;

        if (EventSystem.current.currentSelectedGameObject == null)
        {
            if (currentActiveDefaultButton != null && currentActiveDefaultButton.gameObject.activeInHierarchy)
            {
                EventSystem.current.SetSelectedGameObject(currentActiveDefaultButton.gameObject);
            }
        }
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
            currentActiveDefaultButton = FirstSelectedSettingsButton;
            StartCoroutine(SetSelectedButtonDelayed(FirstSelectedSettingsButton));
        }
    }

    public void OpenLoadGame()
    {
        if (MainMenuPanel != null) MainMenuPanel.SetActive(false);
        if (LoadGamePanel != null)
        {
            LoadGamePanel.SetActive(true);
            currentActiveDefaultButton = FirstSelectedLoadGameButton;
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
            currentActiveDefaultButton = FirstSelectedColorBlindnessButton;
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
            currentActiveDefaultButton = FirstSelectedMainMenuButton;
            StartCoroutine(SetSelectedButtonDelayed(FirstSelectedMainMenuButton));
        }
    }

    public void BackToSettings()
    {
        if (ColorBlindnessPanel != null) ColorBlindnessPanel.SetActive(false);
        if (SettingsPanel != null)
        {
            SettingsPanel.SetActive(true);
            currentActiveDefaultButton = FirstSelectedSettingsButton;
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