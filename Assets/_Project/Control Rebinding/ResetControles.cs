using UnityEngine;
using UnityEngine.InputSystem;

public class ResetControles : MonoBehaviour
{
    [Header("Archivo de Inputs")]
    public InputActionAsset archivoInputPrincipal;

    public GameObject panelDeControles;

    [Header("Listas de la UI")]
    public GameObject listaTeclado;
    public GameObject listaGamepad;

    private string rutaDeGuardado = "ControlesPersonalizados";
    private bool usandoGamepad = false;

    private void Start()
    {
        if (archivoInputPrincipal != null)
        {
            string teclasGuardadas = PlayerPrefs.GetString(rutaDeGuardado, string.Empty);
            if (!string.IsNullOrEmpty(teclasGuardadas))
            {
                archivoInputPrincipal.LoadBindingOverridesFromJson(teclasGuardadas);
            }
        }
        ActualizarVisibilidadListas();
    }

    private void Update()
    {
        // Detecta el Gamepad
        if (Gamepad.current != null && (
            Gamepad.current.buttonSouth.wasPressedThisFrame || Gamepad.current.buttonEast.wasPressedThisFrame ||
            Gamepad.current.buttonWest.wasPressedThisFrame || Gamepad.current.buttonNorth.wasPressedThisFrame ||
            Gamepad.current.leftStick.ReadValue().sqrMagnitude > 0.1f || Gamepad.current.dpad.ReadValue().sqrMagnitude > 0.1f))
        {
            if (!usandoGamepad)
            {
                usandoGamepad = true;
                ActualizarVisibilidadListas();
            }
        }

        // Detecta el Teclado o Mouse
        if ((Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame) ||
            (Mouse.current != null && (Mouse.current.delta.ReadValue().sqrMagnitude > 0.05f || Mouse.current.leftButton.wasPressedThisFrame)))
        {
            if (usandoGamepad)
            {
                usandoGamepad = false;
                ActualizarVisibilidadListas();
            }
        }
    }

    private void ActualizarVisibilidadListas()
    {
        if (listaTeclado != null) listaTeclado.SetActive(!usandoGamepad);
        if (listaGamepad != null) listaGamepad.SetActive(usandoGamepad);

        // Cada vez que cambiamos de lista, iniciamos la reparación de la navegación
        StartCoroutine(RutinaArreglarNavegacion());
    }

    private System.Collections.IEnumerator RutinaArreglarNavegacion()
    {
        // 1. Esperamos un "frame" para asegurarnos de que Unity ya ocultó los botones viejos
        yield return null;

        // 2. Buscamos el menú principal y le pedimos que vuelva a tejer la red circular
        MainMenuController menuManager = FindAnyObjectByType<MainMenuController>();
        if (menuManager != null && panelDeControles != null)
        {
            menuManager.SetupCircularNavigation(panelDeControles);

            // 3. Forzamos la selección del primer botón visible de la lista actual
            // para que no te quedes atorado sin poder moverte
            GameObject listaActiva = usandoGamepad ? listaGamepad : listaTeclado;
            if (listaActiva != null && UnityEngine.EventSystems.EventSystem.current != null)
            {
                UnityEngine.UI.Button primerBoton = listaActiva.GetComponentInChildren<UnityEngine.UI.Button>();
                if (primerBoton != null)
                {
                    UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(primerBoton.gameObject);
                }
            }
        }
    }

    public void RestablecerValoresPorDefecto()
    {
        if (archivoInputPrincipal == null) return;
        PlayerPrefs.DeleteKey(rutaDeGuardado);
        PlayerPrefs.Save();

        foreach (var mapa in archivoInputPrincipal.actionMaps)
        {
            mapa.RemoveAllBindingOverrides();
        }

        BotonRebind[] todosLosBotones = FindObjectsByType<BotonRebind>(FindObjectsSortMode.None);
        foreach (var boton in todosLosBotones)
        {
            boton.ActualizarUI();
        }
    }
}