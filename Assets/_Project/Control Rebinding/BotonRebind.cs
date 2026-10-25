using UnityEngine;
using UnityEngine.UI; // <-- Importante para usar Image
using UnityEngine.InputSystem;
using TMPro;

public class BotonRebind : MonoBehaviour
{
    [Header("Configuración del Input")]
    public InputActionReference accionAReasignar;
    public int indiceBinding = 0;
    public string grupoDeControl = "Keyboard&Mouse";

    [Header("Elementos de la UI")]
    public BaseDeDatosIconosSO baseDeDatosIconos; // <-- Tu nuevo Scriptable Object
    public Image imagenDelBoton;                  // <-- El componente Image donde saldrá el icono
    public TMP_Text textoDeLaTeclaActual;         // <-- Lo dejamos como respaldo
    public GameObject pantallaDeEspera;

    private InputActionRebindingExtensions.RebindingOperation operacionRebind;
    private string rutaDeGuardado = "ControlesPersonalizados";

    private void Start()
    {
        string teclasGuardadas = PlayerPrefs.GetString(rutaDeGuardado, string.Empty);
        if (!string.IsNullOrEmpty(teclasGuardadas))
        {
            accionAReasignar.action.actionMap.LoadBindingOverridesFromJson(teclasGuardadas);
        }

        ActualizarUI(); // Actualizamos al cargar
        if (pantallaDeEspera != null) pantallaDeEspera.SetActive(false);
    }

    public void IniciarRebind()
    {
        if (pantallaDeEspera != null) pantallaDeEspera.SetActive(true);
        accionAReasignar.action.Disable();

        operacionRebind = accionAReasignar.action.PerformInteractiveRebinding(indiceBinding)
            .WithControlsExcluding("Mouse")
            .WithBindingGroup(grupoDeControl)
            .OnComplete(operacion => TerminarRebind())
            .OnCancel(operacion => TerminarRebind())
            .Start();
    }

    private void TerminarRebind()
    {
        operacionRebind.Dispose();
        accionAReasignar.action.Enable();

        ActualizarUI(); // Actualizamos al terminar de presionar la nueva tecla
        if (pantallaDeEspera != null) pantallaDeEspera.SetActive(false);

        string nuevosControles = accionAReasignar.action.actionMap.SaveBindingOverridesAsJson();
        PlayerPrefs.SetString(rutaDeGuardado, nuevosControles);
        PlayerPrefs.Save();
    }

    // --- AQUÍ ESTÁ LA MAGIA VISUAL ---
    private void ActualizarUI()
    {
        // Obtenemos cómo llama Unity a la tecla (ej. "<Keyboard>/shift")
        string ruta = accionAReasignar.action.bindings[indiceBinding].effectivePath;

        if (baseDeDatosIconos != null && imagenDelBoton != null)
        {
            Sprite iconoEncontrado = baseDeDatosIconos.ObtenerIcono(ruta);

            if (iconoEncontrado != null)
            {
                // Si encontramos el sprite, encendemos la imagen y apagamos el texto
                imagenDelBoton.sprite = iconoEncontrado;
                imagenDelBoton.enabled = true;
                if (textoDeLaTeclaActual != null) textoDeLaTeclaActual.gameObject.SetActive(false);
            }
            else
            {
                // Si cambiaste a una tecla rara que no dibujaste, mostramos el texto como plan B
                imagenDelBoton.enabled = false;
                if (textoDeLaTeclaActual != null)
                {
                    textoDeLaTeclaActual.gameObject.SetActive(true);
                    textoDeLaTeclaActual.text = accionAReasignar.action.GetBindingDisplayString(indiceBinding);
                }
            }
        }
    }
}