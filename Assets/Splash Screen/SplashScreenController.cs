using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using System.Collections;

public class SplashScreenController : MonoBehaviour
{
    [Header("Configuración")]
    [Tooltip("Tiempo en segundos que se mostrará el Splash Screen")]
    [SerializeField] private float tiempoEnPantalla = 3f;
    [Tooltip("Nombre de la escena de la pantalla Start / Menú")]
    [SerializeField] private string nombreEscenaSiguiente = "StartScene";

    private bool _hasSkipped = false;

    void Start()
    {
        StartCoroutine(CambiarEscenaRutina());
    }

    void Update()
    {
        if (_hasSkipped) return;

        // Detecta la tecla Espacio en el teclado o el botón A (Sur) en el mando
        bool skipPressed = (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame) ||
                           (Gamepad.current != null && Gamepad.current.buttonSouth.wasPressedThisFrame);

        if (skipPressed)
        {
            _hasSkipped = true;
            CargarSiguienteEscena();
        }
    }

    IEnumerator CambiarEscenaRutina()
    {
        // Espera el tiempo especificado
        yield return new WaitForSeconds(tiempoEnPantalla);

        if (!_hasSkipped)
        {
            _hasSkipped = true;
            CargarSiguienteEscena();
        }
    }

    private void CargarSiguienteEscena()
    {
        // Carga la siguiente escena
        SceneManager.LoadScene(nombreEscenaSiguiente);
    }
}