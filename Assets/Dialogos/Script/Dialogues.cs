using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using UnityEngine.Events;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization;

public class Dialogues : MonoBehaviour
{
    public TextMeshProUGUI textComponent;
    public string[] lines;
    public float textSpeed;

    [Header("Controles")]
    [Tooltip("Arrastra aquí tu Action de saltar diálogo")]
    public InputActionReference saltarDialogoAction;

    [Header("1. Botones de Saltar")]
    public GameObject iconoSaltarTeclado;
    public GameObject iconoSaltarControl;

    [Header("2. Iconos de Tutorial en Diálogo (Opcional)")]
    public GameObject iconoTutorialTeclado;
    public GameObject iconoTutorialTeclado2;
    public GameObject iconoTutorialControl;
    public int lineaMostrarTutorial = 3;

    // --- NUEVO: HUD PARA OCULTAR ---
    [Header("3. HUD para Ocultar (Vida, Armas)")]
    [Tooltip("Arrastra aquí los recuadros de armas, habilidades y la barra de vida")]
    public GameObject[] elementosHUD;
    // -------------------------------

    private static bool usandoControl = false;

    [Header("Eventos")]
    public UnityEvent eventoAlTerminar;

    private int index;
    private MovimientoJugador jugadorBloqueado;
    private string textoTraducidoActual = "";

    private bool IsPaused => PauseManager.Instance != null && PauseManager.Instance.IsPaused;

    private void OnEnable()
    {
        LocalizationSettings.SelectedLocaleChanged += OnLocaleChanged;
        if (saltarDialogoAction != null && saltarDialogoAction.action != null)
        {
            saltarDialogoAction.action.Enable();
            saltarDialogoAction.action.started += AlPresionarBoton;
        }
    }

    private void OnDisable()
    {
        LocalizationSettings.SelectedLocaleChanged -= OnLocaleChanged;
        if (saltarDialogoAction != null && saltarDialogoAction.action != null)
        {
            saltarDialogoAction.action.started -= AlPresionarBoton;
            saltarDialogoAction.action.Disable();
        }
    }

    private void OnLocaleChanged(Locale locale)
    {
        if (!gameObject.activeInHierarchy || lines == null || index < 0 || index >= lines.Length)
        {
            return;
        }

        int caracteresVisibles = textComponent != null ? textComponent.text.Length : 0;

        ObtenerTextoTraducido();

        if (textComponent == null)
            return;

        if (caracteresVisibles >= textoTraducidoActual.Length)
        {
            StopAllCoroutines();
            textComponent.text = textoTraducidoActual;
        }
        else
        {
            StopAllCoroutines();
            textComponent.text = string.Empty;
            StartCoroutine(TypeLine());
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
        bool terminoDeEscribirLineaActual = index == lineaMostrarTutorial && textComponent.text == textoTraducidoActual;
        bool debeMostrarTutorial = yaPasoLinea || terminoDeEscribirLineaActual;

        if (debeMostrarTutorial)
        {
            if (usandoControl)
            {
                if (iconoTutorialTeclado != null && iconoTutorialTeclado.activeSelf) iconoTutorialTeclado.SetActive(false);
                // NUEVO: Apagar el segundo ícono de teclado si se usa control
                if (iconoTutorialTeclado2 != null && iconoTutorialTeclado2.activeSelf) iconoTutorialTeclado2.SetActive(false);

                if (iconoTutorialControl != null && !iconoTutorialControl.activeSelf) iconoTutorialControl.SetActive(true);
            }
            else
            {
                if (iconoTutorialControl != null && iconoTutorialControl.activeSelf) iconoTutorialControl.SetActive(false);
                if (iconoTutorialTeclado != null && !iconoTutorialTeclado.activeSelf) iconoTutorialTeclado.SetActive(true);
                // NUEVO: Encender el segundo ícono de teclado si no se usa control
                if (iconoTutorialTeclado2 != null && !iconoTutorialTeclado2.activeSelf) iconoTutorialTeclado2.SetActive(true);
            }
        }
        else
        {
            if (iconoTutorialTeclado != null && iconoTutorialTeclado.activeSelf) iconoTutorialTeclado.SetActive(false);
            // NUEVO: Apagar el segundo ícono de teclado si no se debe mostrar el tutorial
            if (iconoTutorialTeclado2 != null && iconoTutorialTeclado2.activeSelf) iconoTutorialTeclado2.SetActive(false);

            if (iconoTutorialControl != null && iconoTutorialControl.activeSelf) iconoTutorialControl.SetActive(false);
        }
    }

    private void AlPresionarBoton(InputAction.CallbackContext ctx)
    {
        if (IsPaused)
            return;

        if (textComponent.text == textoTraducidoActual)
        {
            NextLine();
        }
        else
        {
            StopAllCoroutines();
            textComponent.text = textoTraducidoActual;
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

        // --- NUEVO: Apaga los iconos visuales del jugador sin tocar el Canvas general ---
        if (elementosHUD != null)
        {
            foreach (GameObject obj in elementosHUD)
            {
                if (obj != null) obj.SetActive(false);
            }
        }

        textComponent.text = string.Empty;
        index = 0;
        ObtenerTextoTraducido();
        StartCoroutine(TypeLine());
    }

    IEnumerator TypeLine()
    {
        foreach (char c in textoTraducidoActual.ToCharArray())
        {
            yield return PauseUtility.WaitForSecondsPausable(textSpeed);
            textComponent.text += c;
        }
    }

    void NextLine()
    {
        if (IsPaused)
            return;

        if (index < lines.Length - 1)
        {
            index++;
            textComponent.text = string.Empty;
            ObtenerTextoTraducido();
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

            // --- NUEVO: Vuelve a encender los iconos al terminar de hablar ---
            if (elementosHUD != null)
            {
                foreach (GameObject obj in elementosHUD)
                {
                    if (obj != null) obj.SetActive(true);
                }
            }

            gameObject.SetActive(false);
            eventoAlTerminar?.Invoke();
        }
    }

    private void ObtenerTextoTraducido()
    {
        if (lines == null || index < 0 || index >= lines.Length || string.IsNullOrEmpty(lines[index]))
        {
            textoTraducidoActual = string.Empty; return;
        }

        textoTraducidoActual = LocalizationSettings.StringDatabase.GetLocalizedString(
                   "Languages", lines[index]);
    }
}