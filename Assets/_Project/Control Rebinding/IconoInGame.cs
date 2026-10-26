using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class IconoInGame : MonoBehaviour
{
    [Header("¿Qué acción vamos a mostrar?")]
    [Tooltip("Arrastra aquí tu archivo verde principal de controles (el que tiene el rayito)")]
    public InputActionAsset archivoDeControles;

    [Tooltip("Escribe el nombre de la acción tal cual. Ej: Shoot o Ability")]
    public string nombreDeLaAccion;

    public BaseDeDatosIconosSO baseDeDatosIconos;

    [Tooltip("Índices de la acción (Ej: 0 para Teclado, 1 para Mando)")]
    public int indiceTeclado = 0;
    public int indiceGamepad = 1;

    [Header("¿Dónde se va a mostrar? (Llena solo uno)")]
    public Image imagenUI;
    public SpriteRenderer spriteEnMundo2D;

    private bool usandoGamepad = false;
    private InputAction accion;

    private void Start()
    {
        if (archivoDeControles != null)
        {
            // Busca la acción por texto directamente en el archivo principal
            accion = archivoDeControles.FindAction(nombreDeLaAccion);
            if (accion != null) accion.Enable();
        }
        ActualizarIcono();
    }

    private void Update()
    {
        bool cambioDispositivo = false;

        // Detecta mando
        if (Gamepad.current != null && (
            Gamepad.current.buttonSouth.wasPressedThisFrame ||
            Gamepad.current.buttonEast.wasPressedThisFrame ||
            Gamepad.current.buttonWest.wasPressedThisFrame ||
            Gamepad.current.buttonNorth.wasPressedThisFrame ||
            Gamepad.current.leftStick.ReadValue().sqrMagnitude > 0.1f ||
            Gamepad.current.dpad.ReadValue().sqrMagnitude > 0.1f))
        {
            if (!usandoGamepad)
            {
                usandoGamepad = true;
                cambioDispositivo = true;
            }
        }

        // Detecta teclado/ratón
        if ((Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame) ||
            (Mouse.current != null && (Mouse.current.delta.ReadValue().sqrMagnitude > 0.05f || Mouse.current.leftButton.wasPressedThisFrame)))
        {
            if (usandoGamepad)
            {
                usandoGamepad = false;
                cambioDispositivo = true;
            }
        }

        if (cambioDispositivo)
        {
            ActualizarIcono();
        }
    }

    public void ActualizarIcono()
    {
        if (accion == null || baseDeDatosIconos == null) return;

        int indiceActual = usandoGamepad ? indiceGamepad : indiceTeclado;
        string ruta = accion.bindings[indiceActual].effectivePath;

        Sprite iconoEncontrado = baseDeDatosIconos.ObtenerIcono(ruta);

        if (iconoEncontrado != null)
        {
            if (imagenUI != null) imagenUI.sprite = iconoEncontrado;
            if (spriteEnMundo2D != null) spriteEnMundo2D.sprite = iconoEncontrado;
        }
    }
}