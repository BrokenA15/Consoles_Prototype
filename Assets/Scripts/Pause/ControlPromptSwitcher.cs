using UnityEngine;
using UnityEngine.InputSystem;

public class ControlPromptSwitcher : MonoBehaviour
{
    [SerializeField] private GameObject keyboardPromptContainer;
    [SerializeField] private GameObject gamepadPromptContainer;

    private void OnEnable()
    {
        InputSystem.onActionChange += OnActionChange;
        CheckCurrentDevice();
    }

    private void OnDisable()
    {
        InputSystem.onActionChange -= OnActionChange;
    }

    private void OnActionChange(object obj, InputActionChange change)
    {
        if (change == InputActionChange.ActionPerformed)
        {
            if (obj is InputAction action)
            {
                var control = action.activeControl;
                if (control != null)
                {
                    bool isGamepad = control.device is Gamepad;
                    UpdatePrompts(isGamepad);
                }
            }
        }
    }

    private void CheckCurrentDevice()
    {
        if (Gamepad.current != null && (Keyboard.current == null || Gamepad.current.wasUpdatedThisFrame))
        {
            UpdatePrompts(true);
        }
        else
        {
            UpdatePrompts(false);
        }
    }

    private void UpdatePrompts(bool isGamepad)
    {
        if (keyboardPromptContainer != null)
        {
            keyboardPromptContainer.SetActive(!isGamepad);
        }

        if (gamepadPromptContainer != null)
        {
            gamepadPromptContainer.SetActive(isGamepad);
        }
    }
}