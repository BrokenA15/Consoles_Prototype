using UnityEngine;
using UnityEngine.SceneManagement;

public class BossSelectorManager : MonoBehaviour
{
    // Escribe el nombre exacto de la escena en el botón de Unity
    public void SeleccionarBoss(string nombreEscena)
    {
        if (!string.IsNullOrEmpty(nombreEscena))
        {
            Debug.Log($"Cargando escena: {nombreEscena}");
            SceneManager.LoadScene(nombreEscena);
        }
        else
        {
            Debug.LogWarning("El nombre de la escena está vacío.");
        }
    }
}