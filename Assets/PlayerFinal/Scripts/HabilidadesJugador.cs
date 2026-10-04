using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HabilidadesJugador : MonoBehaviour
{
    [Header("Tu Inventario de Habilidades")]
    [Tooltip("Arrastra aquí los ScriptableObjects que hayas creado en tu proyecto")]
    public HabilidadSO[] listaDeHabilidades;

    [Header("Habilidad Activa Actual")]
    public HabilidadSO habilidadEquipada;
    private bool enRecarga = false;

    [Header("Variables de Partida (No en el SO)")]
    public int cantidadPociones = 3;
    [HideInInspector] public float multiplicadorDañoActual = 1f;
    public WeaponData[] armasPosibles;
    public WeaponData armaEnBolsillo;
    public LayerMask capaObstaculos;

    // Referencias públicas para que los ScriptableObjects puedan usarlas
    [HideInInspector] public Rigidbody2D rb;
    [HideInInspector] public MovimientoJugador movJugador;
    [HideInInspector] public PlayerHealth saludJugador;
    [HideInInspector] public Collider2D colJugador;
    [HideInInspector] public PlayerShoot scriptDisparo;
    [HideInInspector] public PlayerWeaponManager weaponManager;
    [HideInInspector] public float velocidadOriginal;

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
        // Ruleta inicial para el arma de bolsillo
        if (armasPosibles != null && armasPosibles.Length > 0)
        {
            armaEnBolsillo = ObtenerArmaDiferente(null);
        }

        // Equipar la primera habilidad por defecto (si hay alguna en la lista)
        if (listaDeHabilidades.Length > 0) EquiparHabilidadPorIndice(0);
    }

    public void UsarHabilidad()
    {
        if (habilidadEquipada == null || enRecarga) return;
        StartCoroutine(RutinaHabilidad());
    }

    private IEnumerator RutinaHabilidad()
    {
        enRecarga = true;

        // 1. Ejecutamos la lógica que esté escrita dentro del ScriptableObject actual
        yield return StartCoroutine(habilidadEquipada.Ejecutar(this));

        // 2. Esperamos su cooldown
        yield return new WaitForSeconds(habilidadEquipada.tiempoRecarga);
        enRecarga = false;
    }

    // --- CÓMO CAMBIAR DE HABILIDAD EN PLENO JUEGO ---
    public void EquiparHabilidadPorIndice(int indice)
    {
        if (indice >= 0 && indice < listaDeHabilidades.Length)
        {
            habilidadEquipada = listaDeHabilidades[indice];
            enRecarga = false;
            Debug.Log($"<color=cyan>Habilidad Equipada: {habilidadEquipada.nombreHabilidad}</color>");
        }
    }

    public void EquiparHabilidad(HabilidadSO nuevaHabilidad)
    {
        if (nuevaHabilidad != null)
        {
            habilidadEquipada = nuevaHabilidad;
            enRecarga = false;
            Debug.Log($"<color=cyan>Habilidad Equipada: {habilidadEquipada.nombreHabilidad}</color>");
        }
    }

    // --- FUNCIONES DE APOYO PARA LAS HABILIDADES ---
    public void IntercambiarArma()
    {
        if (weaponManager == null) return;
        WeaponData armaEnMano = weaponManager.CurrentWeapon;

        // FIX: Prohibimos usar el bolsillo si el jugador está desarmado.
        // Esto obliga al jugador a recoger un arma del piso primero, 
        // evitando que el bolsillo quede nulo y las armas se borren.
        if (armaEnMano == null)
        {
            Debug.Log("<color=yellow>No puedes cambiar de arma si tienes las manos vacías.</color>");
            return;
        }

        // Si el bolsillo está vacío o casualmente tiene la misma arma, generamos una distinta
        if (armaEnBolsillo == null || armaEnBolsillo == armaEnMano)
        {
            armaEnBolsillo = ObtenerArmaDiferente(armaEnMano);
        }

        // Ejecutamos el cambio
        armaEnBolsillo = weaponManager.IntercambiarConSecundaria(armaEnBolsillo);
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