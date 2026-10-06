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
    [HideInInspector] public float multiplicadorDanoActual = 1f;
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
        // Si no hay nada equipado o estamos en recarga, no hacemos nada
        if (habilidadEquipada == null || enRecarga) return;

        // Le ENVIAMOS la habilidad directamente a la corrutina como parámetro
        StartCoroutine(RutinaHabilidad(habilidadEquipada));
    }

    // Al pedir un parámetro (HabilidadSO habilidadUsada), esta variable se vuelve independiente
    private IEnumerator RutinaHabilidad(HabilidadSO habilidadUsada)
    {
        enRecarga = true;

        // Seguro extra anti-errores
        if (habilidadUsada != null)
        {
            // 1. Ejecutamos usando la habilidad que nos enviaron al inicio
            yield return StartCoroutine(habilidadUsada.Ejecutar(this));

            // 2. Esperamos su cooldown leyendo la misma habilidad del inicio
            yield return new WaitForSeconds(habilidadUsada.tiempoRecarga);
        }

        // 3. Liberamos la recarga (incluso si la poción se acabó, esto se ejecutará)
        enRecarga = false;
    }

    // --- CÓMO CAMBIAR DE HABILIDAD EN PLENO JUEGO ---
    public void EquiparHabilidadPorIndice(int indice)
    {
        if (indice >= 0 && indice < listaDeHabilidades.Length)
        {
            habilidadEquipada = listaDeHabilidades[indice];
            enRecarga = false;

            // NUEVO: Si la habilidad que acabamos de equipar es una poción, rellenamos el contador
            if (habilidadEquipada is PocionConsumibleSO)
            {
                cantidadPociones = 3;
            }

            Debug.Log($"<color=cyan>Habilidad Equipada: {habilidadEquipada.nombreHabilidad}</color>");
        }
    }

    public void EquiparHabilidad(HabilidadSO nuevaHabilidad)
    {
        if (nuevaHabilidad != null)
        {
            habilidadEquipada = nuevaHabilidad;
            enRecarga = false;

            // NUEVO: Si la habilidad que acabamos de equipar es una poción, rellenamos el contador
            if (habilidadEquipada is PocionConsumibleSO)
            {
                cantidadPociones = 3;
            }

            Debug.Log($"<color=cyan>Habilidad Equipada: {habilidadEquipada.nombreHabilidad}</color>");
        }
    }

    // --- FUNCIONES DE APOYO PARA LAS HABILIDADES ---
    public void IntercambiarArma()
    {
        // 1. Leemos el arma directamente de PlayerShoot (que es quien recibe el arma del cofre)
        if (scriptDisparo == null) return;

        WeaponData armaEnMano = scriptDisparo.CurrentWeapon;

        // 2. El seguro de manos vacías ahora sí sabrá que el cofre te dio un arma
        if (armaEnMano == null)
        {
            Debug.Log("<color=yellow>No puedes cambiar de arma si tienes las manos vacías.</color>");
            return;
        }

        // 3. Preparamos el bolsillo si está vacío o si tiene la misma arma por error
        if (armaEnBolsillo == null || armaEnBolsillo == armaEnMano)
        {
            armaEnBolsillo = ObtenerArmaDiferente(armaEnMano);
        }

        // 4. Hacemos el intercambio inyectando la nueva arma directo al PlayerShoot
        scriptDisparo.SetWeapon(armaEnBolsillo);
        armaEnBolsillo = armaEnMano;

        Debug.Log($"¡Arma intercambiada! Ahora disparas con {scriptDisparo.CurrentWeapon.name}");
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