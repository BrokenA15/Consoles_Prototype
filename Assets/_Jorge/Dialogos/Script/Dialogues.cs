using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using UnityEngine.Events;
using UnityEngine.Localization.Settings;

public class Dialogues : MonoBehaviour
{
    public TextMeshProUGUI textComponent;
    public string[] lines;
    public float textSpeed;

    [Header("Controles")]
    [Tooltip("Arrastra aqu� tu Action de saltar di�logo")]
    public InputActionReference saltarDialogoAction;

    [Header("1. Botones de Saltar")]
    public GameObject iconoSaltarTeclado;
    public GameObject iconoSaltarControl;

    [Header("2. Iconos de Tutorial en Di�logo (Opcional)")]
    public GameObject iconoTutorialTeclado;
    public GameObject iconoTutorialControl;

    public int lineaMostrarTutorial = 2;

    // LA SOLUCI�N: "static" hace que esta variable sea compartida por todos los di�logos del juego
    private static bool usandoControl = false;

    [Header("Eventos")]
    public UnityEvent eventoAlTerminar;

    private int index;
    private MovimientoJugador jugadorBloqueado;

    private void OnEnable()
    {
        if (saltarDialogoAction != null && saltarDialogoAction.action != null)
        {
            saltarDialogoAction.action.Enable();
            saltarDialogoAction.action.started += AlPresionarBoton;
        }
    }

    private void OnDisable()
    {
        if (saltarDialogoAction != null && saltarDialogoAction.action != null)
        {
            saltarDialogoAction.action.started -= AlPresionarBoton;
            saltarDialogoAction.action.Disable();
        }
    }

    private void Update()
    {
        DetectarDispositivo();
        ActualizarIconos();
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

    private void ActualizarIconos()
    {
        // 1. ICONOS DE SALTAR
        if (usandoControl)
        {
            if (iconoSaltarTeclado != null && iconoSaltarTeclado.activeSelf) iconoSaltarTeclado.SetActive(false);
            if (iconoSaltarControl != null && !iconoSaltarControl.activeSelf) iconoSaltarControl.SetActive(true);
        }
        else
        {
            if (iconoSaltarControl != null && iconoSaltarControl.activeSelf) iconoSaltarControl.SetActive(false);
            if (iconoSaltarTeclado != null && !iconoSaltarTeclado.activeSelf) iconoSaltarTeclado.SetActive(true);
        }

        // 2. ICONOS DE TUTORIAL
        bool yaPasoLinea = index > lineaMostrarTutorial;
        bool terminoDeEscribirLineaActual = index == lineaMostrarTutorial && textComponent.text == lines[index];

        bool debeMostrarTutorial = yaPasoLinea || terminoDeEscribirLineaActual;

        if (debeMostrarTutorial)
        {
            if (usandoControl)
            {
                if (iconoTutorialTeclado != null && iconoTutorialTeclado.activeSelf) iconoTutorialTeclado.SetActive(false);
                if (iconoTutorialControl != null && !iconoTutorialControl.activeSelf) iconoTutorialControl.SetActive(true);
            }
            else
            {
                if (iconoTutorialControl != null && iconoTutorialControl.activeSelf) iconoTutorialControl.SetActive(false);
                if (iconoTutorialTeclado != null && !iconoTutorialTeclado.activeSelf) iconoTutorialTeclado.SetActive(true);
            }
        }
        else
        {
            if (iconoTutorialTeclado != null && iconoTutorialTeclado.activeSelf) iconoTutorialTeclado.SetActive(false);
            if (iconoTutorialControl != null && iconoTutorialControl.activeSelf) iconoTutorialControl.SetActive(false);
        }
    }

    private void AlPresionarBoton(InputAction.CallbackContext ctx)
    {
        string lineToTranslate = (lines != null && index < lines.Length) ? lines[index] : string.Empty;
        string translatedText = LocalizationSettings.StringDatabase.GetLocalizedString(
            "Languages", lineToTranslate);

        if (textComponent.text == translatedText)
        {
            NextLine();
        }
        else
        {
            StopAllCoroutines();
            textComponent.text = translatedText;
        }
    }

    public void ActivarDialogo(MovimientoJugador jugador)
    {
        gameObject.SetActive(true);

        jugadorBloqueado = jugador;

        if (jugadorBloqueado != null)
        {
            jugadorBloqueado.puedeMoverse = false;
            jugadorBloqueado.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;

            PlayerShoot disparo = jugadorBloqueado.GetComponent<PlayerShoot>();
            if (disparo != null) disparo.enabled = false;
        }

        textComponent.text = string.Empty;
        index = 0;
        StartCoroutine(TypeLine());
    }

    IEnumerator TypeLine()
    {
        string lineToTranslate = (lines != null && index < lines.Length) ? lines[index] : string.Empty;
        string translatedText = LocalizationSettings.StringDatabase.GetLocalizedString(
            "Languages", lineToTranslate);
        foreach (char c in translatedText.ToCharArray())
        {
            textComponent.text += c;
            yield return new WaitForSeconds(textSpeed);
        }
    }

    void NextLine()
    {
        if (index < lines.Length - 1)
        {
            index++;
            textComponent.text = string.Empty;
            StartCoroutine(TypeLine());
        }
        else
        {
            if (jugadorBloqueado != null)
            {
                jugadorBloqueado.puedeMoverse = true;
                PlayerShoot disparo = jugadorBloqueado.GetComponent<PlayerShoot>();
                if (disparo != null) disparo.enabled = true;
            }

            gameObject.SetActive(false);
            eventoAlTerminar?.Invoke();
        }
    }
}