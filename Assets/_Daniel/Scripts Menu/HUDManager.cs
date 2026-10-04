using UnityEngine;
using UnityEngine.UI;
using TMPro;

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
            WeaponData arma = playerShoot.GetType().GetField("currentWeapon", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.GetValue(playerShoot) as WeaponData;

            if (arma != null)
            {
                if (textoArmaActual != null)
                {
                    textoArmaActual.text = string.IsNullOrEmpty(arma.weaponName) ? arma.name : arma.weaponName;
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
            int id = habilidadesJugador.idHabilidadEquipada;
            string nombreHabilidad = "";
            Sprite spriteSeleccionado = iconoVacio;

            if (diccionarioHabilidades != null && diccionarioHabilidades.TryGetValue(id, out DatosHabilidad datos))
            {
                nombreHabilidad = datos.nombre;
                spriteSeleccionado = datos.icono != null ? datos.icono : iconoVacio;
            }

            if (textoHabilidadActual != null)
            {
                textoHabilidadActual.text = nombreHabilidad;
            }

            if (iconoHabilidadActual != null)
            {
                iconoHabilidadActual.enabled = true;
                iconoHabilidadActual.sprite = spriteSeleccionado;
            }

            if (textoCantidadPociones != null)
            {
                if (id == 3)
                {
                    textoCantidadPociones.gameObject.SetActive(true);
                    textoCantidadPociones.text = "Pociones: " + habilidadesJugador.cantidadPociones;
                }
                else
                {
                    textoCantidadPociones.gameObject.SetActive(false);
                }
            }
        }
    }
}