using UnityEngine;
using UnityEngine.Rendering.PostProcessing; // <--- Esta es la librería correcta para tu paquete

public class GestorDaltonismo : MonoBehaviour
{
    [Header("El volumen global de tu escena")]
    public PostProcessVolume volumenPrincipal;

    [Header("Perfiles de Filtros")]
    public PostProcessProfile perfilDefault;
    public PostProcessProfile perfilProtanopia;
    public PostProcessProfile perfilDeuteranopia;
    public PostProcessProfile perfilTritanopia;

    private void Start()
    {
        // Al cargar la escena, leemos el filtro guardado (0 si es la primera vez que juega)
        int filtroGuardado = PlayerPrefs.GetInt("FiltroDaltonismo", 0);
        AplicarFiltro(filtroGuardado);
    }

    public void ActivarDefault() => AplicarFiltro(0);
    public void ActivarProtanopia() => AplicarFiltro(1);
    public void ActivarDeuteranopia() => AplicarFiltro(2);
    public void ActivarTritanopia() => AplicarFiltro(3);

    private void AplicarFiltro(int indice)
    {
        switch (indice)
        {
            case 0: volumenPrincipal.profile = perfilDefault; break;
            case 1: volumenPrincipal.profile = perfilProtanopia; break;
            case 2: volumenPrincipal.profile = perfilDeuteranopia; break;
            case 3: volumenPrincipal.profile = perfilTritanopia; break;
        }

        PlayerPrefs.SetInt("FiltroDaltonismo", indice);
        PlayerPrefs.Save();

        Debug.Log($"Filtro de daltonismo guardado: {indice}");
    }
}