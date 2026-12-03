using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;
using CVG42.SceneManagement.SceneReference.Samples;

public class BossSelectorManager : MonoBehaviour
{
    [SerializeField] private Button firstSelectedBossButton;
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    [Header("Security Settings")]
    [SerializeField] private float inputDelayOnStart = 0.5f;

    private Selectable _currentActiveDefaultButton;
    private bool _gamepadActivityDetected = false;
    private System.IDisposable _buttonPressSubscription;
    private GameObject _lastSelectedObject;
    private bool _isReturningToMenu = false;
    private bool _isInputBlocked = true;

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
        if (AudioManager.instance != null)
        {
            AudioManager.instance.PlayMusic("BossSelector");
        }

        if (firstSelectedBossButton != null)
        {
            _currentActiveDefaultButton = firstSelectedBossButton;
        }

        if (EventSystem.current != null)
        {
            EventSystem.current.sendNavigationEvents = false;
        }

        StartCoroutine(EnableInputAfterDelay());
    }

    private IEnumerator EnableInputAfterDelay()
    {
        yield return new WaitForSecondsRealtime(inputDelayOnStart);

        _isInputBlocked = false;

        if (EventSystem.current != null)
        {
            EventSystem.current.sendNavigationEvents = true;
        }

        if (firstSelectedBossButton != null)
        {
            StartCoroutine(SetSelectedSelectableDelayed(firstSelectedBossButton));
        }
    }

    private void Update()
    {
        if (_isInputBlocked || (TransitionManager.Instance != null && TransitionManager.Instance.IsTransitioning))
        {
            return;
        }

        CheckInputDeviceSwitch();
        EnsureEventSystemHasSelection();
        CheckForSelectionChange();
        ProcessBackNavigation();
    }

    private void ProcessBackNavigation()
    {
        if (_isInputBlocked || _isReturningToMenu || (LoadSceneManager.Source != null && LoadSceneManager.Source.IsLoading))
        {
            return;
        }

        bool backPressed = (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) ||
                           (Gamepad.current != null && Gamepad.current.buttonEast.wasPressedThisFrame);

        if (backPressed)
        {
            LockInputsPermanently();
            _isReturningToMenu = true;

            if (LoadSceneManager.Source != null)
            {
                LoadSceneManager.Source.LoadScene(mainMenuSceneName);
            }
            else if (TransitionManager.Instance != null)
            {
                TransitionManager.Instance.PlayTransition(() =>
                {
                    SceneManager.LoadScene(mainMenuSceneName);
                });
            }
            else
            {
                SceneManager.LoadScene(mainMenuSceneName);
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

    public void SelectBoss(string sceneName)
    {
        if (_isInputBlocked || _isReturningToMenu || (LoadSceneManager.Source != null && LoadSceneManager.Source.IsLoading))
        {
            return;
        }

        if (!string.IsNullOrEmpty(sceneName))
        {
            LockInputsPermanently();

            if (LoadSceneManager.Source != null)
            {
                LoadSceneManager.Source.LoadScene(sceneName);
            }
            else if (TransitionManager.Instance != null)
            {
                TransitionManager.Instance.PlayTransition(() =>
                {
                    SceneManager.LoadScene(sceneName);
                });
            }
            else
            {
                SceneManager.LoadScene(sceneName);
            }
        }
    }

    private void LockInputsPermanently()
    {
        _isInputBlocked = true;

        if (EventSystem.current != null)
        {
            EventSystem.current.sendNavigationEvents = false;
        }
    }

    private IEnumerator SetSelectedSelectableDelayed(Selectable targetSelectable)
    {
        yield return null;

        if (targetSelectable != null && EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(targetSelectable.gameObject);
            _lastSelectedObject = targetSelectable.gameObject;
        }
    }
}