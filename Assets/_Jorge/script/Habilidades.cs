using System.Collections;
using UnityEngine;

public class HabilidadesJugador : MonoBehaviour
{
    [Header("Gestor de Habilidades")]
    [Tooltip("Elige un ID: 1 = Dash Físico, 2 = Dash Invulnerable Suave, 3 = Poción Consumible, 4 = Poción Cooldown, 5=Intercambio Armas, 6=Melee, 7=Escudo Área, 8=Buff Daño, 9=Buff Velocidad")]
    public int idHabilidadEquipada = 1;
    private bool enRecarga = false;

    private Rigidbody2D rb;
    private MovimientoJugador movJugador;
    private PlayerHealth saludJugador;
    private Collider2D colJugador;
    private PlayerShoot scriptDisparo;

    private float velocidadOriginal;

    [Header("ID 1 - Dash Físico (Con inercia)")]
    public float fuerzaDashFisico = 25f;
    public float duracionDashFisico = 0.15f;
    public float tiempoRecargaDashFisico = 1f;

    [Header("ID 2 - Dash Invulnerable Suave")]
    public float distanciaTeleport = 4f;
    public float duracionAnimacionDash = 0.15f;
    public float tiempoRecargaTeleport = 1f;
    public LayerMask capaObstaculos;

    [Header("ID 3 - Poción Consumible (Instantánea)")]
    public float curaConsumible = 30f;
    public int cantidadPociones = 3;

    [Header("ID 4 - Poción con Cooldown")]
    public float curaCooldown = 20f;
    public float tiempoRecargaPocion = 8f;


    [Header("ID 5 - Intercambio de Armas")]
    [Tooltip("Lista de armas que te pueden tocar. En el inspector pon 3 y arrástralas.")]
    public WeaponData[] armasPosibles;
    private WeaponData armaEnBolsillo;

    [Header("ID 6 - Melee Limpia-Balas")]
    [Tooltip("Arrastra aquí tu ShootPoint desde la jerarquía")]
    public Transform puntoDisparo;
    public float tiempoRecargaMelee = 4f;
    [Tooltip("Arrastra tu prefab del Melee")]
    public GameObject prefabEfectoMelee;

    [Header("ID 7 - Escudo en Área")]
    [Tooltip("Prefab de un campo de fuerza estático (debe tener un colisionador que bloquee balas)")]
    public GameObject prefabEscudoArea;
    public float duracionEscudoArea = 5f;
    public float tiempoRecargaEscudoArea = 12f;

    [Header("ID 8 - Aumento de Daño")]
    [Tooltip("1.5f significa daño x1.5 (150%)")]
    public float multiplicadorDaño = 1.5f;
    public float duracionBuffDaño = 5f;
    public float tiempoRecargaBuffDaño = 10f;
    [HideInInspector] public float multiplicadorDañoActual = 1f; // Otros scripts leerán esto

    [Header("ID 9 - Bonus de Velocidad")]
    [Tooltip("2f significa el doble de rápido")]
    public float multiplicadorVelocidad = 2f;
    public float duracionBonusVel = 8f;
    public float tiempoRecargaBonusVel = 12f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        movJugador = GetComponent<MovimientoJugador>();
        saludJugador = GetComponent<PlayerHealth>();
        colJugador = GetComponent<Collider2D>();
        scriptDisparo = GetComponent<PlayerShoot>();

        if (movJugador != null)
        {
            velocidadOriginal = movJugador.velocidadBase;
        }

        if (armasPosibles != null && armasPosibles.Length > 0)
        {
            int indiceAleatorio = Random.Range(0, armasPosibles.Length);
            armaEnBolsillo = armasPosibles[indiceAleatorio];
            Debug.Log("Arma elegida para el bolsillo: " + armaEnBolsillo.name);
        }
    }

    public void UsarHabilidad()
    {
        if (enRecarga && idHabilidadEquipada != 3 && idHabilidadEquipada != 5) return;

        switch (idHabilidadEquipada)
        {
            case 1: StartCoroutine(RutinaDashFisico()); break;
            case 2: StartCoroutine(RutinaDashSuave()); break;
            case 3: UsarPocionConsumible(); break;
            case 4: StartCoroutine(RutinaPocionCooldown()); break;
            case 5: IntercambiarArma(); break;
            case 6: StartCoroutine(RutinaMeleeLimpiador()); break;
            case 7: StartCoroutine(RutinaEscudoArea()); break;
            case 8: StartCoroutine(RutinaAumentoDaño()); break;
            case 9: StartCoroutine(RutinaBonusVelocidad()); break;
            default: Debug.LogWarning("ID de habilidad no válido."); break;
        }
    }

    public void EquiparHabilidad(int nuevoID)
    {
        idHabilidadEquipada = nuevoID;
        enRecarga = false;
        Debug.Log("Nueva habilidad equipada: ID " + nuevoID);
    }

    // ==========================================
    // LÓGICA DE LAS HABILIDADES
    // ==========================================

    private IEnumerator RutinaDashFisico()
    {
        enRecarga = true;
        movJugador.puedeMoverse = false;

        Vector2 dirDash = movJugador.DireccionActual;
        if (dirDash == Vector2.zero) dirDash = Vector2.right;

        rb.linearVelocity = dirDash.normalized * fuerzaDashFisico;

        yield return new WaitForSeconds(duracionDashFisico);
        movJugador.puedeMoverse = true;

        yield return new WaitForSeconds(tiempoRecargaDashFisico);
        enRecarga = false;
    }

    private IEnumerator RutinaDashSuave()
    {
        enRecarga = true;
        movJugador.puedeMoverse = false;

        Vector2 dirDash = movJugador.DireccionActual;
        if (dirDash == Vector2.zero) dirDash = Vector2.right;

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

        movJugador.puedeMoverse = true;

        yield return new WaitForSeconds(tiempoRecargaTeleport);
        enRecarga = false;
    }

    private void UsarPocionConsumible()
    {
        if (cantidadPociones > 0)
        {
            if (saludJugador != null && saludJugador.CurrentHealth < saludJugador.MaxHealth)
            {
                saludJugador.Curar(curaConsumible);
                cantidadPociones--;

                Debug.Log($"[Poción Consumible] Te curaste. Vida actual: {saludJugador.CurrentHealth}/{saludJugador.MaxHealth}. Pociones restantes: {cantidadPociones}");
            }
            else
            {
                Debug.Log("Vida al máximo, poción conservada.");
            }
        }
        else
        {
            Debug.Log("¡Te quedaste sin pociones!");
        }
    }

    private IEnumerator RutinaPocionCooldown()
    {
        if (saludJugador == null || saludJugador.CurrentHealth >= saludJugador.MaxHealth)
        {
            Debug.Log("Vida al máximo. Cancelado.");
            yield break;
        }

        enRecarga = true;
        saludJugador.Curar(curaCooldown);

        Debug.Log($"[Poción Cooldown] Te curaste. Vida actual: {saludJugador.CurrentHealth}/{saludJugador.MaxHealth}. Empezando tiempo de recarga...");

        yield return new WaitForSeconds(tiempoRecargaPocion);
        enRecarga = false;

        Debug.Log("<color=green>¡La poción de cooldown está lista para usarse de nuevo!</color>");
    }

    private void IntercambiarArma()
    {
        if (armaEnBolsillo == null || scriptDisparo == null) return;

        // 1. Vemos qué arma tienes en las manos ahora mismo
        WeaponData armaEnManos = scriptDisparo.CurrentWeapon;

        // 2. Te equipamos el arma que estaba guardada en el bolsillo
        scriptDisparo.SetWeapon(armaEnBolsillo);

        // 3. Guardamos la que tenías en las manos de vuelta al bolsillo
        armaEnBolsillo = armaEnManos;

        Debug.Log($"Armas intercambiadas. Ahora disparas con: {scriptDisparo.CurrentWeapon.name}");
    }
    // ID 6: Melee Limpia-Balas
    private IEnumerator RutinaMeleeLimpiador()
    {
        enRecarga = true;

        if (prefabEfectoMelee != null && puntoDisparo != null)
        {
            // Instanciamos el efecto y lo hacemos hijo del jugador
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

        // Un arco total de 45 grados (empieza a +22.5 y termina a -22.5 relativo a tu mira)
        float inicioArco = 90f;
        float finArco = -90f;

        // Como tu prefab tiene un Offset en X negativo, sumamos 180 para voltearlo al frente
        float ajustePrefab = 180f;

        while (tiempo < duracionSwing)
        {
            if (efecto == null || puntoDisparo == null) break;

            tiempo += Time.deltaTime;
            float t = tiempo / duracionSwing;

            // Leemos hacia dónde apunta tu ShootPoint en tiempo real
            float anguloApuntado = puntoDisparo.eulerAngles.z;

            // Calculamos el barrido corto de 45 grados
            float anguloAnimado = Mathf.Lerp(inicioArco, finArco, t);

            // Mantenemos la posición en el ShootPoint y sumamos los ángulos
            efecto.transform.position = puntoDisparo.position;
            efecto.transform.rotation = Quaternion.Euler(0, 0, anguloApuntado + anguloAnimado + ajustePrefab);

            yield return null;
        }

        if (efecto != null) Destroy(efecto);
    }

    // ID 7: Escudo en Área (Estático)
    private IEnumerator RutinaEscudoArea()
    {
        if (prefabEscudoArea == null) yield break;

        enRecarga = true;

        GameObject escudo = Instantiate(prefabEscudoArea, transform.position, Quaternion.identity);

        // Evita que el escudo choque con el jugador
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

    // ID 8: Aumento de Daño (Sin penalización de velocidad)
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

    // ID 9: Bonus de Velocidad Puro
    private IEnumerator RutinaBonusVelocidad()
    {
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