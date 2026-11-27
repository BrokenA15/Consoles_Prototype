using UnityEngine;
using UnityEngine.InputSystem;

public class IconoDinamico : MonoBehaviour
{
    [Header("Grupos Visuales")]
    [Tooltip("El GameObject vacío que contiene las 4 teclas WASD")]
    public GameObject grupoTeclado;

    [Tooltip("El GameObject que contiene la imagen del Joystick")]
    public GameObject grupoControl;

    
    private bool usandoControl = false;

    void Update()
    {
        DetectarDispositivo();
        ActualizarVisuales();
    }

    private void DetectarDispositivo()
    {
        
        if (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame)
        {
            usandoControl = false;
        }
        else if (Mouse.current != null && (Mouse.current.delta.ReadValue().sqrMagnitude > 0.1f || Mouse.current.leftButton.wasPressedThisFrame))
        {
            usandoControl = false;
        }

       
        if (Gamepad.current != null)
        {
           
            bool movioJoystick = Gamepad.current.leftStick.ReadValue().sqrMagnitude > 0.1f ||
                                 Gamepad.current.rightStick.ReadValue().sqrMagnitude > 0.1f;

           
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