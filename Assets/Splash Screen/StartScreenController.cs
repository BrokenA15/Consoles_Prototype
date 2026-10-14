using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class StartScreenController : MonoBehaviour
{
    [SerializeField] private string menuPrincipalSceneName = "Localization Pruebas";
    private InputAction anyKeyAction;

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

    private void OnAnyInputPressed(InputAction.CallbackContext context)
    {
        ProceedToMenu();
    }

    private void ProceedToMenu()
    {
        if (!string.IsNullOrEmpty(menuPrincipalSceneName))
        {
            SceneManager.LoadScene(menuPrincipalSceneName);
        }
    }
}