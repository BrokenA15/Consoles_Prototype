using UnityEngine;

[System.Serializable]
public struct AsignacionDeIcono
{
    
    public string rutaDelBoton;
    public Sprite iconoVisual;
}

[CreateAssetMenu(fileName = "BaseDatosIconosUI", menuName = "UI/Base de Datos de Iconos")]
public class BaseDeDatosIconosSO : ScriptableObject
{
    public AsignacionDeIcono[] listaDeIconos;

    public Sprite ObtenerIcono(string ruta)
    {
        
        foreach (var item in listaDeIconos)
        {
            if (item.rutaDelBoton == ruta) return item.iconoVisual;
        }
        return null;
    }
}