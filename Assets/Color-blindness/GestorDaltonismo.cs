using UnityEngine;
using UnityEngine.Rendering; // <--- Librería de Volúmenes URP
using UnityEngine.Rendering.Universal;

public class GestorDaltonismo : MonoBehaviour
{
    [Header("El volumen global de tu escena")]
    public Volume volumenPrincipal; // <--- Ahora usa el Volume de URP

    [Header("Perfiles de Filtros URP")]
    public VolumeProfile perfilDefault;
    public VolumeProfile perfilProtanopia;
    public VolumeProfile perfilDeuteranopia;
    public VolumeProfile perfilTritanopia;

    private void Start()
    {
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
            case 0: volumenPrincipal.sharedProfile = perfilDefault; break;
            case 1: volumenPrincipal.sharedProfile = perfilProtanopia; break;
            case 2: volumenPrincipal.sharedProfile = perfilDeuteranopia; break;
            case 3: volumenPrincipal.sharedProfile = perfilTritanopia; break;
        }

        PlayerPrefs.SetInt("FiltroDaltonismo", indice);
        PlayerPrefs.Save();
    }
}