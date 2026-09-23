using System.Collections;
using System.Collections.Generic; // Resuelve el error de List<>
using UnityEngine;

public class HabilidadesJugador2 : MonoBehaviour
{
    [Header("Gestor de Habilidades")]
    [Tooltip("ID 0 = Sin Habilidad, 1 = Dash Físico, 2 = Dash Suave, 3 = Poción Consumible, 4 = Poción Cooldown, 5 = Intercambio Armas, 6 = Melee, 7 = Escudo Área, 8 = Buff Daño, 9 = Buff Velocidad")]
    public int idHabilidadEquipada = 0;
    private bool enRecarga = false;

    private Rigidbody2D rb;
    private MovimientoJugador movJugador;
    private PlayerHealth2 saludJugador;
    private Collider2D colJugador;
    private PlayerShoot2 scriptDisparo;
    private PlayerWeaponManager2 weaponManager; // Resuelve el error de weaponManager

    private float velocidadOriginal;

    [Header("ID 1 - Dash Físico")]
    public float fuerzaDashFisico = 25f;
    public float duracionDashFisico = 0.15f;
    public float tiempoRecargaDashFisico = 1f;

    [Header("ID 2 - Dash Invulnerable Suave")]
    public float distanciaTeleport = 4f;
    public float duracionAnimacionDash = 0.15f;
    public float tiempoRecargaTeleport = 1f;
    public LayerMask capaObstaculos;

    [Header("ID 3 - Poción Consumible")]
    public float curaConsumible = 30f;
    public int cantidadPociones = 3;

    [Header("ID 4 - Poción con Cooldown")]
    public float curaCooldown = 20f;
    public float tiempoRecargaPocion = 8f;

    [Header("ID 5 - Intercambio de Armas")]
    [Tooltip("Lista de armas posibles para sortear.")]
    public WeaponData[] armasPosibles;
    [SerializeField] private WeaponData armaEnBolsillo;

    [Header("ID 6 - Melee Limpia-Balas")]
    public Transform puntoDisparo;
    public float tiempoRecargaMelee = 4f;
    public GameObject prefabEfectoMelee;

    [Header("ID 7 - Escudo en Área")]
    public GameObject prefabEscudoArea;
    public float duracionEscudoArea = 5f;
    public float tiempoRecargaEscudoArea = 12f;

    [Header("ID 8 - Aumento de Daño")]
    [Tooltip("1.5f significa daño x1.5 (150%)")]
    public float multiplicadorDaño = 1.5f;
    public float duracionBuffDaño = 5f;
    public float tiempoRecargaBuffDaño = 10f;
    [HideInInspector] public float multiplicadorDañoActual = 1f;

    [Header("ID 9 - Bonus de Velocidad")]
    [Tooltip("2f significa el doble de rápido")]
    public float multiplicadorVelocidad = 2f;
    public float duracionBonusVel = 8f;
    public float tiempoRecargaBonusVel = 12f;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        movJugador = GetComponent<MovimientoJugador>();
        saludJugador = GetComponent<PlayerHealth2>();
        colJugador = GetComponent<Collider2D>();
        scriptDisparo = GetComponent<PlayerShoot2>();
        weaponManager = GetComponent<PlayerWeaponManager2>();

        if (movJugador != null)
        {
            velocidadOriginal = movJugador.velocidadBase;
        }
    }

    public void UsarHabilidad()
    {
        if (idHabilidadEquipada <= 0) return;

        // La habilidad 5 siempre se ejecuta sin restricciones de recarga
        if (idHabilidadEquipada == 5)
        {
            IntercambiarArma();
            return;
        }

        if (idHabilidadEquipada == 3)
        {
            UsarPocionConsumible();
            return;
        }

        if (enRecarga) return;

        switch (idHabilidadEquipada)
        {
            case 1: StartCoroutine(RutinaDashFisico()); break;
            case 2: StartCoroutine(RutinaDashSuave()); break;
            case 4: StartCoroutine(RutinaPocionCooldown()); break;
            case 6: StartCoroutine(RutinaMeleeLimpiador()); break;
            case 7: StartCoroutine(RutinaEscudoArea()); break;
            case 8: StartCoroutine(RutinaAumentoDaño()); break;
            case 9: StartCoroutine(RutinaBonusVelocidad()); break;
            default: Debug.LogWarning("ID de habilidad no válido: " + idHabilidadEquipada); break;
        }
    }

    public void EquiparHabilidad(int nuevoID)
    {
        idHabilidadEquipada = nuevoID;
        enRecarga = false;

        if (nuevoID == 5)
        {
            PrepararArmaSecundaria();
        }

        Debug.Log($"<color=cyan>¡Habilidad ID {nuevoID} equipada!</color>");
    }

    private void PrepararArmaSecundaria()
    {
        if (armasPosibles == null || armasPosibles.Length == 0) return;

        if (weaponManager == null) weaponManager = GetComponent<PlayerWeaponManager2>();
        WeaponData armaEnMano = (weaponManager != null) ? weaponManager.CurrentWeapon : null;

        armaEnBolsillo = ObtenerArmaDiferente(armaEnMano);
        Debug.Log($"<color=yellow>[Arma Secundaria en Bolsillo]: {armaEnBolsillo.name}</color>");
    }

    private void IntercambiarArma()
    {
        if (weaponManager == null) weaponManager = GetComponent<PlayerWeaponManager2>();
        if (weaponManager == null) return;

        if (armasPosibles == null || armasPosibles.Length < 2)
        {
            Debug.LogWarning("[Habilidad 5] Asigna al menos 2 armas en 'Armas Posibles'.");
            return;
        }

        WeaponData armaEnMano = weaponManager.CurrentWeapon;

        // Si la secundaria en bolsillo no existe o es igual a la de la mano, busca una distinta
        if (armaEnBolsillo == null || armaEnBolsillo == armaEnMano)
        {
            armaEnBolsillo = ObtenerArmaDiferente(armaEnMano);
        }

        // Ejecuta el Swap a través de PlayerWeaponManager2
        armaEnBolsillo = weaponManager.IntercambiarConSecundaria(armaEnBolsillo);
    }

    private WeaponData ObtenerArmaDiferente(WeaponData armaAEvitar)
    {
        List<WeaponData> candidatas = new List<WeaponData>();
        foreach (var w in armasPosibles)
        {
            if (w != null && w != armaAEvitar)
            {
                candidatas.Add(w);
            }
        }

        if (candidatas.Count > 0)
        {
            return candidatas[Random.Range(0, candidatas.Count)];
        }

        return armasPosibles[0];
    }

    // ==========================================
    // LÓGICA DE OTRAS HABILIDADES
    // ==========================================

    private IEnumerator RutinaDashFisico()
    {
        enRecarga = true;
        if (movJugador != null) movJugador.puedeMoverse = false;

        Vector2 dirDash = (movJugador != null && movJugador.DireccionActual != Vector2.zero)
                          ? movJugador.DireccionActual : Vector2.right;

        if (rb != null) rb.linearVelocity = dirDash.normalized * fuerzaDashFisico;

        yield return new WaitForSeconds(duracionDashFisico);

        if (movJugador != null) movJugador.puedeMoverse = true;
        yield return new WaitForSeconds(tiempoRecargaDashFisico);
        enRecarga = false;
    }

    private IEnumerator RutinaDashSuave()
    {
        enRecarga = true;
        if (movJugador != null) movJugador.puedeMoverse = false;

        Vector2 dirDash = (movJugador != null && movJugador.DireccionActual != Vector2.zero)
                          ? movJugador.DireccionActual : Vector2.right;

        if (saludJugador != null) saludJugador.EstablecerInvulnerabilidad(true);
        if (colJugador != null) colJugador.enabled = false;

        Vector2 posicionInicial = transform.position;
        Vector2 posicionDestino = posicionInicial + (dirDash.normalized * distanciaTeleport);

        RaycastHit2D hit = Physics2D.Raycast(posicionInicial, dirDash.normalized, distanciaTeleport, capaObstaculos);
        if (hit.collider != null)
        {
            posicionDestino = hit.point - (dirDash.normalized * 0.3f);
        }

        float tiempoPasado = 0f;
        while (tiempoPasado < duracionAnimacionDash)
        {
            tiempoPasado += Time.deltaTime;
            float porcentaje = tiempoPasado / duracionAnimacionDash;
            float curvaSuave = 1f - Mathf.Pow(1f - porcentaje, 3f);
            transform.position = Vector2.Lerp(posicionInicial, posicionDestino, curvaSuave);
            yield return null;
        }

        transform.position = posicionDestino;
        yield return new WaitForSeconds(0.05f);

        if (saludJugador != null) saludJugador.EstablecerInvulnerabilidad(false);
        if (colJugador != null) colJugador.enabled = true;
        if (movJugador != null) movJugador.puedeMoverse = true;

        yield return new WaitForSeconds(tiempoRecargaTeleport);
        enRecarga = false;
    }

    private void UsarPocionConsumible()
    {
        if (cantidadPociones > 0 && saludJugador != null)
        {
            saludJugador.Curar(curaConsumible);
            cantidadPociones--;
            if (cantidadPociones <= 0) idHabilidadEquipada = 0;
        }
    }

    private IEnumerator RutinaPocionCooldown()
    {
        if (saludJugador == null) yield break;

        enRecarga = true;
        saludJugador.Curar(curaCooldown);
        yield return new WaitForSeconds(tiempoRecargaPocion);
        enRecarga = false;
    }

    private IEnumerator RutinaMeleeLimpiador()
    {
        enRecarga = true;

        if (prefabEfectoMelee != null && puntoDisparo != null)
        {
            GameObject efecto = Instantiate(prefabEfectoMelee, puntoDisparo.position, Quaternion.identity, transform);
            StartCoroutine(AnimarMelee(efecto));
        }
        else
        {
            Debug.LogWarning("Falta asignar el Punto de Disparo o el Prefab del Melee.");
        }

        yield return new WaitForSeconds(tiempoRecargaMelee);
        enRecarga = false;
        Debug.Log("<color=green>Melee listo.</color>");
    }

    private IEnumerator AnimarMelee(GameObject efecto)
    {
        float duracionSwing = 0.2f;
        float tiempo = 0f;

        float inicioArco = 90f;
        float finArco = -90f;
        float ajustePrefab = 180f;

        while (tiempo < duracionSwing)
        {
            if (efecto == null || puntoDisparo == null) break;

            tiempo += Time.deltaTime;
            float t = tiempo / duracionSwing;

            float anguloApuntado = puntoDisparo.eulerAngles.z;
            float anguloAnimado = Mathf.Lerp(inicioArco, finArco, t);

            efecto.transform.position = puntoDisparo.position;
            efecto.transform.rotation = Quaternion.Euler(0, 0, anguloApuntado + anguloAnimado + ajustePrefab);

            yield return null;
        }

        if (efecto != null) Destroy(efecto);
    }

    private IEnumerator RutinaEscudoArea()
    {
        if (prefabEscudoArea == null) yield break;

        enRecarga = true;
        GameObject escudo = Instantiate(prefabEscudoArea, transform.position, Quaternion.identity);

        Collider2D colEscudo = escudo.GetComponent<Collider2D>();
        if (colEscudo != null && colJugador != null)
        {
            Physics2D.IgnoreCollision(colJugador, colEscudo, true);
        }

        Debug.Log("Escudo de área desplegado.");
        Destroy(escudo, duracionEscudoArea);

        yield return new WaitForSeconds(tiempoRecargaEscudoArea);
        enRecarga = false;
        Debug.Log("<color=green>Escudo de área listo.</color>");
    }

    private IEnumerator RutinaAumentoDaño()
    {
        enRecarga = true;

        multiplicadorDañoActual = multiplicadorDaño;
        Debug.Log("¡Modo daño masivo activado!");

        yield return new WaitForSeconds(duracionBuffDaño);

        multiplicadorDañoActual = 1f;
        Debug.Log("Buff de daño terminado.");

        yield return new WaitForSeconds(tiempoRecargaBuffDaño);
        enRecarga = false;
        Debug.Log("<color=green>Buff de daño listo.</color>");
    }

    private IEnumerator RutinaBonusVelocidad()
    {
        if (movJugador == null) yield break;

        enRecarga = true;

        movJugador.velocidadBase = velocidadOriginal * multiplicadorVelocidad;
        Debug.Log("¡Velocidad aumentada!");

        yield return new WaitForSeconds(duracionBonusVel);

        movJugador.velocidadBase = velocidadOriginal;
        Debug.Log("Velocidad normalizada.");

        yield return new WaitForSeconds(tiempoRecargaBonusVel);
        enRecarga = false;
        Debug.Log("<color=green>Bonus de velocidad listo.</color>");
    }
}