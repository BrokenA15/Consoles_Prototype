using UnityEngine;

public class ItemHabilidad : MonoBehaviour
{
    [Header("Configuración del Ítem")]
    [Tooltip("¿Qué ID de habilidad dará este objeto? (1, 2, 3 o 4)")]
    public int idQueOtorga = 1;

    // OnTriggerEnter2D detecta cuando algo atraviesa el objeto
    private void OnTriggerEnter2D(Collider2D otro)
    {
        // 1. Verificamos si el objeto que nos tocó tiene la etiqueta "Player"
        if (otro.CompareTag("Player"))
        {
            // 2. Buscamos el script de habilidades en el jugador
            HabilidadesJugador habilidades = otro.GetComponent<HabilidadesJugador>();

            if (habilidades != null)
            {
                // 3. Le ordenamos al jugador que se equipe este nuevo ID
                habilidades.EquiparHabilidad(idQueOtorga);

                // 4. (Opcional) Aquí podrías reproducir un sonido o partículas

                // 5. Destruimos el objeto recolectable de la escena
                Destroy(gameObject);
            }
        }
    }
}