using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HabilidadesJugador : MonoBehaviour
{
    public HabilidadSO[] listaDeHabilidades;
    public HabilidadSO habilidadEquipada;
    private bool enRecarga = false;

    public int cantidadPociones = 3;
    [HideInInspector] public float multiplicadorDanoActual = 1f;
    public WeaponData[] armasPosibles;
    public WeaponData armaEnBolsillo;
    public LayerMask capaObstaculos;

    [HideInInspector] public Rigidbody2D rb;
    [HideInInspector] public MovimientoJugador movJugador;
    [HideInInspector] public PlayerHealth saludJugador;
    [HideInInspector] public Collider2D colJugador;
    [HideInInspector] public PlayerShoot scriptDisparo;
    [HideInInspector] public PlayerWeaponManager weaponManager;
    [HideInInspector] public float velocidadOriginal;

    [Header("UI del Cooldown")]
    public Image barraCooldownUI;
    public Color colorLista = Color.white;
    public Color colorRecargando = new Color(1f, 1f, 1f, 0.5f);
    private float timerCooldown = 0f;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        movJugador = GetComponent<MovimientoJugador>();
        saludJugador = GetComponent<PlayerHealth>();
        colJugador = GetComponent<Collider2D>();
        scriptDisparo = GetComponent<PlayerShoot>();
        weaponManager = GetComponent<PlayerWeaponManager>();

        if (movJugador != null) velocidadOriginal = movJugador.velocidadBase;
    }

    void Start()
    {
        if (armasPosibles != null && armasPosibles.Length > 0)
        {
            armaEnBolsillo = ObtenerArmaDiferente(null);
        }

        if (listaDeHabilidades.Length > 0) EquiparHabilidadPorIndice(0);

        if (barraCooldownUI != null)
        {
            barraCooldownUI.fillAmount = 1f;
            barraCooldownUI.color = colorLista;
        }
    }


    // NUEVO: Bloque Update para actualizar la barra en tiempo real
    void Update()
    {
        if (enRecarga && habilidadEquipada != null && barraCooldownUI != null)
        {
            // Reducimos el tiempo
            timerCooldown -= Time.deltaTime;

            // Evitamos divisiones por cero en habilidades instantáneas
            if (habilidadEquipada.tiempoRecarga > 0f)
            {
                // Calcula el progreso visual (1f = lleno, 0f = vacío)
                barraCooldownUI.fillAmount = 1f - (timerCooldown / habilidadEquipada.tiempoRecarga);
            }

            barraCooldownUI.color = colorRecargando;

            // Cuando termina la recarga, restablecemos los valores visuales
            if (timerCooldown <= 0f)
            {
                barraCooldownUI.fillAmount = 1f;
                barraCooldownUI.color = colorLista;
            }
        }
    }
    public void UsarHabilidad()
    {
        if (habilidadEquipada == null || enRecarga) return;

        StartCoroutine(RutinaHabilidad(habilidadEquipada));
    }

    private IEnumerator RutinaHabilidad(HabilidadSO habilidadUsada)
    {
        enRecarga = true;

        timerCooldown = habilidadUsada.tiempoRecarga;
        if (barraCooldownUI != null)
        {
            barraCooldownUI.fillAmount = 0f;
        }

        if (habilidadUsada != null)
        {
            if (habilidadUsada.abilitySound != null && AudioManager.instance != null)
            {
                AudioManager.instance.PlaySFX(habilidadUsada.abilitySound);
            }

            yield return StartCoroutine(habilidadUsada.Ejecutar(this));
            yield return new WaitForSeconds(habilidadUsada.tiempoRecarga);
        }

        enRecarga = false;
    }

    public void EquiparHabilidadPorIndice(int indice)
    {
        if (indice >= 0 && indice < listaDeHabilidades.Length)
        {
            habilidadEquipada = listaDeHabilidades[indice];
            BestiaryManager.Instance?.DiscoverAbility(habilidadEquipada);
            enRecarga = false;

            if (habilidadEquipada is PocionConsumibleSO)
            {
                cantidadPociones = 3;
            }
        }
    }

    public void EquiparHabilidad(HabilidadSO nuevaHabilidad)
    {
        if (nuevaHabilidad != null)
        {
            habilidadEquipada = nuevaHabilidad;
            BestiaryManager.Instance?.DiscoverAbility(nuevaHabilidad);
            enRecarga = false;

            if (habilidadEquipada is PocionConsumibleSO)
            {
                cantidadPociones = 3;
            }
        }
    }


    // NUEVO: Función auxiliar para reiniciar el estado cuando se cambia de arma/habilidad
    private void ResetearCooldownVisual()
    {
        enRecarga = false;
        timerCooldown = 0f;
        if (barraCooldownUI != null)
        {
            barraCooldownUI.fillAmount = 1f;
            barraCooldownUI.color = colorLista;
        }
    }

    public void IntercambiarArma()
    {
        if (scriptDisparo == null) return;

        WeaponData armaEnMano = scriptDisparo.CurrentWeapon;

        if (armaEnMano == null) return;

        if (armaEnBolsillo == null || armaEnBolsillo == armaEnMano)
        {
            armaEnBolsillo = ObtenerArmaDiferente(armaEnMano);
        }

        scriptDisparo.SetWeapon(armaEnBolsillo);
        armaEnBolsillo = armaEnMano;
    }

    private WeaponData ObtenerArmaDiferente(WeaponData armaAEvitar)
    {
        List<WeaponData> candidatas = new List<WeaponData>();
        foreach (var w in armasPosibles)
        {
            if (w != null && w != armaAEvitar) candidatas.Add(w);
        }
        return candidatas.Count > 0 ? candidatas[Random.Range(0, candidatas.Count)] : armasPosibles[0];
    }
}