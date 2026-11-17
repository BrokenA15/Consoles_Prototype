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
    public float distanciaPrimerAcercamiento = 1.5f;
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

    [Header("3. Nuevos Sistemas (Límites y Bloqueos)")]
    public float limiteXPrimeraFase = -48f;
    public float limiteYPrimeraFase = 5f;

    public Transform lineaDePuertaJefe;
    public Dialogues dialogoTeAlejaste;
    public Dialogues dialogoSecuenciaAdelantada;
    public Dialogues dialogoFaltaArmaYHabilidad;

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
    private Estado estadoAntesDeInterrupcion;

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
        if (estadoActual == Estado.EsperandoAlJugador)
        {
            if (jugadorTransform.position.x > limiteXPrimeraFase || jugadorTransform.position.y > limiteYPrimeraFase)
            {
                estadoAntesDeInterrupcion = estadoActual;
                EmpujarJugadorAtras(transform.position);
                estadoActual = Estado.Hablando;
                if (dialogoTeAlejaste != null) dialogoTeAlejaste.ActivarDialogo(scriptJugador);
                return;
            }
        }

        if (lineaDePuertaJefe != null && (estadoActual == Estado.EsperandoPuertaJefe || estadoActual == Estado.Terminado))
        {
            if (Vector2.Distance(jugadorTransform.position, lineaDePuertaJefe.position) < 2f)
            {
                if (!TieneArmaYHabilidadEquipada())
                {
                    estadoAntesDeInterrupcion = estadoActual;
                    EmpujarJugadorAtras(transform.position);
                    estadoActual = Estado.Hablando;
                    if (dialogoFaltaArmaYHabilidad != null) dialogoFaltaArmaYHabilidad.ActivarDialogo(scriptJugador);
                    return;
                }
            }
        }

        switch (estadoActual)
        {
            case Estado.Acercandose:
                MoverHacia(jugadorTransform);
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

    private void EmpujarJugadorAtras(Vector3 puntoAtraccion)
    {
        if (scriptJugador != null)
        {
            scriptJugador.puedeMoverse = false;
            scriptJugador.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
            jugadorTransform.position = Vector3.MoveTowards(jugadorTransform.position, puntoAtraccion, 1.5f);
        }
    }

    // =========================================================================
    // EVENTOS PARA EL INSPECTOR
    // =========================================================================

    public void IniciarHuida() { estadoActual = Estado.Yendose; MostrarIcono(); }
    public void IrACofreHabilidad() { estadoActual = Estado.YendoseCofreHabilidad; MostrarIcono(); }
    public void IrACofreArma() { estadoActual = Estado.YendoseCofreArma; MostrarIcono(); }
    public void IrAlPuntoIntermedio() { estadoActual = Estado.YendoseIntermedio; MostrarIcono(); }
    public void IrAPuertaDelJefe() { estadoActual = Estado.YendosePuertaJefe; MostrarIcono(); }

    // --- NUEVO: FUNCIÓN UNIFICADA PARA DESCARTAR (CON EXPLICACIÓN) ---
    public void DescartarCofreYContinuar()
    {
        // Calculamos a qué cofre está más cerca el NPC
        float distanciaAHabilidad = DistanciaA(puntoCofreHabilidad);
        float distanciaAArma = DistanciaA(puntoCofreArma);

        if (distanciaAHabilidad < distanciaAArma)
        {
            // Lanzamos el diálogo de la habilidad en lugar de irnos inmediatamente.
            // La función ExplicarHabilidad ya se encarga de guardar en memoria que viste el tutorial.
            ExplicarHabilidad(scriptJugador);
        }
        else
        {
            // Lanzamos el diálogo del arma.
            ExplicarArma(scriptJugador);
        }
    }

    public void ReanudarEstadoAnterior()
    {
        estadoActual = estadoAntesDeInterrupcion;
    }

    public void JugadorSeAdelantoAlArma()
    {
        estadoActual = Estado.Hablando;
        if (dialogoSecuenciaAdelantada != null) dialogoSecuenciaAdelantada.ActivarDialogo(scriptJugador);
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
    // FUNCIONES TUTORIALES E INVENTARIO
    // =========================================================================

    private bool TieneArmaYHabilidadEquipada()
    {
        if (MemoriaTutoriales.Instancia != null)
        {
            return MemoriaTutoriales.Instancia.yaMostroArma && MemoriaTutoriales.Instancia.yaMostroHabilidad;
        }
        return true;
    }

    public void ExplicarArma(MovimientoJugador jugador)
    {
        if (MemoriaTutoriales.Instancia != null)
        {
            MemoriaTutoriales.Instancia.yaMostroArma = true;
        }

        if (estadoActual == Estado.YendosePuertaJefe || estadoActual == Estado.EsperandoPuertaJefe || estadoActual == Estado.Terminado)
        {
            return;
        }

        if (dialogoExplicacionArma != null) dialogoExplicacionArma.ActivarDialogo(jugador);
    }

    public void ExplicarHabilidad(MovimientoJugador jugador)
    {
        if (MemoriaTutoriales.Instancia != null)
        {
            MemoriaTutoriales.Instancia.yaMostroHabilidad = true;
        }

        if (estadoActual == Estado.YendosePuertaJefe || estadoActual == Estado.EsperandoPuertaJefe || estadoActual == Estado.Terminado)
        {
            return;
        }

        if (dialogoExplicacionHabilidad != null) dialogoExplicacionHabilidad.ActivarDialogo(jugador);
    }
}