using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using System.Collections.Generic;
using UnityEngine.UI;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance { get; private set; }
    public static int slotActual = -1;
    public static bool creandoNuevaPartida = false;
    public static bool BloquearBackMenu { get; private set; }

    public static bool PanelConfirmacionAbierto =>
        Instance != null && Instance.panelConfirmacion != null && Instance.panelConfirmacion.activeInHierarchy;

    private int slotPendiente = -1;

    [Header("Conexión con el Menú Principal")]
    [Tooltip("Arrastra aquí el objeto que tiene el MainMenuController")]
    public MainMenuController controladorMenu;

    [Header("Configuracion")]
    public string nombreEscenaJuego = "Nivel1";
    public GameObject pantallaSlots;

    public GameObject primerBotonPantallaSlots;
    public GameObject panelConfirmacion;
    public GameObject primerBotonConfirmacion;

    [Header("Textos de los Botones Load")]
    public TextMeshProUGUI textoSlot1;
    public TextMeshProUGUI textoSlot2;
    public TextMeshProUGUI textoSlot3;

    private static readonly string[] bossIDs = { "BossCrab", "BossShark", "BossEels", "BossJellyFish", "BossSeaHorse", "BossOctopus" };

    [System.Serializable]
    private class BestiarySaveData
    {
        public List<string> discoveredIDs = new List<string>();
    }

    private void Awake()
    {
        Instance = this;
    }

    private void OnEnable()
    {
        LocalizationSettings.SelectedLocaleChanged += OnLanguageChanged;
        ActualizarTextosMenuCarga();
    }

    private void OnDisable()
    {
        LocalizationSettings.SelectedLocaleChanged -= OnLanguageChanged;
        BloquearBackMenu = false;
    }

    private void OnLanguageChanged(Locale locale)
    {
        ActualizarTextosMenuCarga();
    }

    private void Start()
    {
        ActualizarTextosMenuCarga();
        if (panelConfirmacion != null) panelConfirmacion.SetActive(false);
    }

    private void Update()
    {
        if (panelConfirmacion != null && panelConfirmacion.activeInHierarchy)
        {
            bool backPressed = (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) ||
                               (Gamepad.current != null && Gamepad.current.buttonEast.wasPressedThisFrame);

            if (backPressed)
            {
                BloquearBackMenu = true;
                CancelarSobreescritura();
            }
        }
    }

    private void LateUpdate()
    {
        if (BloquearBackMenu)
        {
            BloquearBackMenu = false;
        }
    }

    private void BloquearFondo(bool bloquear)
    {
        if (pantallaSlots != null)
        {
            Selectable[] todosLosBotones = pantallaSlots.GetComponentsInChildren<Selectable>(true);
            foreach (Selectable boton in todosLosBotones)
            {
                if (panelConfirmacion != null && !boton.transform.IsChildOf(panelConfirmacion.transform))
                {
                    boton.interactable = !bloquear;
                }
            }
        }
    }

    public void BotonNuevaPartidaPresionado()
    {
        bool slot1Vacio = PlayerPrefs.GetInt("Slot1_Ocupado", 0) == 0;
        bool slot2Vacio = PlayerPrefs.GetInt("Slot2_Ocupado", 0) == 0;
        bool slot3Vacio = PlayerPrefs.GetInt("Slot3_Ocupado", 0) == 0;

        if (slot1Vacio && slot2Vacio && slot3Vacio)
        {
            EjecutarSobreescritura(1);
        }
        else
        {
            creandoNuevaPartida = true;
            if (controladorMenu != null)
            {
                controladorMenu.OpenLoadGame();
            }
        }
    }

    public void BotonCargarPartidaPresionado()
    {
        creandoNuevaPartida = false;
    }

    public void SeleccionarSlot(int numeroDeSlot)
    {
        if (numeroDeSlot < 1 || numeroDeSlot > 3) return;

        if (creandoNuevaPartida)
        {
            if (PlayerPrefs.GetInt("Slot" + numeroDeSlot + "_Ocupado", 0) == 1)
            {
                slotPendiente = numeroDeSlot;
                if (panelConfirmacion != null)
                {
                    panelConfirmacion.SetActive(true);
                    BloquearFondo(true);

                    if (controladorMenu != null && primerBotonConfirmacion != null)
                    {
                        controladorMenu.CambiarBotonPorDefecto(primerBotonConfirmacion.GetComponent<Selectable>());
                    }
                }
            }
            else
            {
                EjecutarSobreescritura(numeroDeSlot);
            }
        }
        else
        {
            if (PlayerPrefs.GetInt("Slot" + numeroDeSlot + "_Ocupado", 0) == 1)
            {
                slotActual = numeroDeSlot;
                SceneManager.LoadScene(nombreEscenaJuego);
            }
        }
    }

    public void ConfirmarSobreescritura()
    {
        if (slotPendiente != -1)
        {
            BloquearFondo(false);
            EjecutarSobreescritura(slotPendiente);
        }
    }

    public void CancelarSobreescritura()
    {
        slotPendiente = -1;
        if (panelConfirmacion != null)
        {
            panelConfirmacion.SetActive(false);
            BloquearFondo(false);

            if (controladorMenu != null && primerBotonPantallaSlots != null)
            {
                controladorMenu.CambiarBotonPorDefecto(primerBotonPantallaSlots.GetComponent<Selectable>());
            }
        }
    }

    private void EjecutarSobreescritura(int slotElegido)
    {
        slotActual = slotElegido;

        LimpiarDerrotasJefes(slotActual);
        CleanBestiary(slotActual);
        PlayerPrefs.DeleteKey($"Slot{slotActual}_Arma");
        PlayerPrefs.DeleteKey($"Slot{slotActual}_Habilidad");
        PlayerPrefs.DeleteKey(GetTutorialKey(slotActual));

        PlayerPrefs.SetInt("Slot" + slotActual + "_Ocupado", 1);
        PlayerPrefs.Save();

        SceneManager.LoadScene(nombreEscenaJuego);
    }

    public void BorrarPartida(int numeroDeSlot)
    {
        if (numeroDeSlot < 1 || numeroDeSlot > 3) return;

        PlayerPrefs.SetInt("Slot" + numeroDeSlot + "_Ocupado", 0);
        PlayerPrefs.DeleteKey("Slot" + numeroDeSlot + "_Arma");
        PlayerPrefs.DeleteKey("Slot" + numeroDeSlot + "_Habilidad");
        PlayerPrefs.DeleteKey(GetTutorialKey(numeroDeSlot));

        LimpiarDerrotasJefes(numeroDeSlot);
        CleanBestiary(numeroDeSlot);
        PlayerPrefs.Save();

        if (slotActual == numeroDeSlot) slotActual = -1;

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

    private string ObtenerTextoEmpty()
    {
        string idioma = "es";
        if (LocalizationSettings.SelectedLocale != null) idioma = LocalizationSettings.SelectedLocale.Identifier.Code.ToLower();
        switch (idioma) { case "en": return "Empty"; case "fr": return "Vide"; case "ja": return "空き"; case "tr": return "Boş"; default: return "Vacío"; }
    }

    private string ObtenerTextoPartida()
    {
        string idioma = "es";
        if (LocalizationSettings.SelectedLocale != null) idioma = LocalizationSettings.SelectedLocale.Identifier.Code.ToLower();
        switch (idioma) { case "en": return "Save"; case "fr": return "Partie"; case "ja": return "データ"; case "tr": return "Kayıt"; default: return "Partida"; }
    }

    public void ActualizarTextosMenuCarga()
    {
        string textoEmpty = ObtenerTextoEmpty();
        string textoPartida = ObtenerTextoPartida();

        if (textoSlot1 != null) textoSlot1.text = PlayerPrefs.GetInt("Slot1_Ocupado", 0) == 1 ? $"{textoPartida} 1" : textoEmpty;
        if (textoSlot2 != null) textoSlot2.text = PlayerPrefs.GetInt("Slot2_Ocupado", 0) == 1 ? $"{textoPartida} 2" : textoEmpty;
        if (textoSlot3 != null) textoSlot3.text = PlayerPrefs.GetInt("Slot3_Ocupado", 0) == 1 ? $"{textoPartida} 3" : textoEmpty;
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
        if (slotActual < 1 || slotActual > 3) return;
        if (string.IsNullOrEmpty(bossID)) return;
        string key = $"Slot{slotActual}_{bossID}_Defeated";
        PlayerPrefs.SetInt(key, 1);

        if (bossID == "BossJellyFish")
        {
            PlayerPrefs.SetInt(GetTutorialKey(slotActual), 1);
        }

        PlayerPrefs.Save();
    }

    public static bool JefeDerrotado(string bossID)
    {
        if (slotActual < 1 || slotActual > 3) return false;
        if (string.IsNullOrEmpty(bossID)) return false;
        string key = $"Slot{slotActual}_{bossID}_Defeated";
        return PlayerPrefs.GetInt(key, 0) == 1;
    }

    private static string GetTutorialKey(int slot) => $"Slot{slot}_TutorialCompletado";

    public static void MarcarTutorialCompletado()
    {
        if (slotActual < 1 || slotActual > 3) return;
        PlayerPrefs.SetInt(GetTutorialKey(slotActual), 1);
        PlayerPrefs.Save();
    }

    public static bool TutorialCompletado()
    {
        if (slotActual < 1 || slotActual > 3) return false;
        return PlayerPrefs.GetInt(GetTutorialKey(slotActual), 0) == 1 || JefeDerrotado("BossJellyFish");
    }

    private static string GetBestiarySaveKey(int slot) { return $"Slot{slot}_Bestiary"; }

    private static BestiarySaveData LoadBestiaryData(int slot)
    {
        string json = PlayerPrefs.GetString(GetBestiarySaveKey(slot), "");
        if (string.IsNullOrEmpty(json)) return new BestiarySaveData();
        BestiarySaveData data = JsonUtility.FromJson<BestiarySaveData>(json);
        if (data == null) data = new BestiarySaveData();
        if (data.discoveredIDs == null) data.discoveredIDs = new List<string>();
        return data;
    }

    public static bool RegisterKnownCreature(string creatureID)
    {
        if (slotActual < 1 || slotActual > 3) return false;
        if (string.IsNullOrWhiteSpace(creatureID)) return false;
        BestiarySaveData data = LoadBestiaryData(slotActual);
        if (data.discoveredIDs.Contains(creatureID)) return false;
        data.discoveredIDs.Add(creatureID);
        string json = JsonUtility.ToJson(data);
        PlayerPrefs.SetString(GetBestiarySaveKey(slotActual), json);
        PlayerPrefs.Save();
        return true;
    }

    public static bool DiscoverCreature(string creatureID)
    {
        if (slotActual < 1 || slotActual > 3) return false;
        if (string.IsNullOrWhiteSpace(creatureID)) return false;
        BestiarySaveData data = LoadBestiaryData(slotActual);
        return data.discoveredIDs.Contains(creatureID);
    }

    public static List<string> ObtainKnownCreatures()
    {
        if (slotActual < 1 || slotActual > 3) return new List<string>();
        BestiarySaveData data = LoadBestiaryData(slotActual);
        return new List<string>(data.discoveredIDs);
    }

    public static void CleanBestiary(int slot)
    {
        if (slot < 1 || slot > 3) return;
        PlayerPrefs.DeleteKey(GetBestiarySaveKey(slot));
        PlayerPrefs.Save();
    }
}