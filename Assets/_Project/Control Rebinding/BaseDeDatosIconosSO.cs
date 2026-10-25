using UnityEngine;

[System.Serializable]
public struct AsignacionDeIcono
{
    [Tooltip("La ruta interna de Unity, ej: <Keyboard>/space o <Gamepad>/buttonSouth")]
    public string rutaDelBoton;
    public Sprite iconoVisual;
}

[CreateAssetMenu(fileName = "BaseDatosIconosUI", menuName = "UI/Base de Datos de Iconos")]
public class BaseDeDatosIconosSO : ScriptableObject
{
    public AsignacionDeIcono[] listaDeIconos;

    public Sprite ObtenerIcono(string ruta)
    {
        // Busca en la lista si tenemos un icono dibujado para esa tecla
        foreach (var item in listaDeIconos)
        {
            if (item.rutaDelBoton == ruta) return item.iconoVisual;
        }
        return null;
    }
}