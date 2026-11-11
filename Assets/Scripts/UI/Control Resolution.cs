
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
        new Vector2Int(800, 600)
    };

    [SerializeField] private ControlCalidadURP controlCalidad;

    private const string PREF_RESOLUCION = "ResolucionSeleccionada";

    private void Start()
    {
        // Comprobar que exista el Dropdown
        if (dropdownResolucion == null)
        {
            Debug.LogError("No se asigno el Dropdown de resolucion.");
            return;
        }

        // Configurar opciones
        dropdownResolucion.ClearOptions();

        dropdownResolucion.AddOptions(new System.Collections.Generic.List<string>
        {
            "1920 x 1080",
            "1280 x 720",
            "800 x 600"
        });

        // Recuperar la configuracion guardada
        int indiceGuardado = PlayerPrefs.GetInt(PREF_RESOLUCION, 0);

        indiceGuardado = Mathf.Clamp(
            indiceGuardado, 0, resoluciones.Length - 1
        );

        // Mostrar la seleccion guardada
        dropdownResolucion.SetValueWithoutNotify(indiceGuardado);
        dropdownResolucion.RefreshShownValue();

        // Aplicar resolucion inicial
        AplicarResolucion(indiceGuardado);

        // Escuchar cambios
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

        Screen.SetResolution(
            resolucion.x,
            resolucion.y,
            Screen.fullScreenMode
        );

        Debug.Log(
            "Resolucion aplicada: " +
            resolucion.x + " x " + resolucion.y
        );

        if (controlCalidad != null)
        {
            controlCalidad.AplicarCalidad(indice);
        }
    }

    private void OnDestroy()
    {
        if (dropdownResolucion != null)
        {
            dropdownResolucion.onValueChanged.RemoveListener(
                CambiarResolucion
            );
        }
    }
}
