using System.Collections;
using UnityEngine;
using TMPro;

public class ControlResolucion : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private TMP_Dropdown dropdownResolucion;

    [Header("Resoluciones disponibles")]
    private readonly Vector2Int[] resoluciones =
    {
        new Vector2Int(1920, 1080),
        new Vector2Int(1280, 720),
    };

    [SerializeField] private ControlCalidadURP controlCalidad;

    private const string PREF_RESOLUCION = "ResolucionSeleccionada";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void AplicarResolucionInicialBuild()
    {
        int indiceGuardado = PlayerPrefs.GetInt(PREF_RESOLUCION, 0);
        int ancho = indiceGuardado == 1 ? 1280 : 1920;
        int alto = indiceGuardado == 1 ? 720 : 1080;

        FullScreenMode modo = Screen.fullScreen
            ? FullScreenMode.ExclusiveFullScreen
            : FullScreenMode.Windowed;

        Screen.SetResolution(ancho, alto, modo);
    }

    private void Start()
    {
        if (dropdownResolucion == null)
        {
            Debug.LogError("No se asigno el Dropdown de resolucion.");
            return;
        }

        dropdownResolucion.ClearOptions();

        dropdownResolucion.AddOptions(new System.Collections.Generic.List<string>
        {
            "1920 x 1080",
            "1280 x 720",
        });

        int indiceGuardado = PlayerPrefs.GetInt(PREF_RESOLUCION, 0);
        indiceGuardado = Mathf.Clamp(indiceGuardado, 0, resoluciones.Length - 1);

        dropdownResolucion.SetValueWithoutNotify(indiceGuardado);
        dropdownResolucion.RefreshShownValue();

        AplicarResolucion(indiceGuardado);

        dropdownResolucion.onValueChanged.AddListener(CambiarResolucion);
    }

    public void CambiarResolucion(int indice)
    {
        AplicarResolucion(indice);

        PlayerPrefs.SetInt(PREF_RESOLUCION, indice);
        PlayerPrefs.Save();
    }

    private void AplicarResolucion(int indice)
    {
        if (indice < 0 || indice >= resoluciones.Length)
            return;

        Vector2Int resolucion = resoluciones[indice];

        FullScreenMode modo = Screen.fullScreen
            ? FullScreenMode.ExclusiveFullScreen
            : FullScreenMode.Windowed;

        Screen.SetResolution(resolucion.x, resolucion.y, modo);

        if (gameObject.activeInHierarchy)
        {
            StartCoroutine(ReconstruirCanvasAlSiguienteFrame());
        }

        if (controlCalidad != null)
        {
            controlCalidad.AplicarCalidad(indice);
        }
    }

    private IEnumerator ReconstruirCanvasAlSiguienteFrame()
    {
        yield return null;

        if (Camera.main != null)
        {
            Camera.main.ResetAspect();
        }

        Canvas.ForceUpdateCanvases();
    }

    private void OnDestroy()
    {
        if (dropdownResolucion != null)
        {
            dropdownResolucion.onValueChanged.RemoveListener(CambiarResolucion);
        }
    }
}