using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.EventSystems; // ¡IMPORTANTE! Necesario para detectar la selección

// Agregamos las interfaces al lado del MonoBehaviour
public class BotonRebind : MonoBehaviour, ISelectHandler, IDeselectHandler, IPointerEnterHandler, IPointerExitHandler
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

    // NUEVA VARIABLE: Guarda el tamaño original del botón
    private Vector3 escalaOriginal;

    private void Start()
    {
        // Guardamos su tamaño al iniciar el juego
        escalaOriginal = transform.localScale;

        ActualizarUI();
        if (pantallaDeEspera != null) pantallaDeEspera.SetActive(false);
    }

    // --- ¡LA MAGIA VISUAL AQUÍ! ---

    // 1. Cuando el MANDO (o teclado) selecciona este botón:
    public void OnSelect(BaseEventData eventData)
    {
        transform.localScale = escalaOriginal * 1.2f; // Crece un 20%
    }

    // 2. Cuando el MANDO se quita de este botón:
    public void OnDeselect(BaseEventData eventData)
    {
        transform.localScale = escalaOriginal; // Regresa a la normalidad
    }

    // 3. Cuando el RATÓN pasa por encima:
    public void OnPointerEnter(PointerEventData eventData)
    {
        transform.localScale = escalaOriginal * 1.2f;
    }

    // 4. Cuando el RATÓN sale del botón:
    public void OnPointerExit(PointerEventData eventData)
    {
        transform.localScale = escalaOriginal;
    }
    // -------------------------------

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

        if (baseDeDatosIconos != null && baseDeDatosIconos.ObtenerIcono(nuevaRuta) == null)
        {
            Debug.LogWarning("La tecla " + nuevaRuta + " no tiene ícono. Rechazada.");
            teclaRechazada = true;
        }

        if (!teclaRechazada && RevisarSiEsDuplicada(nuevaRuta))
        {
            Debug.LogWarning("La tecla " + nuevaRuta + " ya está en uso. Rechazada.");
            teclaRechazada = true;
        }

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

        StartCoroutine(DevolverFoco());
    }

    private IEnumerator DevolverFoco()
    {
        yield return new WaitForEndOfFrame();

        MainMenuController menuManager = FindAnyObjectByType<MainMenuController>();
        if (menuManager != null)
        {
            menuManager.CambiarBotonPorDefecto(GetComponent<Selectable>());
        }
        else if (UnityEngine.EventSystems.EventSystem.current != null)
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