using UnityEngine;

public class CargadorDeProgreso : MonoBehaviour
{
    [Header("Bases de Datos (Arrastra aquí TODOS tus ScriptableObjects)")]
    public WeaponData[] todasLasArmas;
    public HabilidadSO[] todasLasHabilidades;

    private void Start()
    {
        
        int slotQueEstamosJugando = SaveManager.slotActual;

        
        if (slotQueEstamosJugando == -1) return;

        
        string nombreArmaGuardada = PlayerPrefs.GetString("Slot" + slotQueEstamosJugando + "_Arma", "Ninguna");
        string nombreHabilidadGuardada = PlayerPrefs.GetString("Slot" + slotQueEstamosJugando + "_Habilidad", "Ninguna");

        
        if (nombreArmaGuardada != "Ninguna")
        {
            EquiparArmaPorNombre(nombreArmaGuardada);
        }

        
        if (nombreHabilidadGuardada != "Ninguna")
        {
            EquiparHabilidadPorNombre(nombreHabilidadGuardada);
        }
    }

    private void EquiparArmaPorNombre(string nombreArma)
    {
        
        PlayerWeaponManager managerDeArmas = GetComponent<PlayerWeaponManager>();

        if (managerDeArmas == null)
        {
            Debug.LogError("No se encontró el PlayerWeaponManager en el Jugador.");
            return;
        }

        
        foreach (WeaponData arma in todasLasArmas)
        {
            if (arma.name == nombreArma)
            {
                
                managerDeArmas.EquipWeapon(arma);
                Debug.Log("Arma cargada desde memoria y lista para disparar: " + arma.name);
                return;
            }
        }
    }

    private void EquiparHabilidadPorNombre(string nombreHabilidad)
    {
        HabilidadesJugador scriptHabilidades = GetComponent<HabilidadesJugador>();
        if (scriptHabilidades == null) return;

        
        foreach (HabilidadSO habilidad in todasLasHabilidades)
        {
            if (habilidad.name == nombreHabilidad)
            {
                scriptHabilidades.EquiparHabilidad(habilidad);
                Debug.Log("Habilidad cargada desde memoria: " + habilidad.name);
                return;
            }
        }
    }
}