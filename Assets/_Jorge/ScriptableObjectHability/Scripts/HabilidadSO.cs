using System.Collections;
using UnityEngine;

public abstract class HabilidadSO : ScriptableObject
{
    [Header("Datos Generales")] 
    public string LocalizationAbilityKey;
    public string nombreHabilidad;
    public Sprite iconoHabilidad;
    public float tiempoRecarga;
    public Sprite abilityIcon;
    

    // Obliga a cada habilidad a tener su propia l�gica
    public abstract IEnumerator Ejecutar(HabilidadesJugador jugador);
}