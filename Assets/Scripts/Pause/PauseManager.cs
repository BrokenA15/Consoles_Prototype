using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections.Generic;
using UnityEngine.InputSystem.Utilities;

public class PauseManager : MonoBehaviour
{
    public static PauseManager Instance { get; private set; }

    [SerializeField]
    private InputActionReference pauseAction;
    public bool IsPaused { get; private set; }

    [SerializeField] private GameObject pauseCanvas;
    [SerializeField] private GameObject[] mainPauseButtons;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject controlsPanel;
    [SerializeField] private GameObject bestiaryPanel;
    [SerializeField] private string mainMenuSceneName = "MainMenu";
    [SerializeField] private string bossSelectorSceneName = "BossSelector";
    [SerializeField] private Button firstSelectedPauseButton;
    [SerializeField] private Button firstSelectedSettingsButton;
    [SerializeField] private Button firstSelectedControlsButton;
    [SerializeField] private Button firstSelectedBestiaryButton;
    [SerializeField] private Animator[] animatorsToIgnore;

    private readonly Dictionary<Animator, float> _pausedAnimatorSpeeds =
        new Dictionary<Animator, float>();
    private Selectable _currentActiveDefaultButton;
    private bool _gamepadActivityDetected = false;
    private System.IDisposable _buttonPressSubscription;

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

        _buttonPressSubscription = InputSystem.onAnyButtonPress.Call(ctrl => OnAnyControllerInput(ctrl));
    }

    private void OnDisable()
    {
        if (pauseAction != null && pauseAction.action != null)
        {
            pauseAction.action.started -= OnPausePressed;
            pauseAction.action.Disable();
        }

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
        SetupCircularNavigationForObjects(mainPauseButtons);
        SetupCircularNavigation(settingsPanel);
        SetupCircularNavigation(controlsPanel);
        SetupCircularNavigation(bestiaryPanel); // A�adido para inicializar el bestiario
    }

    private void Update()
    {
        if (IsPaused)
        {
            CheckInputDeviceSwitch();
            EnsureEventSystemHasSelection();
            ProcessBackNavigation();
        }
    }

    private void ProcessBackNavigation()
    {
        bool backPressed = (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) ||
                           (Gamepad.current != null && Gamepad.current.buttonEast.wasPressedThisFrame);

        if (backPressed)
        {
            if (settingsPanel != null && settingsPanel.activeInHierarchy)
            {
                CloseSettings();
            }
            else if (controlsPanel != null && controlsPanel.activeInHierarchy)
            {
                CloseControls();
            }
            else if (bestiaryPanel != null && bestiaryPanel.activeInHierarchy) // A�adido para cerrar el bestiario con ESC/Bot�n
            {
                CloseBestiary();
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
                    Cursor.lockState = CursorLockMode.None;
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

        if (EventSystem.current.currentSelectedGameObject == null)
        {
            if (_currentActiveDefaultButton != null && _currentActiveDefaultButton.gameObject.activeInHierarchy)
            {
                EventSystem.current.SetSelectedGameObject(_currentActiveDefaultButton.gameObject);
            }
        }
    }

    private void SetupCircularNavigation(GameObject panel)
    {
        if (panel == null) return;

        Selectable[] allSelectables = panel.GetComponentsInChildren<Selectable>(true);
        List<Selectable> validSelectables = new List<Selectable>();

        for (int i = 0; i < allSelectables.Length; i++)
        {
            if (allSelectables[i].interactable)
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

    private void SetupCircularNavigationForObjects(GameObject[] gameObjects)
    {
        if (gameObjects == null || gameObjects.Length <= 1) return;

        List<Selectable> validSelectables = new List<Selectable>();

        foreach (GameObject obj in gameObjects)
        {
            if (obj != null)
            {
                Selectable sel = obj.GetComponent<Selectable>();
                if (sel != null)
                {
                    validSelectables.Add(sel);
                }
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
        PauseAllAnimators();
        
        if (AudioManager.instance != null) AudioManager.instance.PauseSFX();
        

        if (pauseCanvas != null) pauseCanvas.SetActive(true);
        

        SetMainButtonsActive(true);

        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
            ToggleCanvasGroup(settingsPanel, false);
        }

        if (controlsPanel != null)
        {
            controlsPanel.SetActive(false);
            ToggleCanvasGroup(controlsPanel, false);
        }

        if (bestiaryPanel != null)
        {
            bestiaryPanel.SetActive(false);
            ToggleCanvasGroup(bestiaryPanel, false);
        }

        if (firstSelectedPauseButton != null)
        {
            _currentActiveDefaultButton = firstSelectedPauseButton;
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(firstSelectedPauseButton.gameObject);
        }
    }

    private void PauseAllAnimators()
    {
        Animator[] animators = FindObjectsByType<Animator>(
            FindObjectsInactive.Exclude, FindObjectsSortMode.None);

        foreach (Animator animator in animators)
        {
            if (animator == null || ShouldIgnoreAnimator(animator))
                continue;

            if (!_pausedAnimatorSpeeds.ContainsKey(animator))
            {
                _pausedAnimatorSpeeds.Add(animator, animator.speed);
            }
            animator.speed = 0f;
        }
    }
    
    private void ResumeAllAnimators()
    {
        foreach (KeyValuePair<Animator, float> entry in _pausedAnimatorSpeeds)
        {
            if (entry.Key != null) entry.Key.speed = entry.Value;
        }
        _pausedAnimatorSpeeds.Clear();
    }

    private bool ShouldIgnoreAnimator(Animator animator)
    {
        if (animator == null)
            return true;

        if (pauseCanvas != null &&
            (animator.transform == pauseCanvas.transform ||
             animator.transform.IsChildOf(pauseCanvas.transform)))
        {
            return true;
        }

        if (animatorsToIgnore != null)
        {
            foreach (Animator ignored in animatorsToIgnore)
            {
                if (ignored == animator)
                    return true;
            }
        }

        return false;
    }
    
    public void PauseGameWithoutMenu()
    {
        if (IsPaused)
            return;

        IsPaused = true;
        PauseAllAnimators();

        if (AudioManager.instance != null)
        {
            AudioManager.instance.PauseSFX();
        }
    }

    public void ResumeGame()
    {
        if (!IsPaused)
            return;

        IsPaused = false;
        ResumeAllAnimators();
        
        if (AudioManager.instance != null) AudioManager.instance.ResumeSFX();
        
        if (pauseCanvas != null) pauseCanvas.SetActive(false);
    }

    public void OpenSettings()
    {
        SetMainButtonsActive(false);

        if (controlsPanel != null)
        {
            controlsPanel.SetActive(false);
            ToggleCanvasGroup(controlsPanel, false);
        }

        if (bestiaryPanel != null) 
        {
            bestiaryPanel.SetActive(false);
            ToggleCanvasGroup(bestiaryPanel, false);
        }

        if (settingsPanel != null)
        {
            settingsPanel.SetActive(true);
            ToggleCanvasGroup(settingsPanel, true);

            if (firstSelectedSettingsButton != null)
            {
                _currentActiveDefaultButton = firstSelectedSettingsButton;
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
            ToggleCanvasGroup(settingsPanel, false);
        }

        SetMainButtonsActive(true);

        if (firstSelectedPauseButton != null)
        {
            _currentActiveDefaultButton = firstSelectedPauseButton;
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(firstSelectedPauseButton.gameObject);
        }
    }

    public void OpenControls()
    {
        SetMainButtonsActive(false);

        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
            ToggleCanvasGroup(settingsPanel, false);
        }

        if (bestiaryPanel != null) // A�adido para asegurar que el Bestiario no interfiera
        {
            bestiaryPanel.SetActive(false);
            ToggleCanvasGroup(bestiaryPanel, false);
        }

        if (controlsPanel != null)
        {
            controlsPanel.SetActive(true);
            ToggleCanvasGroup(controlsPanel, true);

            if (firstSelectedControlsButton != null)
            {
                _currentActiveDefaultButton = firstSelectedControlsButton;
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
            ToggleCanvasGroup(controlsPanel, false);
        }

        SetMainButtonsActive(true);

        if (firstSelectedPauseButton != null)
        {
            _currentActiveDefaultButton = firstSelectedPauseButton;
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(firstSelectedPauseButton.gameObject);
        }
    }

    public void OpenBestiary()
    {
        SetMainButtonsActive(false);

        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
            ToggleCanvasGroup(settingsPanel, false);
        }

        if (controlsPanel != null)
        {
            controlsPanel.SetActive(false);
            ToggleCanvasGroup(controlsPanel, false);
        }

        if (bestiaryPanel != null)
        {
            bestiaryPanel.SetActive(true);
            ToggleCanvasGroup(bestiaryPanel, true);

            if (firstSelectedBestiaryButton != null)
            {
                _currentActiveDefaultButton = firstSelectedBestiaryButton;
                EventSystem.current.SetSelectedGameObject(null);
                EventSystem.current.SetSelectedGameObject(firstSelectedBestiaryButton.gameObject);
            }
        }
    }

    public void CloseBestiary()
    {
        if (bestiaryPanel != null)
        {
            bestiaryPanel.SetActive(false);
            ToggleCanvasGroup(bestiaryPanel, false);
        }

        SetMainButtonsActive(true);

        if (firstSelectedPauseButton != null)
        {
            _currentActiveDefaultButton = firstSelectedPauseButton;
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

                Selectable sel = buttonObj.GetComponent<Selectable>();
                if (sel != null)
                {
                    sel.interactable = isActive;
                }
            }
        }
    }

    private void ToggleCanvasGroup(GameObject panel, bool isActive)
    {
        if (panel == null) return;

        CanvasGroup cg = panel.GetComponent<CanvasGroup>();
        if (cg == null)
        {
            cg = panel.AddComponent<CanvasGroup>();
        }

        cg.interactable = isActive;
        cg.blocksRaycasts = isActive;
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