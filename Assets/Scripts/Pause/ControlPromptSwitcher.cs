using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;

public class ControlPromptSwitcher : MonoBehaviour
{
    [Header("Contenedores de Texto")]
    [SerializeField] private GameObject keyboardPromptContainer; // Arrastra aquí SKIPTeclado
    [SerializeField] private GameObject gamepadPromptContainer;  // Arrastra aquí SKIPControl

    private static bool _isUsingGamepad = false;
    private bool _gamepadActivityDetected = false;
    private IDisposable _buttonPressSubscription;

    private void OnEnable()
    {
        _buttonPressSubscription = InputSystem.onAnyButtonPress.Call(OnAnyControllerInput);
        UpdatePrompts(_isUsingGamepad);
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

    private void Update()
    {
        CheckInputDeviceSwitch();
    }

    private void CheckInputDeviceSwitch()
    {
        bool gamepadUsed = false;

        if (Gamepad.current != null)
        {
            gamepadUsed = Gamepad.current.leftStick.ReadValue().sqrMagnitude > 0.1f ||
                          Gamepad.current.rightStick.ReadValue().sqrMagnitude > 0.1f ||
                          Gamepad.current.dpad.ReadValue().sqrMagnitude > 0.1f ||
                          _gamepadActivityDetected;
        }

        _gamepadActivityDetected = false;

        if (gamepadUsed)
        {
            if (!_isUsingGamepad)
            {
                _isUsingGamepad = true;
                UpdatePrompts(true);
            }
            return;
        }

        bool mouseOrKeyboardUsed = (Mouse.current != null && Mouse.current.delta.ReadValue().sqrMagnitude > 0.05f) ||
                                   (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame);

        if (mouseOrKeyboardUsed && _isUsingGamepad)
        {
            _isUsingGamepad = false;
            UpdatePrompts(false);
        }
    }

    private void UpdatePrompts(bool isGamepad)
    {
        if (keyboardPromptContainer != null && keyboardPromptContainer.activeSelf == isGamepad)
        {
            keyboardPromptContainer.SetActive(!isGamepad);
        }

        if (gamepadPromptContainer != null && gamepadPromptContainer.activeSelf != isGamepad)
        {
            gamepadPromptContainer.SetActive(isGamepad);
        }
    }
}