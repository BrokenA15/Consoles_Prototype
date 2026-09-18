using UnityEngine;
using UnityEngine.SceneManagement;

public class StartScreenController : MonoBehaviour
{
    [Header("Configuración")]
    [Tooltip("Nombre de la escena del Menú Principal")]
    [SerializeField] private string menuPrincipalEscena = "MainMenuScene";

    void Update()
    {
        // Detecta si se presiona cualquier tecla del teclado O cualquier botón de un joystick/mando
        if (Input.anyKeyDown || SePresionoBotonMando())
        {
            ContinuarAlMenu();
        }
    }

    bool SePresionoBotonMando()
    {
        // Unity solo soporta hasta el botón 19 (JoystickButton0 a JoystickButton19)
        for (int i = 0; i < 20; i++)
        {
            if (Input.GetKeyDown("joystick button " + i))
            {
                return true;
            }
        }
        return false;
    }

    void ContinuarAlMenu()
    {
        // Aquí puedes añadir un efecto de sonido de "Start" si lo deseas
        SceneManager.LoadScene(menuPrincipalEscena);
    }
}