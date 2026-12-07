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
    public GameObject CreditsPanel; // Nuevo panel de créditos

    [Header("First Selected Buttons")]
    [SerializeField] private Button FirstSelectedMainMenuButton;
    [SerializeField] private Button FirstSelectedSettingsButton;
    [SerializeField] private Button FirstSelectedLoadGameButton;
    [SerializeField] private Button FirstSelectedColorBlindnessButton;
    [SerializeField] private Button FirstSelectedAchievementsButton;
    [SerializeField] private Button FirstSelectedControlRebindingButton;
    [SerializeField] private Button FirstSelectedCreditsButton; // Nuevo botón inicial de créditos

    [Header("Security Settings")]
    [Tooltip("Tiempo de retraso en segundos al cargar la escena antes de aceptar inputs.")]
    [SerializeField] private float inputDelayOnStart = 0.5f;

    private Selectable _currentActiveDefaultButton;
    private bool _gamepadActivityDetected = false;
    private System.IDisposable _buttonPressSubscription;
    private GameObject _lastSelectedObject;
    private bool _isInputBlocked = true; // Empieza bloqueado

    private void OnEnable()
    {
        _buttonPressSubscription = InputSystem.onAnyButtonPress.Call(ctrl => OnAnyControllerInput(ctrl));
    }

    private void OnDisable()
    {
        _buttonPressSubscription?.Dispose();
    }

    private void OnAnyControllerInput(InputControl control)
    {
        if (control.device is Gamepad)
        {
            _gamepadActivityDetected = true;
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
        SetupCircularNavigation(CreditsPanel); // Configuración del nuevo panel

        if (SettingsPanel != null) SettingsPanel.SetActive(false);
        if (LoadGamePanel != null) LoadGamePanel.SetActive(false);
        if (AchievementsPanel != null) AchievementsPanel.SetActive(false);
        if (ColorBlindnessPanel != null) ColorBlindnessPanel.SetActive(false);
        if (ControlRebindingPanel != null) ControlRebindingPanel.SetActive(false);
        if (CreditsPanel != null) CreditsPanel.SetActive(false); // Apagar al inicio

        if (MainMenuPanel != null)
        {
            MainMenuPanel.SetActive(true);
            _currentActiveDefaultButton = FirstSelectedMainMenuButton;
            // No seleccionamos el botón inmediatamente. Lo haremos después del retraso.
        }

        if (EventSystem.current != null)
        {
            EventSystem.current.sendNavigationEvents = false; // Desactivar navegación momentáneamente
        }

        StartCoroutine(EnableInputAfterDelay());
    }

    private IEnumerator EnableInputAfterDelay()
    {
        yield return new WaitForSeconds(inputDelayOnStart);

        _isInputBlocked = false;

        if (EventSystem.current != null)
        {
            EventSystem.current.sendNavigationEvents = true; // Reactivar navegación
        }

        // Ahora sí, seleccionamos el botón inicial de forma segura
        StartCoroutine(SetSelectedSelectableDelayed(FirstSelectedMainMenuButton));
    }

    private void Update()
    {
        // Si estamos bloqueados o en transición, no procesamos nada
        if (_isInputBlocked || (TransitionManager.Instance != null && TransitionManager.Instance.IsTransitioning)) return;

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
                if (AudioManager.instance != null && !_isInputBlocked) // Prevenir clics fantasmas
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
        if (currentSelected != null && currentSelected != _lastSelectedObject)
        {
            if (_lastSelectedObject != null && AudioManager.instance != null)
            {
                AudioManager.instance.PlayUiHover();
            }
            _lastSelectedObject = currentSelected;
        }
    }

    private void ProcessBackNavigation()
    {
        if (SaveManager.PanelConfirmacionAbierto || SaveManager.BloquearBackMenu) return;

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
                     (AchievementsPanel != null && AchievementsPanel.activeInHierarchy) ||
                     (CreditsPanel != null && CreditsPanel.activeInHierarchy)) // Agregado para retroceder desde Créditos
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
                               _gamepadActivityDetected;

            if (gamepadUsed)
            {
                if (Cursor.visible)
                {
                    Cursor.visible = false;
                    Cursor.lockState = CursorLockMode.Locked;

                    if (EventSystem.current != null)
                    {
                        EventSystem.current.SetSelectedGameObject(null);
                    }
                }
            }
        }

        _gamepadActivityDetected = false;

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

        if (EventSystem.current.currentSelectedGameObject == null || !EventSystem.current.currentSelectedGameObject.activeInHierarchy)
        {
            GameObject objetoARecuperar = null;

            if (_lastSelectedObject != null && _lastSelectedObject.activeInHierarchy && _lastSelectedObject.GetComponent<Selectable>().interactable)
            {
                objetoARecuperar = _lastSelectedObject;
            }
            else if (_currentActiveDefaultButton != null && _currentActiveDefaultButton.gameObject.activeInHierarchy && _currentActiveDefaultButton.interactable)
            {
                objetoARecuperar = _currentActiveDefaultButton.gameObject;
            }

            if (objetoARecuperar != null)
            {
                EventSystem.current.SetSelectedGameObject(null);
                EventSystem.current.SetSelectedGameObject(objetoARecuperar);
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
        if (_isInputBlocked) return;

        TransitionManager.Instance.PlayTransition(() =>
        {
            SceneManager.LoadScene("BossSelector");
        });
    }

    public void OpenSettings()
    {
        if (_isInputBlocked) return;

        TransitionManager.Instance.PlayTransition(
            onMidTransition: () =>
            {
                if (MainMenuPanel != null) MainMenuPanel.SetActive(false);
                if (SettingsPanel != null) SettingsPanel.SetActive(true);
            },
            onTransitionEnd: () =>
            {
                _currentActiveDefaultButton = FirstSelectedSettingsButton;
                StartCoroutine(SetSelectedSelectableDelayed(FirstSelectedSettingsButton));
            }
        );
    }

    public void OpenLoadGame()
    {
        if (_isInputBlocked) return;

        TransitionManager.Instance.PlayTransition(
            onMidTransition: () =>
            {
                if (MainMenuPanel != null) MainMenuPanel.SetActive(false);
                if (LoadGamePanel != null) LoadGamePanel.SetActive(true);
            },
            onTransitionEnd: () =>
            {
                _currentActiveDefaultButton = FirstSelectedLoadGameButton;
                StartCoroutine(SetSelectedSelectableDelayed(FirstSelectedLoadGameButton));
            }
        );
    }

    public void OpenColorBlindness()
    {
        if (_isInputBlocked) return;

        TransitionManager.Instance.PlayTransition(
            onMidTransition: () =>
            {
                if (MainMenuPanel != null) MainMenuPanel.SetActive(false);
                if (SettingsPanel != null) SettingsPanel.SetActive(false);
                if (ColorBlindnessPanel != null) ColorBlindnessPanel.SetActive(true);
            },
            onTransitionEnd: () =>
            {
                _currentActiveDefaultButton = FirstSelectedColorBlindnessButton;
                StartCoroutine(SetSelectedSelectableDelayed(FirstSelectedColorBlindnessButton));
            }
        );
    }

    public void OpenControlRebinding()
    {
        if (_isInputBlocked) return;

        TransitionManager.Instance.PlayTransition(
            onMidTransition: () =>
            {
                if (MainMenuPanel != null) MainMenuPanel.SetActive(false);
                if (SettingsPanel != null) SettingsPanel.SetActive(false);
                if (ControlRebindingPanel != null) ControlRebindingPanel.SetActive(true);
            },
            onTransitionEnd: () =>
            {
                _currentActiveDefaultButton = FirstSelectedControlRebindingButton;
                StartCoroutine(SetSelectedSelectableDelayed(FirstSelectedControlRebindingButton));
            }
        );
    }

    public void OpenAchievements()
    {
        if (_isInputBlocked) return;

        TransitionManager.Instance.PlayTransition(
            onMidTransition: () =>
            {
                if (MainMenuPanel != null) MainMenuPanel.SetActive(false);
                if (AchievementsPanel != null) AchievementsPanel.SetActive(true);
            },
            onTransitionEnd: () =>
            {
                _currentActiveDefaultButton = FirstSelectedAchievementsButton;
                StartCoroutine(SetSelectedSelectableDelayed(FirstSelectedAchievementsButton));
            }
        );
    }

    // Nuevo método para Créditos
    public void OpenCredits()
    {
        if (_isInputBlocked) return;

        TransitionManager.Instance.PlayTransition(
            onMidTransition: () =>
            {
                if (MainMenuPanel != null) MainMenuPanel.SetActive(false);
                if (CreditsPanel != null) CreditsPanel.SetActive(true);
            },
            onTransitionEnd: () =>
            {
                _currentActiveDefaultButton = FirstSelectedCreditsButton;
                StartCoroutine(SetSelectedSelectableDelayed(FirstSelectedCreditsButton));
            }
        );
    }

    public void CambiarBotonPorDefecto(Selectable nuevoBoton)
    {
        _currentActiveDefaultButton = nuevoBoton;
        StartCoroutine(SetSelectedSelectableDelayed(nuevoBoton));
    }

    public void BackToMainMenu()
    {
        if (_isInputBlocked) return;

        TransitionManager.Instance.PlayTransition(
            onMidTransition: () =>
            {
                if (SettingsPanel != null) SettingsPanel.SetActive(false);
                if (LoadGamePanel != null) LoadGamePanel.SetActive(false);
                if (AchievementsPanel != null) AchievementsPanel.SetActive(false);
                if (ColorBlindnessPanel != null) ColorBlindnessPanel.SetActive(false);
                if (ControlRebindingPanel != null) ControlRebindingPanel.SetActive(false);
                if (CreditsPanel != null) CreditsPanel.SetActive(false); // Apagamos Créditos también

                if (MainMenuPanel != null) MainMenuPanel.SetActive(true);
            },
            onTransitionEnd: () =>
            {
                _currentActiveDefaultButton = FirstSelectedMainMenuButton;
                StartCoroutine(SetSelectedSelectableDelayed(FirstSelectedMainMenuButton));
            }
        );
    }

    public void BackToSettings()
    {
        if (_isInputBlocked) return;

        TransitionManager.Instance.PlayTransition(
            onMidTransition: () =>
            {
                if (ColorBlindnessPanel != null) ColorBlindnessPanel.SetActive(false);
                if (ControlRebindingPanel != null) ControlRebindingPanel.SetActive(false);
                if (SettingsPanel != null) SettingsPanel.SetActive(true);
            },
            onTransitionEnd: () =>
            {
                _currentActiveDefaultButton = FirstSelectedSettingsButton;
                StartCoroutine(SetSelectedSelectableDelayed(FirstSelectedSettingsButton));
            }
        );
    }

    public void QuitGame()
    {
        if (_isInputBlocked) return;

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