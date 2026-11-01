using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem.Utilities;
using System;

public class MainMenuController : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject MainMenuPanel;
    public GameObject SettingsPanel;
    public GameObject LoadGamePanel;
    public GameObject ColorBlindnessPanel;
    public GameObject AchievementsPanel;
    public GameObject ControlRebindingPanel;

    [Header("First Selected Buttons")]
    [SerializeField] private Button FirstSelectedMainMenuButton;
    [SerializeField] private Button FirstSelectedSettingsButton;
    [SerializeField] private Button FirstSelectedLoadGameButton;
    [SerializeField] private Button FirstSelectedColorBlindnessButton;
    [SerializeField] private Button FirstSelectedAchievementsButton;
    [SerializeField] private Button FirstSelectedControlRebindingButton;

    private Selectable currentActiveDefaultButton;
    private bool gamepadActivityDetected = false;
    private System.IDisposable buttonPressSubscription;
    private GameObject lastSelectedObject;

    private void OnEnable()
    {
        buttonPressSubscription = InputSystem.onAnyButtonPress.Call(ctrl => OnAnyControllerInput(ctrl));
    }

    private void OnDisable()
    {
        buttonPressSubscription?.Dispose();
    }

    private void OnAnyControllerInput(InputControl control)
    {
        if (control.device is Gamepad)
        {
            gamepadActivityDetected = true;
        }
    }

    private void Start()
    {
        AudioManager.instance.PlayMusic("Menu");
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        AssignClickSounds();

        SetupCircularNavigation(MainMenuPanel);
        SetupCircularNavigation(SettingsPanel);
        SetupCircularNavigation(LoadGamePanel);
        SetupCircularNavigation(ColorBlindnessPanel);
        SetupCircularNavigation(AchievementsPanel);
        SetupCircularNavigation(ControlRebindingPanel);

        // Fuerza el estado inicial sin transición
        if (SettingsPanel != null) SettingsPanel.SetActive(false);
        if (LoadGamePanel != null) LoadGamePanel.SetActive(false);
        if (AchievementsPanel != null) AchievementsPanel.SetActive(false);
        if (ColorBlindnessPanel != null) ColorBlindnessPanel.SetActive(false);
        if (ControlRebindingPanel != null) ControlRebindingPanel.SetActive(false);

        if (MainMenuPanel != null)
        {
            MainMenuPanel.SetActive(true);
            currentActiveDefaultButton = FirstSelectedMainMenuButton;
            StartCoroutine(SetSelectedSelectableDelayed(FirstSelectedMainMenuButton));
        }
    }

    private void Update()
    {
        // Bloquea input durante la transición
        if (TransitionManager.Instance != null && TransitionManager.Instance.IsTransitioning) return;

        CheckInputDeviceSwitch();
        EnsureEventSystemHasSelection();
        CheckForSelectionChange();
        ProcessBackNavigation();
    }

    private void AssignClickSounds()
    {
        Button[] allButtons = GetComponentsInChildren<Button>(true);
        foreach (Button btn in allButtons)
        {
            btn.onClick.AddListener(() =>
            {
                if (AudioManager.instance != null)
                {
                    AudioManager.instance.PlayUiClick();
                }
            });
        }
    }

    private void CheckForSelectionChange()
    {
        if (EventSystem.current == null) return;

        GameObject currentSelected = EventSystem.current.currentSelectedGameObject;
        if (currentSelected != null && currentSelected != lastSelectedObject)
        {
            if (lastSelectedObject != null && AudioManager.instance != null)
            {
                AudioManager.instance.PlayUiHover();
            }
            lastSelectedObject = currentSelected;
        }
    }

    private void ProcessBackNavigation()
    {
        bool backPressed = (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) ||
                           (Gamepad.current != null && Gamepad.current.buttonEast.wasPressedThisFrame);

        if (backPressed)
        {
            if ((ColorBlindnessPanel != null && ColorBlindnessPanel.activeInHierarchy) ||
                (ControlRebindingPanel != null && ControlRebindingPanel.activeInHierarchy))
            {
                BackToSettings();
            }
            else if ((SettingsPanel != null && SettingsPanel.activeInHierarchy) ||
                     (LoadGamePanel != null && LoadGamePanel.activeInHierarchy) ||
                     (AchievementsPanel != null && AchievementsPanel.activeInHierarchy))
            {
                BackToMainMenu();
            }
        }
    }

    private void CheckInputDeviceSwitch()
    {
        if (Gamepad.current != null)
        {
            bool gamepadUsed = Gamepad.current.leftStick.ReadValue().sqrMagnitude > 0.1f ||
                                Gamepad.current.rightStick.ReadValue().sqrMagnitude > 0.1f ||
                                Gamepad.current.dpad.ReadValue().sqrMagnitude > 0.1f ||
                                gamepadActivityDetected;

            if (gamepadUsed)
            {
                if (Cursor.visible)
                {
                    Cursor.visible = false;
                    Cursor.lockState = CursorLockMode.None;
                }
            }
        }

        gamepadActivityDetected = false;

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

    public void SetupCircularNavigation(GameObject panel)
    {
        if (panel == null) return;

        Selectable[] allSelectables = panel.GetComponentsInChildren<Selectable>(true);
        List<Selectable> validSelectables = new List<Selectable>();

        for (int i = 0; i < allSelectables.Length; i++)
        {
            if (allSelectables[i].GetComponentInParent<LanguageCarousel>() != null) continue;

            if (allSelectables[i].interactable && allSelectables[i].gameObject.activeInHierarchy)
            {
                validSelectables.Add(allSelectables[i]);
            }
        }

        if (validSelectables.Count <= 1) return;

        validSelectables.Sort((a, b) => b.transform.position.y.CompareTo(a.transform.position.y));

        for (int i = 0; i < validSelectables.Count; i++)
        {
            Selectable current = validSelectables[i];

            Selectable defaultLeft = current.FindSelectableOnLeft();
            Selectable defaultRight = current.FindSelectableOnRight();

            Navigation nav = current.navigation;
            nav.mode = Navigation.Mode.Explicit;

            nav.selectOnUp = (i == 0) ? validSelectables[validSelectables.Count - 1] : validSelectables[i - 1];
            nav.selectOnDown = (i == validSelectables.Count - 1) ? validSelectables[0] : validSelectables[i + 1];

            nav.selectOnLeft = defaultLeft;
            nav.selectOnRight = defaultRight;

            current.navigation = nav;
        }
    }

    public void LoadNewScene(string sceneName)
    {
        TransitionManager.Instance.PlayTransition(() =>
        {
            SceneManager.LoadScene("BossSelector");
        });
    }

    public void OpenSettings()
    {
        TransitionManager.Instance.PlayTransition(
            onMidTransition: () =>
            {
                if (MainMenuPanel != null) MainMenuPanel.SetActive(false);
                if (SettingsPanel != null) SettingsPanel.SetActive(true);
            },
            onTransitionEnd: () =>
            {
                currentActiveDefaultButton = FirstSelectedSettingsButton;
                StartCoroutine(SetSelectedSelectableDelayed(FirstSelectedSettingsButton));
            }
        );
    }

    public void OpenLoadGame()
    {
        TransitionManager.Instance.PlayTransition(
            onMidTransition: () =>
            {
                if (MainMenuPanel != null) MainMenuPanel.SetActive(false);
                if (LoadGamePanel != null) LoadGamePanel.SetActive(true);
            },
            onTransitionEnd: () =>
            {
                currentActiveDefaultButton = FirstSelectedLoadGameButton;
                StartCoroutine(SetSelectedSelectableDelayed(FirstSelectedLoadGameButton));
            }
        );
    }

    public void OpenColorBlindness()
    {
        TransitionManager.Instance.PlayTransition(
            onMidTransition: () =>
            {
                if (MainMenuPanel != null) MainMenuPanel.SetActive(false);
                if (SettingsPanel != null) SettingsPanel.SetActive(false);
                if (ColorBlindnessPanel != null) ColorBlindnessPanel.SetActive(true);
            },
            onTransitionEnd: () =>
            {
                currentActiveDefaultButton = FirstSelectedColorBlindnessButton;
                StartCoroutine(SetSelectedSelectableDelayed(FirstSelectedColorBlindnessButton));
            }
        );
    }

    public void OpenControlRebinding()
    {
        TransitionManager.Instance.PlayTransition(
            onMidTransition: () =>
            {
                if (MainMenuPanel != null) MainMenuPanel.SetActive(false);
                if (SettingsPanel != null) SettingsPanel.SetActive(false);
                if (ControlRebindingPanel != null) ControlRebindingPanel.SetActive(true);
            },
            onTransitionEnd: () =>
            {
                currentActiveDefaultButton = FirstSelectedControlRebindingButton;
                StartCoroutine(SetSelectedSelectableDelayed(FirstSelectedControlRebindingButton));
            }
        );
    }

    public void OpenAchievements()
    {
        TransitionManager.Instance.PlayTransition(
            onMidTransition: () =>
            {
                if (MainMenuPanel != null) MainMenuPanel.SetActive(false);
                if (AchievementsPanel != null) AchievementsPanel.SetActive(true);
            },
            onTransitionEnd: () =>
            {
                currentActiveDefaultButton = FirstSelectedAchievementsButton;
                StartCoroutine(SetSelectedSelectableDelayed(FirstSelectedAchievementsButton));
            }
        );
    }

    public void BackToMainMenu()
    {
        TransitionManager.Instance.PlayTransition(
            onMidTransition: () =>
            {
                if (SettingsPanel != null) SettingsPanel.SetActive(false);
                if (LoadGamePanel != null) LoadGamePanel.SetActive(false);
                if (AchievementsPanel != null) AchievementsPanel.SetActive(false);
                if (ColorBlindnessPanel != null) ColorBlindnessPanel.SetActive(false);
                if (ControlRebindingPanel != null) ControlRebindingPanel.SetActive(false);
                if (MainMenuPanel != null) MainMenuPanel.SetActive(true);
            },
            onTransitionEnd: () =>
            {
                currentActiveDefaultButton = FirstSelectedMainMenuButton;
                StartCoroutine(SetSelectedSelectableDelayed(FirstSelectedMainMenuButton));
            }
        );
    }

    public void BackToSettings()
    {
        TransitionManager.Instance.PlayTransition(
            onMidTransition: () =>
            {
                if (ColorBlindnessPanel != null) ColorBlindnessPanel.SetActive(false);
                if (ControlRebindingPanel != null) ControlRebindingPanel.SetActive(false);
                if (SettingsPanel != null) SettingsPanel.SetActive(true);
            },
            onTransitionEnd: () =>
            {
                currentActiveDefaultButton = FirstSelectedSettingsButton;
                StartCoroutine(SetSelectedSelectableDelayed(FirstSelectedSettingsButton));
            }
        );
    }

    public void QuitGame()
    {
        TransitionManager.Instance.PlayTransition(() =>
        {
            Application.Quit();
        });
    }

    private IEnumerator SetSelectedSelectableDelayed(Selectable targetSelectable)
    {
        yield return null;

        if (targetSelectable != null && EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(targetSelectable.gameObject);
        }
    }
}