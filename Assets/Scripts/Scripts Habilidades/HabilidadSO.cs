using System.Collections;
using UnityEngine;

public abstract class HabilidadSO : ScriptableObject
{
    [Header("Datos Generales")] 
    public string LocalizationAbilityKey;
    public string nombreHabilidad;
    public float tiempoRecarga;
    public Sprite abilityIcon;
    public AudioClip abilitySound;


   
    public abstract IEnumerator Ejecutar(HabilidadesJugador jugador);
}