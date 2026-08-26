using System.Collections;
using UnityEngine;

public class HabilidadesJugador : MonoBehaviour
{
    [Header("Gestor de Habilidades")]
    [Tooltip("Elige un ID: 1 = Dash, 2 = Futura Hab, 3 = Futura Hab...")]
    public int idHabilidadEquipada = 1;
    private bool enRecarga = false;

    private Rigidbody2D rb;
    private MovimientoJugador movJugador;

    [Header("Configuración: ID 1 - Dash")]
    public float fuerzaDash = 25f;
    public float duracionDash = 0.15f;
    public float tiempoRecargaDash = 1f;

    // Aquí abajo puedes agregar los [Header] y variables para tus futuras habilidades 2, 3, 4 y 5...

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        movJugador = GetComponent<MovimientoJugador>();
    }

    public void UsarHabilidad()
    {
        // Si la habilidad está en enfriamiento (cooldown), no hace nada
        if (enRecarga) return;

        // El Switch revisa qué ID tienes equipado y lanza esa función
        switch (idHabilidadEquipada)
        {
            case 1:
                StartCoroutine(RutinaDash());
                break;
            case 2:
                // StartCoroutine(RutinaHabilidadDos());
                Debug.Log("Ejecutando la habilidad 2...");
                break;
            case 3:
                // StartCoroutine(RutinaHabilidadTres());
                Debug.Log("Ejecutando la habilidad 3...");
                break;
            // Puedes añadir hasta el case 5 para tus otras habilidades
            default:
                Debug.LogWarning("ID de habilidad no válido o sin programar.");
                break;
        }
    }

    // ==========================================
    // LÓGICA DE LAS HABILIDADES (Todas aquí abajo)
    // ==========================================

    private IEnumerator RutinaDash()
    {
        enRecarga = true;

        // 1. Pausar el movimiento normal para que el dash tenga efecto
        movJugador.puedeMoverse = false;

        // 2. Determinar dirección (Si el jugador está quieto, hace dash a la derecha)
        Vector2 dirDash = movJugador.DireccionActual;
        if (dirDash == Vector2.zero) dirDash = Vector2.right;

        // 3. Aplicar el impulso del dash
        rb.linearVelocity = dirDash.normalized * fuerzaDash;

        // 4. Esperar a que termine el dash y devolverle el control al jugador
        yield return new WaitForSeconds(duracionDash);
        movJugador.puedeMoverse = true;

        // 5. Esperar el tiempo de recarga antes de poder usarlo de nuevo
        yield return new WaitForSeconds(tiempoRecargaDash);
        enRecarga = false;
    }

    // Aquí puedes crear los private IEnumerator para tus habilidades 2, 3, 4 y 5 en el futuro.
}