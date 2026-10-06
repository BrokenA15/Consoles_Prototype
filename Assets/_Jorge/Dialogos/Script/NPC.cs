using UnityEngine;

public class NPC : MonoBehaviour
{
    public static NPC InstanciaActual;

    [Header("Referencias")]
    public Transform jugadorTransform;
    public MovimientoJugador scriptJugador;
    public Transform puntoDeHuida;

    [Header("Puntos del Recorrido (Tour)")]
    public Transform puntoCofreHabilidad;
    public Transform puntoCofreArma;
    public Transform puntoIntermedio;
    public Transform puntoPuertaJefe;

    [Header("Configuración de Distancias")]
    public float velocidadNPC = 4f;
    [Tooltip("A qué distancia se detiene el NPC cuando corre hacia ti por primera vez")]
    public float distanciaPrimerAcercamiento = 1.5f;
    [Tooltip("A qué distancia te detecta el NPC cuando te está esperando en los demás puntos")]
    public float distanciaDeParada = 4.0f;

    [Header("1. Diálogos del Tour")]
    public Dialogues cajaDialogoNPC;
    public Dialogues cajaDialogoFinal;
    public Dialogues cajaPresentacionCofreHabilidad;
    public Dialogues cajaPresentacionCofreArma;
    public Dialogues cajaDialogoPuertaJefe;

    [Header("2. Diálogos de Tutorial (No se tocan)")]
    public Dialogues dialogoExplicacionArma;
    public Dialogues dialogoExplicacionHabilidad;

    [Header("Tutorial de Movimiento")]
    public GameObject iconoMovimientoTutorial;

    private enum Estado
    {
        Quieto, Acercandose, Hablando,
        Yendose, EsperandoAlJugador,
        YendoseCofreHabilidad, EsperandoCofreHabilidad,
        YendoseCofreArma, EsperandoCofreArma,
        YendoseIntermedio,
        YendosePuertaJefe, EsperandoPuertaJefe,
        Terminado
    }
    private Estado estadoActual = Estado.Quieto;

    private void Awake()
    {
        InstanciaActual = this;
    }

    private void Start()
    {
        if (scriptJugador != null)
        {
            scriptJugador.puedeMoverse = false;
            scriptJugador.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        }
    }

    public void IniciarAcercamiento()
    {
        estadoActual = Estado.Acercandose;
        if (scriptJugador != null)
        {
            scriptJugador.puedeMoverse = false;
            scriptJugador.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        }
    }

    void Update()
    {
        switch (estadoActual)
        {
            case Estado.Acercandose:
                MoverHacia(jugadorTransform);
                // Aquí usamos la nueva distancia exclusiva para el primer acercamiento
                if (DistanciaA(jugadorTransform) <= distanciaPrimerAcercamiento)
                {
                    estadoActual = Estado.Hablando;
                    if (cajaDialogoNPC != null) cajaDialogoNPC.ActivarDialogo(scriptJugador);
                }
                break;

            case Estado.Yendose:
                MoverHacia(puntoDeHuida);
                if (DistanciaA(puntoDeHuida) <= 0.1f) estadoActual = Estado.EsperandoAlJugador;
                break;

            case Estado.EsperandoAlJugador:
                // A partir de aquí, en todos los puntos de espera, usamos la distancia general (más amplia)
                if (DistanciaA(jugadorTransform) <= distanciaDeParada)
                {
                    estadoActual = Estado.Hablando;
                    if (cajaDialogoFinal != null) cajaDialogoFinal.ActivarDialogo(scriptJugador);
                }
                break;

            case Estado.YendoseCofreHabilidad:
                MoverHacia(puntoCofreHabilidad);
                if (DistanciaA(puntoCofreHabilidad) <= 0.1f) estadoActual = Estado.EsperandoCofreHabilidad;
                break;

            case Estado.EsperandoCofreHabilidad:
                if (DistanciaA(jugadorTransform) <= distanciaDeParada)
                {
                    estadoActual = Estado.Hablando;
                    if (cajaPresentacionCofreHabilidad != null) cajaPresentacionCofreHabilidad.ActivarDialogo(scriptJugador);
                }
                break;

            case Estado.YendoseCofreArma:
                MoverHacia(puntoCofreArma);
                if (DistanciaA(puntoCofreArma) <= 0.1f) estadoActual = Estado.EsperandoCofreArma;
                break;

            case Estado.EsperandoCofreArma:
                if (DistanciaA(jugadorTransform) <= distanciaDeParada)
                {
                    estadoActual = Estado.Hablando;
                    if (cajaPresentacionCofreArma != null) cajaPresentacionCofreArma.ActivarDialogo(scriptJugador);
                }
                break;

            case Estado.YendoseIntermedio:
                MoverHacia(puntoIntermedio);
                if (DistanciaA(puntoIntermedio) <= 0.1f)
                {
                    estadoActual = Estado.YendosePuertaJefe;
                }
                break;

            case Estado.YendosePuertaJefe:
                MoverHacia(puntoPuertaJefe);
                if (DistanciaA(puntoPuertaJefe) <= 0.1f) estadoActual = Estado.EsperandoPuertaJefe;
                break;

            case Estado.EsperandoPuertaJefe:
                if (DistanciaA(jugadorTransform) <= distanciaDeParada)
                {
                    estadoActual = Estado.Terminado;
                    if (cajaDialogoPuertaJefe != null) cajaDialogoPuertaJefe.ActivarDialogo(scriptJugador);
                }
                break;
        }
    }

    private void MoverHacia(Transform objetivo)
    {
        if (objetivo == null) return;
        Vector3 destino = objetivo.position;
        destino.z = transform.position.z;
        transform.position = Vector3.MoveTowards(transform.position, destino, velocidadNPC * Time.deltaTime);
    }

    private float DistanciaA(Transform objetivo)
    {
        if (objetivo == null) return 999f;
        Vector2 posActual = new Vector2(transform.position.x, transform.position.y);
        Vector2 posObjetivo = new Vector2(objetivo.position.x, objetivo.position.y);
        return Vector2.Distance(posActual, posObjetivo);
    }

    public void IniciarHuida()
    {
        estadoActual = Estado.Yendose;
        MostrarIcono();
    }

    public void IrACofreHabilidad()
    {
        estadoActual = Estado.YendoseCofreHabilidad;
        MostrarIcono();
    }

    public void IrACofreArma()
    {
        estadoActual = Estado.YendoseCofreArma;
        MostrarIcono();
    }

    public void IrAlPuntoIntermedio()
    {
        estadoActual = Estado.YendoseIntermedio;
        MostrarIcono();
    }

    private void MostrarIcono()
    {
        if (iconoMovimientoTutorial != null)
        {
            iconoMovimientoTutorial.SetActive(true);
            CancelInvoke("OcultarIcono");
            Invoke("OcultarIcono", 4f);
        }
    }

    private void OcultarIcono()
    {
        if (iconoMovimientoTutorial != null) iconoMovimientoTutorial.SetActive(false);
    }

    // =========================================================================
    // FUNCIONES TUTORIALES (Con seguro para no interrumpir al final)
    // =========================================================================

    public void ExplicarArma(MovimientoJugador jugador)
    {
        if (estadoActual == Estado.YendosePuertaJefe ||
            estadoActual == Estado.EsperandoPuertaJefe ||
            estadoActual == Estado.Terminado)
        {
            return;
        }

        if (MemoriaTutoriales.Instancia == null)
        {
            if (dialogoExplicacionArma != null) dialogoExplicacionArma.ActivarDialogo(jugador);
            return;
        }

        if (!MemoriaTutoriales.Instancia.yaMostroArma)
        {
            MemoriaTutoriales.Instancia.yaMostroArma = true;
            if (dialogoExplicacionArma != null) dialogoExplicacionArma.ActivarDialogo(jugador);
        }
    }

    public void ExplicarHabilidad(MovimientoJugador jugador)
    {
        if (estadoActual == Estado.YendosePuertaJefe ||
            estadoActual == Estado.EsperandoPuertaJefe ||
            estadoActual == Estado.Terminado)
        {
            return;
        }

        if (MemoriaTutoriales.Instancia == null)
        {
            if (dialogoExplicacionHabilidad != null) dialogoExplicacionHabilidad.ActivarDialogo(jugador);
            return;
        }

        if (!MemoriaTutoriales.Instancia.yaMostroHabilidad)
        {
            MemoriaTutoriales.Instancia.yaMostroHabilidad = true;
            if (dialogoExplicacionHabilidad != null) dialogoExplicacionHabilidad.ActivarDialogo(jugador);
        }
    }
}