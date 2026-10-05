using UnityEngine;
using UnityEngine.InputSystem;

public class IconoDinamico : MonoBehaviour
{
    [Header("Grupos Visuales")]
    [Tooltip("El GameObject vacío que contiene las 4 teclas WASD")]
    public GameObject grupoTeclado;

    [Tooltip("El GameObject que contiene la imagen del Joystick")]
    public GameObject grupoControl;

    // Empezamos asumiendo que usa teclado (puedes cambiarlo a true si prefieres)
    private bool usandoControl = false;

    void Update()
    {
        DetectarDispositivo();
        ActualizarVisuales();
    }

    private void DetectarDispositivo()
    {
        // 1. Si toca CUALQUIER tecla o mueve el ratón -> Cambia a Teclado
        if (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame)
        {
            usandoControl = false;
        }
        else if (Mouse.current != null && (Mouse.current.delta.ReadValue().sqrMagnitude > 0.1f || Mouse.current.leftButton.wasPressedThisFrame))
        {
            usandoControl = false;
        }

        // 2. Si mueve los Joysticks o presiona un botón principal -> Cambia a Control
        if (Gamepad.current != null)
        {
            // Revisa movimiento de las palancas (con un pequeño filtro para el drift)
            bool movioJoystick = Gamepad.current.leftStick.ReadValue().sqrMagnitude > 0.1f ||
                                 Gamepad.current.rightStick.ReadValue().sqrMagnitude > 0.1f;

            // Revisa botones (puedes agregar más si lo necesitas)
            bool presionoBoton = Gamepad.current.buttonSouth.wasPressedThisFrame ||
                                 Gamepad.current.buttonNorth.wasPressedThisFrame ||
                                 Gamepad.current.buttonEast.wasPressedThisFrame ||
                                 Gamepad.current.buttonWest.wasPressedThisFrame;

            if (movioJoystick || presionoBoton)
            {
                usandoControl = true;
            }
        }
    }

    private void ActualizarVisuales()
    {
        if (usandoControl)
        {
            if (grupoTeclado != null && grupoTeclado.activeSelf) grupoTeclado.SetActive(false);
            if (grupoControl != null && !grupoControl.activeSelf) grupoControl.SetActive(true);
        }
        else
        {
            if (grupoControl != null && grupoControl.activeSelf) grupoControl.SetActive(false);
            if (grupoTeclado != null && !grupoTeclado.activeSelf) grupoTeclado.SetActive(true);
        }
    }
}

