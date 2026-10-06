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
    [Tooltip("Límite en X (positivo) que el jugador no puede cruzar en la primera fase. Ej: -48")]
    public float limiteXPrimeraFase = -48f;
    [Tooltip("Límite en Y (positivo) que el jugador no puede cruzar en la primera fase. Ej: 5")]
    public float limiteYPrimeraFase = 5f;

    [Tooltip("Pon un objeto vacío frente a la puerta del jefe para marcar la línea de bloqueo")]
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
        // ====================================================================
        // SISTEMA 1: LÍMITE DE COORDENADAS (Solo en la Primera Fase)
        // ====================================================================
        // Solo se ejecuta cuando el NPC está en su primera parada esperando al jugador
        if (estadoActual == Estado.EsperandoAlJugador)
        {
            // Verificamos si el jugador cruzó hacia la derecha de X, o hacia arriba de Y
            if (jugadorTransform.position.x > limiteXPrimeraFase || jugadorTransform.position.y > limiteYPrimeraFase)
            {
                estadoAntesDeInterrupcion = estadoActual;
                EmpujarJugadorAtras(transform.position);
                estadoActual = Estado.Hablando;
                if (dialogoTeAlejaste != null) dialogoTeAlejaste.ActivarDialogo(scriptJugador);
                return;
            }
        }

        // ====================================================================
        // SISTEMA 2: "RAYCAST" DE PUERTA DEL JEFE (Bloqueo de progreso)
        // ====================================================================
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

        // --- MÁQUINA DE ESTADOS ORIGINAL ---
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
            // Lo empuja un poco hacia el NPC para sacarlo de la zona prohibida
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
        // ⚠️ NOTA: Como no conozco el script de tu jugador, estoy usando "MemoriaTutoriales" 
        // para deducir si ya abrió los cofres. Si en tu juego tienes una variable real como 
        // "scriptJugador.tieneArma", deberías ponerla aquí dentro.
        if (MemoriaTutoriales.Instancia != null)
        {
            return MemoriaTutoriales.Instancia.yaMostroArma && MemoriaTutoriales.Instancia.yaMostroHabilidad;
        }
        return true;
    }

    public void ExplicarArma(MovimientoJugador jugador)
    {
        // 1. PRIMERO guardamos en la memoria interna que ya tienes el arma (sí o sí)
        if (MemoriaTutoriales.Instancia != null)
        {
            MemoriaTutoriales.Instancia.yaMostroArma = true;
        }

        // 2. LUEGO verificamos si debemos cancelar el texto de pantalla para no interrumpirte
        if (estadoActual == Estado.YendosePuertaJefe || estadoActual == Estado.EsperandoPuertaJefe || estadoActual == Estado.Terminado)
        {
            return;
        }

        // 3. Si no estás en la puerta final, mostramos el diálogo normal
        if (dialogoExplicacionArma != null) dialogoExplicacionArma.ActivarDialogo(jugador);
    }

    public void ExplicarHabilidad(MovimientoJugador jugador)
    {
        // 1. PRIMERO guardamos en la memoria interna que ya tienes la habilidad
        if (MemoriaTutoriales.Instancia != null)
        {
            MemoriaTutoriales.Instancia.yaMostroHabilidad = true;
        }

        // 2. LUEGO verificamos si debemos cancelar el texto de pantalla
        if (estadoActual == Estado.YendosePuertaJefe || estadoActual == Estado.EsperandoPuertaJefe || estadoActual == Estado.Terminado)
        {
            return;
        }

        // 3. Si no estás en la puerta final, mostramos el diálogo normal
        if (dialogoExplicacionHabilidad != null) dialogoExplicacionHabilidad.ActivarDialogo(jugador);
    }
}