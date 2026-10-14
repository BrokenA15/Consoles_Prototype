using UnityEngine;

public class CargadorDeProgreso : MonoBehaviour
{
    [Header("Bases de Datos (Arrastra aquí TODOS tus ScriptableObjects)")]
    public WeaponData[] todasLasArmas;
    public HabilidadSO[] todasLasHabilidades;

    private void Start()
    {
        // 1. Verificamos en qué slot estamos jugando actualmente
        int slotQueEstamosJugando = SaveManager.slotActual;

        // Si entraste a la escena directamente desde el editor sin pasar por el menú, evita errores
        if (slotQueEstamosJugando == -1) return;

        // 2. Leemos los textos (strings) guardados en PlayerPrefs
        string nombreArmaGuardada = PlayerPrefs.GetString("Slot" + slotQueEstamosJugando + "_Arma", "Ninguna");
        string nombreHabilidadGuardada = PlayerPrefs.GetString("Slot" + slotQueEstamosJugando + "_Habilidad", "Ninguna");

        // 3. Equipamos el arma
        if (nombreArmaGuardada != "Ninguna")
        {
            EquiparArmaPorNombre(nombreArmaGuardada);
        }

        // 4. Equipamos la habilidad
        if (nombreHabilidadGuardada != "Ninguna")
        {
            EquiparHabilidadPorNombre(nombreHabilidadGuardada);
        }
    }

    private void EquiparArmaPorNombre(string nombreArma)
    {
        // En lugar de buscar PlayerShoot, buscamos el PlayerWeaponManager
        PlayerWeaponManager managerDeArmas = GetComponent<PlayerWeaponManager>();

        if (managerDeArmas == null)
        {
            Debug.LogError("No se encontró el PlayerWeaponManager en el Jugador.");
            return;
        }

        // Buscamos el arma en nuestro arreglo comparando el nombre
        foreach (WeaponData arma in todasLasArmas)
        {
            if (arma.name == nombreArma)
            {
                // Usamos la función EquipWeapon del manager, que se encarga de todo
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

        // Buscamos la habilidad en nuestro arreglo comparando el nombre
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