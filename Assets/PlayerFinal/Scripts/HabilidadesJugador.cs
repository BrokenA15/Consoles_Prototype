using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HabilidadesJugador : MonoBehaviour
{
    public HabilidadSO[] listaDeHabilidades;
    public HabilidadSO habilidadEquipada;
    private bool _enRecarga = false;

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
    private float _timerCooldown = 0f;
    private bool cooldownTimerActive;
    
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
        if (!_enRecarga || habilidadEquipada == null)
            return;
        
        if (cooldownTimerActive && !IsPaused())
        {
            _timerCooldown = Mathf.Max(0f, _timerCooldown - Time.deltaTime);
        }
        
        if (barraCooldownUI == null)
            return;
        
        float totalCooldown = habilidadEquipada.tiempoRecarga;
        
        if (cooldownTimerActive && totalCooldown > 0f)
        {
            barraCooldownUI.fillAmount = Mathf.Clamp01(1f - _timerCooldown / totalCooldown);
        }
        else
        {
            barraCooldownUI.fillAmount = 0f;
        }

        barraCooldownUI.color = colorRecargando;
    }
    public void UsarHabilidad()
    {
        if (habilidadEquipada == null || _enRecarga) return;

        StartCoroutine(RutinaHabilidad(habilidadEquipada));
    }

    private IEnumerator RutinaHabilidad(HabilidadSO habilidadUsada)
    {
        if (habilidadUsada == null)
            yield break;
        
        _enRecarga = true;
        cooldownTimerActive = false;
        _timerCooldown = 0f;
        
        if (barraCooldownUI != null)
        {
            barraCooldownUI.fillAmount = 0f;
            barraCooldownUI.color = colorRecargando;
        }
        
        if (habilidadUsada.abilitySound != null && AudioManager.instance != null)
        {
            AudioManager.instance.PlaySFX(habilidadUsada.abilitySound);
        }

        yield return StartCoroutine(habilidadUsada.Ejecutar(this));
        
        _timerCooldown = Mathf.Max(0f, habilidadUsada.tiempoRecarga);
        cooldownTimerActive = _timerCooldown > 0f;
        yield return new WaitForSeconds(habilidadUsada.tiempoRecarga);
        
        if (_timerCooldown > 0f)
        {
            yield return PauseUtility.WaitForSecondsPausable(
                _timerCooldown
            );
        }

        _enRecarga = false;
        cooldownTimerActive = false;
        _timerCooldown = 0f;

        ResetearCooldownVisual();
    }

    public void EquiparHabilidadPorIndice(int indice)
    {
        if (indice >= 0 && indice < listaDeHabilidades.Length)
        {
            habilidadEquipada = listaDeHabilidades[indice];
            BestiaryManager.Instance?.DiscoverAbility(habilidadEquipada);
            _enRecarga = false;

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
            _enRecarga = false;

            if (habilidadEquipada is PocionConsumibleSO)
            {
                cantidadPociones = 3;
            }
        }
    }


    private void ResetearCooldownVisual()
    {
        _enRecarga = false;
        cooldownTimerActive = false;
        _timerCooldown = 0f;
        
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
    
    private bool IsPaused()
    {
        return PauseManager.Instance != null &&
               PauseManager.Instance.IsPaused;
    }
}