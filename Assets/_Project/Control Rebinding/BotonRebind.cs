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

    private string rutaDeGuardado = "ControlesPersonalizados";
    private string rutaAnterior;
    private bool teniaOverride;

    private void Start()
    {
        ActualizarUI();
        if (pantallaDeEspera != null) pantallaDeEspera.SetActive(false);
    }

    public void IniciarRebind()
    {
        if (pantallaDeEspera != null) pantallaDeEspera.SetActive(true);

        teniaOverride = !string.IsNullOrEmpty(accionAReasignar.action.bindings[indiceBinding].overridePath);
        rutaAnterior = teniaOverride ? accionAReasignar.action.bindings[indiceBinding].overridePath : accionAReasignar.action.bindings[indiceBinding].path;

        accionAReasignar.action.Disable();
        StartCoroutine(RutinaDeEspera());
    }

    private IEnumerator RutinaDeEspera()
    {
        yield return new WaitForSeconds(0.15f);

        accionAReasignar.action.PerformInteractiveRebinding(indiceBinding)
            .WithBindingGroup(grupoDeControl)
            .OnComplete(operacion => TerminoRebind(operacion))
            .OnCancel(operacion => TerminoRebind(operacion))
            .Start();
    }

    private void TerminoRebind(InputActionRebindingExtensions.RebindingOperation operacion)
    {
        string nuevaRuta = accionAReasignar.action.bindings[indiceBinding].overridePath;
        if (string.IsNullOrEmpty(nuevaRuta)) nuevaRuta = accionAReasignar.action.bindings[indiceBinding].path;

        bool teclaRechazada = false;

        // Validación 1: ¿Existe en la BD?
        if (baseDeDatosIconos != null && baseDeDatosIconos.ObtenerIcono(nuevaRuta) == null)
        {
            Debug.LogWarning("La tecla " + nuevaRuta + " no tiene ícono. Rechazada.");
            teclaRechazada = true;
        }

        // Validación 2: ¿Duplicada?
        if (!teclaRechazada && RevisarSiEsDuplicada(nuevaRuta))
        {
            Debug.LogWarning("La tecla " + nuevaRuta + " ya está en uso. Rechazada.");
            teclaRechazada = true;
        }

        // Aplicamos el resultado
        if (teclaRechazada)
        {
            if (teniaOverride)
                accionAReasignar.action.ApplyBindingOverride(indiceBinding, rutaAnterior);
            else
                accionAReasignar.action.RemoveBindingOverride(indiceBinding);

            StartCoroutine(MostrarErrorVisual());
        }
        else
        {
            string nuevosControles = accionAReasignar.action.actionMap.SaveBindingOverridesAsJson();
            PlayerPrefs.SetString(rutaDeGuardado, nuevosControles);
            PlayerPrefs.Save();
        }

        operacion.Dispose();
        accionAReasignar.action.Enable();

        if (pantallaDeEspera != null) pantallaDeEspera.SetActive(false);
        ActualizarUI();

        // Le damos un frame de respiro a Unity antes de devolver el foco al gamepad
        StartCoroutine(DevolverFoco());
    }

    private IEnumerator DevolverFoco()
    {
        yield return null;

        if (UnityEngine.EventSystems.EventSystem.current != null)
        {
            UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(this.gameObject);
        }
    }

    private bool RevisarSiEsDuplicada(string rutaNueva)
    {
        foreach (InputAction accion in accionAReasignar.action.actionMap.actions)
        {
            for (int i = 0; i < accion.bindings.Count; i++)
            {
                if (accion.name == accionAReasignar.action.name && i == indiceBinding) continue;

                string rutaAComparar = accion.bindings[i].overridePath;
                if (string.IsNullOrEmpty(rutaAComparar)) rutaAComparar = accion.bindings[i].path;

                if (!string.IsNullOrEmpty(rutaAComparar) && rutaAComparar == rutaNueva) return true;
            }
        }
        return false;
    }

    public void ActualizarUI()
    {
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

    private IEnumerator MostrarErrorVisual()
    {
        if (imagenDelBoton == null) yield break;

        Color colorOriginal = imagenDelBoton.color;
        Vector3 posicionOriginal = imagenDelBoton.transform.localPosition;

        imagenDelBoton.color = new Color(1f, 0.3f, 0.3f);

        float tiempoVibracion = 0.3f;
        float tiempoTranscurrido = 0f;

        while (tiempoTranscurrido < tiempoVibracion)
        {
            float desplazamientoX = Random.Range(-7f, 7f);
            imagenDelBoton.transform.localPosition = posicionOriginal + new Vector3(desplazamientoX, 0, 0);

            tiempoTranscurrido += Time.unscaledDeltaTime;
            yield return null;
        }

        imagenDelBoton.transform.localPosition = posicionOriginal;
        imagenDelBoton.color = colorOriginal;
    }
}