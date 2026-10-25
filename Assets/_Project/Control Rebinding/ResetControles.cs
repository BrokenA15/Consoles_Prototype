using UnityEngine;
using UnityEngine.InputSystem;

public class ResetControles : MonoBehaviour
{
    [Tooltip("Arrastra aquí tu archivo principal de Input Actions (el que tiene el rayito)")]
    public InputActionAsset archivoInputPrincipal;

    private string rutaDeGuardado = "ControlesPersonalizados";

    private void Start()
    {
        // Esto se ejecuta apenas abres el juego, sin importar si el panel está apagado.
        if (archivoInputPrincipal != null)
        {
            string teclasGuardadas = PlayerPrefs.GetString(rutaDeGuardado, string.Empty);
            if (!string.IsNullOrEmpty(teclasGuardadas))
            {
                // Inyectamos las teclas guardadas directamente al cerebro del Input System
                archivoInputPrincipal.LoadBindingOverridesFromJson(teclasGuardadas);
            }
        }
    }

    public void RestablecerValoresPorDefecto()
    {
        if (archivoInputPrincipal == null) return;

        // 1. Borramos el archivo de guardado del jugador
        PlayerPrefs.DeleteKey(rutaDeGuardado);
        PlayerPrefs.Save();

        // 2. Limpiamos las modificaciones de la memoria del Input System
        foreach (var mapa in archivoInputPrincipal.actionMaps)
        {
            mapa.RemoveAllBindingOverrides();
        }

        // 3. Buscamos todos los botones visuales y los actualizamos
        BotonRebind[] todosLosBotones = FindObjectsByType<BotonRebind>(FindObjectsSortMode.None);
        foreach (var boton in todosLosBotones)
        {
            boton.ActualizarUI();
        }
    }
}