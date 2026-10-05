using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Localization.Settings;

public class HUDManager : MonoBehaviour
{
    public PlayerShoot playerShoot;
    public HabilidadesJugador habilidadesJugador;

    public Image iconoArmaActual;
    public TextMeshProUGUI textoArmaActual;
    public Sprite iconoArmaVacio;

    public Image iconoHabilidadActual;
    public TextMeshProUGUI textoHabilidadActual;
    public TextMeshProUGUI textoCantidadPociones;

    [System.Serializable]
    public struct DatosHabilidad
    {
        public int id;
        public string nombre;
        public Sprite icono;
    }

    public Sprite iconoVacio;
    [SerializeField] private DatosHabilidad[] catalogoHabilidades;

    private System.Collections.Generic.Dictionary<int, DatosHabilidad> diccionarioHabilidades;

    void Awake()
    {
        InicializarDiccionarioHabilidades();
    }

    void Update()
    {
        ActualizarHUDArmas();
        ActualizarHUDHabilidades();
    }

    private void InicializarDiccionarioHabilidades()
    {
        diccionarioHabilidades = new System.Collections.Generic.Dictionary<int, DatosHabilidad>();
        if (catalogoHabilidades != null)
        {
            foreach (var habilidad in catalogoHabilidades)
            {
                if (!diccionarioHabilidades.ContainsKey(habilidad.id))
                {
                    diccionarioHabilidades.Add(habilidad.id, habilidad);
                }
            }
        }
    }

    private void ActualizarHUDArmas()
    {
        if (playerShoot != null)
        {
            WeaponData arma = playerShoot.GetType().GetField("currentWeapon", 
                System.Reflection.BindingFlags.NonPublic | System.Reflection.
                    BindingFlags.Instance)?.GetValue(playerShoot) as WeaponData;

            if (arma != null)
            {
                if (textoArmaActual != null)
                {
                    if (!string.IsNullOrEmpty(arma.localizationKey))
                    {
                        textoArmaActual.text = LocalizationSettings.StringDatabase.GetLocalizedString(
                            "Languages", arma.localizationKey);
                    }
                    else
                    {
                        textoArmaActual.text = !string.IsNullOrEmpty(arma.weaponName) ? arma.weaponName : arma.name;
                    }
                }

                if (iconoArmaActual != null)
                {
                    iconoArmaActual.enabled = true;
                    iconoArmaActual.sprite = arma.weaponIcon != null ? arma.weaponIcon : iconoArmaVacio;
                }
            }
            else
            {
                if (textoArmaActual != null) textoArmaActual.text = "";

                if (iconoArmaActual != null)
                {
                    iconoArmaActual.enabled = true;
                    iconoArmaActual.sprite = iconoArmaVacio;
                }
            }
        }
    }

    private void ActualizarHUDHabilidades()
    {
        if (habilidadesJugador != null)
        {
            string textoNombreFinal = "";
            Sprite spriteSeleccionado = iconoVacio;
            int idConvertido = 0;

            if (habilidadesJugador.habilidadEquipada != null)
            {
                var habilidad = habilidadesJugador.habilidadEquipada;
                if (!string.IsNullOrEmpty(habilidad.LocalizationAbilityKey))
                {
                    textoNombreFinal = LocalizationSettings.StringDatabase.GetLocalizedString(
                        "Languages", habilidad.LocalizationAbilityKey);
                }
                else
                {
                    textoNombreFinal = habilidad.nombreHabilidad;
                }
                
                spriteSeleccionado = habilidad.abilityIcon != null ? 
                    habilidad.abilityIcon : iconoVacio;
                
                if (habilidadesJugador.listaDeHabilidades != null)
                {
                    for (int i = 0; i < habilidadesJugador.listaDeHabilidades.Length; i++)
                    {
                        if (habilidadesJugador.listaDeHabilidades[i] == habilidad)
                        {
                            idConvertido = i + 1;
                            break;
                        }
                    }
                }
            }

            if (textoHabilidadActual != null)
            {
                textoHabilidadActual.text = textoNombreFinal;
            }

            if (iconoHabilidadActual != null)
            {
                iconoHabilidadActual.enabled = true;
                iconoHabilidadActual.sprite = spriteSeleccionado;
            }

            if (textoCantidadPociones != null)
            {
                if (idConvertido == 3)
                {
                    textoCantidadPociones.gameObject.SetActive(true);
                    textoCantidadPociones.text = "" + habilidadesJugador.cantidadPociones;
                }
                else
                {
                    textoCantidadPociones.gameObject.SetActive(false);
                }
            }
        }
    }
}