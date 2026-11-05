using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System.Collections;

public class StartScreenController : MonoBehaviour
{
    [SerializeField] private string menuPrincipalSceneName = "Localization Pruebas";
    [Tooltip("Tiempo de espera en segundos antes de permitir pulsar un botón")]
    [SerializeField] private float inputDelay = 1.0f;

    private InputAction anyKeyAction;
    private bool canAcceptInput = false;

    private void Awake()
    {
        anyKeyAction = new InputAction(binding: "/*/<button>");
        anyKeyAction.AddBinding("/*/<key>");
    }

    private void OnEnable()
    {
        anyKeyAction.Enable();
        anyKeyAction.performed += OnAnyInputPressed;
    }

    private void OnDisable()
    {
        anyKeyAction.performed -= OnAnyInputPressed;
        anyKeyAction.Disable();
    }

    private void Start()
    {
        // Inicia el temporizador de seguridad en cuanto carga la escena
        StartCoroutine(EnableInputAfterDelay());
    }

    private IEnumerator EnableInputAfterDelay()
    {
        yield return new WaitForSeconds(inputDelay);
        canAcceptInput = true;
    }

    private void OnAnyInputPressed(InputAction.CallbackContext context)
    {
        // Solo permite avanzar si ya pasó el tiempo de seguridad
        if (canAcceptInput)
        {
            ProceedToMenu();
        }
    }

    private void ProceedToMenu()
    {
        if (!string.IsNullOrEmpty(menuPrincipalSceneName))
        {
            canAcceptInput = false; // Evita que se dispare múltiples veces
            SceneManager.LoadScene(menuPrincipalSceneName);
        }
    }
}