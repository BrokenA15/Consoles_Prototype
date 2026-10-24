using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class SaveManager : MonoBehaviour
{
    public static int slotActual = -1;

    [Header("Configuracion")]
    public string nombreEscenaJuego = "Nivel1";

    [Header("Textos de los Botones Load")]
    public TextMeshProUGUI textoSlot1;
    public TextMeshProUGUI textoSlot2;
    public TextMeshProUGUI textoSlot3;

    private static readonly string[] bossIDs =
    {
        "BossCrab",
        "BossShark",
        "BossEels",
        "BossJellyFish",
        "BossSeaHorse",
        "BossOctopus"
    };

    private void Start()
    {
        ActualizarTextosMenuCarga();
    }
    
    public void AlDarlePlay()
    {
        if (PlayerPrefs.GetInt("Slot1_Ocupado", 0) == 0) slotActual = 1;
        else if (PlayerPrefs.GetInt("Slot2_Ocupado", 0) == 0) slotActual = 2;
        else if (PlayerPrefs.GetInt("Slot3_Ocupado", 0) == 0) slotActual = 3;
        
        else
        {
            Debug.LogWarning("No hay slots vacíos. Borra una partida antes de crear otra.");

            return;
        }
        
        LimpiarDerrotasJefes(slotActual);
        PlayerPrefs.DeleteKey($"Slot{slotActual}_Arma");
        PlayerPrefs.DeleteKey($"Slot{slotActual}_Habilidad");

        PlayerPrefs.SetInt("Slot" + slotActual + "_Ocupado", 1);
        PlayerPrefs.Save();

        ActualizarTextosMenuCarga();
    }

    public void CargarPartida(int numeroDeSlot)
    {
        if (numeroDeSlot < 1 || numeroDeSlot > 3)
            return;
        
        if (PlayerPrefs.GetInt("Slot" + numeroDeSlot + "_Ocupado", 0) == 1)
        {
            slotActual = numeroDeSlot;
            SceneManager.LoadScene(nombreEscenaJuego);
        }
        else
        {
            Debug.Log("Este slot esta Empty, no se puede cargar.");
        }
    }
    
    public void BorrarPartida(int numeroDeSlot)
    {
        if (numeroDeSlot < 1 || numeroDeSlot > 3)
        {
            return;
        }
        
        PlayerPrefs.SetInt("Slot" + numeroDeSlot + "_Ocupado", 0);

        PlayerPrefs.DeleteKey("Slot" + numeroDeSlot + "_Arma");
        PlayerPrefs.DeleteKey("Slot" + numeroDeSlot + "_Habilidad");

        LimpiarDerrotasJefes(numeroDeSlot);

        PlayerPrefs.Save();

        if (slotActual == numeroDeSlot)
            slotActual = -1;
        
        ActualizarTextosMenuCarga();
    }

    private static void LimpiarDerrotasJefes(int numeroDeSlot)
    {
        foreach (string bossID in bossIDs)
        {
            string key = $"Slot{numeroDeSlot}_{bossID}_Defeated";
            PlayerPrefs.DeleteKey(key);
        }

        PlayerPrefs.Save();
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

    public static void GuardarProgresoJugador(string nombreArma, string nombreHabilidad)
    {
        if (slotActual == -1) return;

        PlayerPrefs.SetString("Slot" + slotActual + "_Arma", nombreArma);
        PlayerPrefs.SetString("Slot" + slotActual + "_Habilidad", nombreHabilidad);
        PlayerPrefs.SetInt("Slot" + slotActual + "_Ocupado", 1);

        PlayerPrefs.Save();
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