using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SplashScreenController : MonoBehaviour
{
    [Header("Configuración")]
    [Tooltip("Tiempo en segundos que se mostrará el Splash Screen")]
    [SerializeField] private float tiempoEnPantalla = 3f;
    [Tooltip("Nombre de la escena de la pantalla Start / Menú")]
    [SerializeField] private string nombreEscenaSiguiente = "StartScene";

    void Start()
    {
        StartCoroutine(CambiarEscenaRutina());
    }

    IEnumerator CambiarEscenaRutina()
    {
        // Espera el tiempo especificado
        yield return new WaitForSeconds(tiempoEnPantalla);

        // Carga la siguiente escena
        SceneManager.LoadScene(nombreEscenaSiguiente);
    }
}