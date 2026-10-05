using UnityEngine;

public class NPC : MonoBehaviour
{
    public static NPC InstanciaActual; // Para que los cofres lo encuentren rápido

    [Header("Referencias")]
    public Transform jugadorTransform;
    public MovimientoJugador scriptJugador;
    public Transform puntoDeHuida;

    [Header("Configuración")]
    public float velocidadNPC = 4f;
    public float distanciaDeParada = 1.5f;

    [Header("Diálogos del NPC")]
    public Dialogues cajaDialogoNPC;
    public Dialogues cajaDialogoFinal;

    [Header("Diálogos de Tutorial (Cofres)")]
    public Dialogues dialogoExplicacionArma;
    public Dialogues dialogoExplicacionHabilidad;

    [Header("Tutorial de Movimiento")]
    public GameObject iconoMovimientoTutorial;

    private enum Estado { Quieto, Acercandose, Hablando, Yendose, EsperandoAlJugador, Terminado }
    private Estado estadoActual = Estado.Quieto;

    private void Awake()
    {
        // El NPC de la escena actual se registra a sí mismo
        InstanciaActual = this;
    }

    private void Start()
    {
        // Congela al jugador apenas inicia la escena para esperar al NPC
        if (scriptJugador != null)
        {
            scriptJugador.puedeMoverse = false;
            scriptJugador.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        }
    }

    public void IniciarAcercamiento()
    {
        estadoActual = Estado.Acercandose;

        // Seguro extra por si lo llamas desde un Trigger
        if (scriptJugador != null)
        {
            scriptJugador.puedeMoverse = false;
            scriptJugador.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        }
    }

    void Update()
    {
        if (estadoActual == Estado.Acercandose)
        {
            transform.position = Vector2.MoveTowards(transform.position, jugadorTransform.position, velocidadNPC * Time.deltaTime);

            if (Vector2.Distance(transform.position, jugadorTransform.position) <= distanciaDeParada)
            {
                estadoActual = Estado.Hablando;
                cajaDialogoNPC.ActivarDialogo(scriptJugador);
            }
        }
        else if (estadoActual == Estado.Yendose)
        {
            transform.position = Vector2.MoveTowards(transform.position, puntoDeHuida.position, velocidadNPC * Time.deltaTime);

            if (Vector2.Distance(transform.position, puntoDeHuida.position) <= 0.1f)
            {
                estadoActual = Estado.EsperandoAlJugador;
            }
        }
        else if (estadoActual == Estado.EsperandoAlJugador)
        {
            if (Vector2.Distance(transform.position, jugadorTransform.position) <= distanciaDeParada)
            {
                estadoActual = Estado.Terminado;
                if (cajaDialogoFinal != null) cajaDialogoFinal.ActivarDialogo(scriptJugador);
            }
        }
    }

    public void IniciarHuida()
    {
        estadoActual = Estado.Yendose;
        if (iconoMovimientoTutorial != null)
        {
            iconoMovimientoTutorial.SetActive(true);
            Destroy(iconoMovimientoTutorial, 4f);
        }
    }

    public void ExplicarArma(MovimientoJugador jugador)
    {
        Debug.Log("<color=green>[NPC] Intentando explicar el ARMA.</color>");

        // Fallback: Si no creaste la memoria, lanza el diálogo de todas formas
        if (MemoriaTutoriales.Instancia == null)
        {
            Debug.LogWarning("No hay MemoriaTutoriales en la escena, pero mostraré el diálogo igual.");
            if (dialogoExplicacionArma != null) dialogoExplicacionArma.ActivarDialogo(jugador);
            return;
        }

        // Sistema normal con memoria
        if (!MemoriaTutoriales.Instancia.yaMostroArma)
        {
            MemoriaTutoriales.Instancia.yaMostroArma = true;
            if (dialogoExplicacionArma != null) dialogoExplicacionArma.ActivarDialogo(jugador);
        }
    }

    public void ExplicarHabilidad(MovimientoJugador jugador)
    {
        Debug.Log("<color=green>[NPC] Intentando explicar la HABILIDAD.</color>");

        // Fallback: Si no creaste la memoria, lanza el diálogo de todas formas
        if (MemoriaTutoriales.Instancia == null)
        {
            Debug.LogWarning("No hay MemoriaTutoriales en la escena, pero mostraré el diálogo igual.");
            if (dialogoExplicacionHabilidad != null) dialogoExplicacionHabilidad.ActivarDialogo(jugador);
            return;
        }

        // Sistema normal con memoria
        if (!MemoriaTutoriales.Instancia.yaMostroHabilidad)
        {
            MemoriaTutoriales.Instancia.yaMostroHabilidad = true;
            if (dialogoExplicacionHabilidad != null) dialogoExplicacionHabilidad.ActivarDialogo(jugador);
        }
    }
}

