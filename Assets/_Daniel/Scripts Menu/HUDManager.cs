using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HUDManager : MonoBehaviour
{
    [Header("Referencias del Jugador")]
    public PlayerShoot2 playerShoot;
    public HabilidadesJugador2 habilidadesJugador;

    [Header("UI de Armas")]
    public Image iconoArmaActual;
    public TextMeshProUGUI textoArmaActual;
    public Sprite iconoArmaVacio; // <-- Nueva variable para el sprite vacío del arma

    [Header("UI de Habilidades")]
    public Image iconoHabilidadActual;
    public TextMeshProUGUI textoHabilidadActual;
    public TextMeshProUGUI textoCantidadPociones;

    [Header("Sprites / Iconos para las Habilidades (IDs 1 al 9)")]
    public Sprite iconoDashFisico;
    public Sprite iconoDashSuave;
    public Sprite iconoPocionConsumible;
    public Sprite iconoPocionCooldown;
    public Sprite iconoIntercambioArmas;
    public Sprite iconoMelee;
    public Sprite iconoEscudoArea;
    public Sprite iconoBuffDaño;
    public Sprite iconoBuffVelocidad;
    public Sprite iconoVacio;

    void Update()
    {
        ActualizarHUDArmas();
        ActualizarHUDHabilidades();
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
                    iconoArmaActual.enabled = true; // Aseguramos que la imagen esté encendida

                    if (arma.weaponIcon != null)
                    {
                        iconoArmaActual.sprite = arma.weaponIcon;
                    }
                    else
                    {
                        // Si el arma existe pero no tiene icono asignado, mostramos el vacío
                        iconoArmaActual.sprite = iconoArmaVacio;
                    }
                }
            }
            else
            {
                if (textoArmaActual != null) textoArmaActual.text = "";

                if (iconoArmaActual != null)
                {
                    iconoArmaActual.enabled = true; // Aseguramos que se muestre el recuadro
                    iconoArmaActual.sprite = iconoArmaVacio; // Asignamos el sprite vacío si no hay arma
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

            switch (id)
            {
                case 1: nombreHabilidad = "Dash Físico"; spriteSeleccionado = iconoDashFisico; break;
                case 2: nombreHabilidad = "Dash Suave"; spriteSeleccionado = iconoDashSuave; break;
                case 3: nombreHabilidad = "Poción Consumible"; spriteSeleccionado = iconoPocionConsumible; break;
                case 4: nombreHabilidad = "Poción Cooldown"; spriteSeleccionado = iconoPocionCooldown; break;
                case 5: nombreHabilidad = "Intercambio Armas"; spriteSeleccionado = iconoIntercambioArmas; break;
                case 6: nombreHabilidad = "Melee"; spriteSeleccionado = iconoMelee; break;
                case 7: nombreHabilidad = "Escudo Área"; spriteSeleccionado = iconoEscudoArea; break;
                case 8: nombreHabilidad = "Buff Daño"; spriteSeleccionado = iconoBuffDaño; break;
                case 9: nombreHabilidad = "Buff Velocidad"; spriteSeleccionado = iconoBuffVelocidad; break;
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