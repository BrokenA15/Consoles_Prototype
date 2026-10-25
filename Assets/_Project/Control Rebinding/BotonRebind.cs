using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;

public class BotonRebind : MonoBehaviour
{
    [Header("Configuración del Input")]
    public InputActionReference accionAReasignar;

    [Tooltip("0 = Botón Normal. Para WASD: 1=Arriba, 2=Abajo, 3=Izquierda, 4=Derecha")]
    public int indiceBinding = 0;

    [Tooltip("Escribe 'Keyboard&Mouse' o 'Gamepad'")]
    public string grupoDeControl = "Keyboard&Mouse";

    [Header("Elementos de la UI")]
    public BaseDeDatosIconosSO baseDeDatosIconos;
    public Image imagenDelBoton;

    [Tooltip("OPCIONAL: Déjalo vacío en el Inspector para que no borre tus títulos (como la palabra 'Disparo')")]
    public TMP_Text textoDeLaTeclaActual;

    public GameObject pantallaDeEspera;

    private InputActionRebindingExtensions.RebindingOperation operacionRebind;
    private string rutaDeGuardado = "ControlesPersonalizados";

    private void Start()
    {
        // 1. Cargamos las configuraciones guardadas previamente
        string teclasGuardadas = PlayerPrefs.GetString(rutaDeGuardado, string.Empty);
        if (!string.IsNullOrEmpty(teclasGuardadas))
        {
            accionAReasignar.action.actionMap.LoadBindingOverridesFromJson(teclasGuardadas);
        }

        ActualizarUI();
        if (pantallaDeEspera != null) pantallaDeEspera.SetActive(false);
    }

    public void IniciarRebind()
    {
        if (pantallaDeEspera != null) pantallaDeEspera.SetActive(true);
        accionAReasignar.action.Disable();

        // 2. Iniciamos la pequeña pausa para evitar que el clic de la UI se asigne como botón
        StartCoroutine(RutinaDeEspera());
    }

    private IEnumerator RutinaDeEspera()
    {
        yield return new WaitForSeconds(0.15f);

        // 3. Ejecutamos el rebinding permitiendo cualquier tecla o clic del mouse
        operacionRebind = accionAReasignar.action.PerformInteractiveRebinding(indiceBinding)
            .WithBindingGroup(grupoDeControl)
            .OnComplete(operacion => TerminarRebind())
            .OnCancel(operacion => TerminarRebind())
            .Start();
    }

    private void TerminarRebind()
    {
        operacionRebind.Dispose();
        accionAReasignar.action.Enable();

        ActualizarUI();
        if (pantallaDeEspera != null) pantallaDeEspera.SetActive(false);

        // 4. Guardamos los cambios
        string nuevosControles = accionAReasignar.action.actionMap.SaveBindingOverridesAsJson();
        PlayerPrefs.SetString(rutaDeGuardado, nuevosControles);
        PlayerPrefs.Save();
    }

    public void ActualizarUI()
    {
        // 5. Obtenemos la ruta y buscamos el icono en la Base de Datos
        string ruta = accionAReasignar.action.bindings[indiceBinding].effectivePath;

        if (baseDeDatosIconos != null && imagenDelBoton != null)
        {
            Sprite iconoEncontrado = baseDeDatosIconos.ObtenerIcono(ruta);

            if (iconoEncontrado != null)
            {
                imagenDelBoton.sprite = iconoEncontrado;
                imagenDelBoton.enabled = true;

                if (textoDeLaTeclaActual != null) textoDeLaTeclaActual.gameObject.SetActive(false);
            }
            else
            {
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