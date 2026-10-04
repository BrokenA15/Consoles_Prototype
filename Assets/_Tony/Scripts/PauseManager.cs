using UnityEngine;
using UnityEngine.InputSystem;

public class PauseManager : MonoBehaviour
{
    public static PauseManager Instance { get; private set; }
    
    [Header("Input")]
    [SerializeField]
    private InputActionReference pauseAction;
    public bool IsPaused { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void OnEnable()
    {
        if (pauseAction != null && pauseAction.action != null)
        {
            pauseAction.action.Enable();
            pauseAction.action.started += OnPausePressed;
        }
    }
    
    private void OnDisable()
    {
        if (pauseAction != null && pauseAction.action != null)
        {
            pauseAction.action.started -= OnPausePressed;
            pauseAction.action.Disable();
        }
    }
    
    private void OnPausePressed(InputAction.CallbackContext context)
    {
        TogglePause();
    }
    
    public void TogglePause()
    {
        if (IsPaused)
        {
            ResumeGame();
        }
        else
        {
            PauseGame();
        }
    }
    public void PauseGame()
    {
        if (IsPaused)
            return;

        IsPaused = true;
    }

    public void ResumeGame()
    {
        if (!IsPaused)
            return;

        IsPaused = false;
    }
}
