using System.Collections;
using UnityEngine;

public abstract class HabilidadSO : ScriptableObject
{
    [Header("Datos Generales")]
    public string nombreHabilidad;
    public Sprite iconoHabilidad;
    public float tiempoRecarga;

    // Obliga a cada habilidad a tener su propia lógica
    public abstract IEnumerator Ejecutar(HabilidadesJugador jugador);
}