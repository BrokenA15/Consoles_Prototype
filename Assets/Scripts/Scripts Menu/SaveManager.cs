using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class SaveManager : MonoBehaviour
{
    // El slotActual sobrevive entre escenas automáticamente gracias a que es "static"
    public static int slotActual = -1;

    [Header("Configuración")]
    public string nombreEscenaJuego = "Nivel1";

    [Header("Textos de los Botones Load")]
    public TextMeshProUGUI textoSlot1;
    public TextMeshProUGUI textoSlot2;
    public TextMeshProUGUI textoSlot3;

    private void Start()
    {
        ActualizarTextosMenuCarga();
    }

    // =========================================================
    // 1. FUNCIONES PARA EL MENÚ PRINCIPAL
    // =========================================================

    public void AlDarlePlay()
    {
        // 1. Buscamos el primer slot vacío
        if (PlayerPrefs.GetInt("Slot1_Ocupado", 0) == 0) slotActual = 1;
        else if (PlayerPrefs.GetInt("Slot2_Ocupado", 0) == 0) slotActual = 2;
        else if (PlayerPrefs.GetInt("Slot3_Ocupado", 0) == 0) slotActual = 3;
        else slotActual = 1;

        // 2. Marcamos que ESTE slot ahora tiene una partida en curso
        PlayerPrefs.SetInt("Slot" + slotActual + "_Ocupado", 1);
        PlayerPrefs.Save();

        // 3. Actualizamos los textos 
        ActualizarTextosMenuCarga();
    }

    public void CargarPartida(int numeroDeSlot)
    {
        if (PlayerPrefs.GetInt("Slot" + numeroDeSlot + "_Ocupado", 0) == 1)
        {
            slotActual = numeroDeSlot;
            SceneManager.LoadScene(nombreEscenaJuego);
        }
        else
        {
            Debug.Log("Este slot está Empty, no se puede cargar.");
        }
    }

    // =========================================================
    // 3. FUNCIÓN PARA BORRAR PARTIDAS
    // =========================================================

    public void BorrarPartida(int numeroDeSlot)
    {
        // 1. Regresamos el slot a 0 (desocupado)
        PlayerPrefs.SetInt("Slot" + numeroDeSlot + "_Ocupado", 0);

        // 2. Borramos los datos de arma y habilidad asociados a este slot
        PlayerPrefs.DeleteKey("Slot" + numeroDeSlot + "_Arma");
        PlayerPrefs.DeleteKey("Slot" + numeroDeSlot + "_Habilidad");

        PlayerPrefs.DeleteKey($"Slot{numeroDeSlot}_BossCrab_Defeated");
        PlayerPrefs.DeleteKey($"Slot{numeroDeSlot}_BossShark_Defeated");
        PlayerPrefs.DeleteKey($"Slot{numeroDeSlot}_BossEel_Defeated");
        PlayerPrefs.DeleteKey($"Slot{numeroDeSlot}_BossJellyFish_Defeated");
        PlayerPrefs.DeleteKey($"Slot{numeroDeSlot}_BossSeaHorse_Defeated");
        PlayerPrefs.DeleteKey($"Slot{numeroDeSlot}_BossOctopus_Defeated");

        // 3. Guardamos los cambios en el disco
        PlayerPrefs.Save();

        // 4. Actualizamos los textos para que el botón vuelva a decir "Empty" en la pantalla
        ActualizarTextosMenuCarga();

        Debug.Log("Se borró la partida del Slot " + numeroDeSlot);
    }

    public void ActualizarTextosMenuCarga()
    {
        if (textoSlot1 != null)
            textoSlot1.text = PlayerPrefs.GetInt("Slot1_Ocupado", 0) == 1 ? "Partida 1" : "Empty";

        if (textoSlot2 != null)
            textoSlot2.text = PlayerPrefs.GetInt("Slot2_Ocupado", 0) == 1 ? "Partida 2" : "Empty";

        if (textoSlot3 != null)
            textoSlot3.text = PlayerPrefs.GetInt("Slot3_Ocupado", 0) == 1 ? "Partida 3" : "Empty";
    }

    // =========================================================
    // 2. FUNCIONES PARA USAR DURANTE EL JUEGO (COFRES)
    // =========================================================

    public static void GuardarProgresoJugador(string nombreArma, string nombreHabilidad)
    {
        if (slotActual == -1) return;

        PlayerPrefs.SetString("Slot" + slotActual + "_Arma", nombreArma);
        PlayerPrefs.SetString("Slot" + slotActual + "_Habilidad", nombreHabilidad);
        PlayerPrefs.SetInt("Slot" + slotActual + "_Ocupado", 1);

        PlayerPrefs.Save();
        Debug.Log("Se guardó en el Slot " + slotActual + " el arma: " + nombreArma + " y habilidad: " + nombreHabilidad);
    }

    public static void GuardarJefeDerrotado(string bossID)
    {
        if (slotActual < 1 || slotActual > 3)
        {
            Debug.LogWarning(
                "No hay una partida seleccionada para guardar la derrota."
            );
            return;
        }

        if (string.IsNullOrEmpty(bossID))
            return;

        string key = $"Slot{slotActual}_{bossID}_Defeated";

        PlayerPrefs.SetInt(key, 1);
        PlayerPrefs.Save();

        Debug.Log($"Derrota guardada: {key}");
    }

    public static bool JefeDerrotado(string bossID)
    {
        if (slotActual < 1 || slotActual > 3)
            return false;

        if (string.IsNullOrEmpty(bossID))
            return false;

        string key = $"Slot{slotActual}_{bossID}_Defeated";

        return PlayerPrefs.GetInt(key, 0) == 1;
    }
}