using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;

public class BotonRebind : MonoBehaviour
{
    public InputActionReference accionAReasignar;
    public int indiceBinding = 0;
    public string grupoDeControl = "Keyboard&Mouse";

    public BaseDeDatosIconosSO baseDeDatosIconos;
    public Image imagenDelBoton;
    public TMP_Text textoDeLaTeclaActual;
    public GameObject pantallaDeEspera;

    private InputActionRebindingExtensions.RebindingOperation operacionRebind;
    private string rutaDeGuardado = "ControlesPersonalizados";

    private void Start()
    {
        ActualizarUI();
        if (pantallaDeEspera != null) pantallaDeEspera.SetActive(false);
    }

    public void IniciarRebind()
    {
        if (pantallaDeEspera != null) pantallaDeEspera.SetActive(true);
        accionAReasignar.action.Disable();
        StartCoroutine(RutinaDeEspera());
    }

    private IEnumerator RutinaDeEspera()
    {
        yield return new WaitForSeconds(0.15f);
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

        string nuevosControles = accionAReasignar.action.actionMap.SaveBindingOverridesAsJson();
        PlayerPrefs.SetString(rutaDeGuardado, nuevosControles);
        PlayerPrefs.Save();
    }

    public void ActualizarUI()
    {
        string ruta = accionAReasignar.action.bindings[indiceBinding].effectivePath;
        Debug.Log("El botón " + gameObject.name + " está leyendo la ruta: " + ruta);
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