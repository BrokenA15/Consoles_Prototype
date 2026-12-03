using System.Collections;
using UnityEngine;

public class NPC : MonoBehaviour
{
    public static NPC InstanciaActual;

    [Header("Control de Tutorial Único")]
    public bool ocultarVisualNPCAlCompletar = true;
    public GameObject[] objetosSoloTutorial;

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
    private Coroutine rutinaActual;
    private bool tutorialCompletado = false;

    private void Awake()
    {
        InstanciaActual = this;
        tutorialCompletado = SaveManager.TutorialCompletado();

        if (tutorialCompletado)
        {
            DesactivarTutorial();
        }
    }

    private void Start()
    {
        if (tutorialCompletado)
        {
            if (MemoriaTutoriales.Instancia != null)
            {
                MemoriaTutoriales.Instancia.yaMostroArma = true;
                MemoriaTutoriales.Instancia.yaMostroHabilidad = true;
            }

            DesbloquearJugador();
            return;
        }

        BloquearJugador();
    }

    private void DesactivarTutorial()
    {
        estadoActual = Estado.Terminado;

        ApagarDialogo(cajaDialogoNPC);
        ApagarDialogo(cajaDialogoFinal);
        ApagarDialogo(cajaPresentacionCofreHabilidad);
        ApagarDialogo(cajaPresentacionCofreArma);
        ApagarDialogo(cajaDialogoPuertaJefe);
        ApagarDialogo(dialogoExplicacionArma);
        ApagarDialogo(dialogoExplicacionHabilidad);
        ApagarDialogo(dialogoTeAlejaste);
        ApagarDialogo(dialogoSecuenciaAdelantada);
        ApagarDialogo(dialogoFaltaArmaYHabilidad);

        if (iconoMovimientoTutorial != null)
        {
            iconoMovimientoTutorial.SetActive(false);
        }

        if (objetosSoloTutorial != null)
        {
            foreach (GameObject obj in objetosSoloTutorial)
            {
                if (obj != null) obj.SetActive(false);
            }
        }

        if (ocultarVisualNPCAlCompletar)
        {
            foreach (Renderer r in GetComponentsInChildren<Renderer>(true))
            {
                r.enabled = false;
            }
            foreach (Collider2D c in GetComponentsInChildren<Collider2D>(true))
            {
                c.enabled = false;
            }
        }
    }

    private void ApagarDialogo(Dialogues dialogo)
    {
        if (dialogo != null) dialogo.gameObject.SetActive(false);
    }

    public void IniciarAcercamiento()
    {
        if (tutorialCompletado) return;

        BloquearJugador();
        CambiarEstado(Estado.Acercandose);
    }

    private void CambiarEstado(Estado nuevoEstado)
    {
        if (tutorialCompletado) return;

        if (rutinaActual != null)
        {
            StopCoroutine(rutinaActual);
            rutinaActual = null;
        }

        estadoActual = nuevoEstado;

        switch (estadoActual)
        {
            case Estado.Acercandose:
                rutinaActual = StartCoroutine(RutinaAcercarse());
                break;

            case Estado.Yendose:
                rutinaActual = StartCoroutine(RutinaMoverYTransicionar(puntoDeHuida, Estado.EsperandoAlJugador));
                break;

            case Estado.EsperandoAlJugador:
                rutinaActual = StartCoroutine(RutinaEsperarPrimeraFase());
                break;

            case Estado.YendoseCofreHabilidad:
                rutinaActual = StartCoroutine(RutinaMoverYTransicionar(puntoCofreHabilidad, Estado.EsperandoCofreHabilidad));
                break;

            case Estado.EsperandoCofreHabilidad:
                rutinaActual = StartCoroutine(RutinaEsperarJugador(cajaPresentacionCofreHabilidad));
                break;

            case Estado.YendoseCofreArma:
                rutinaActual = StartCoroutine(RutinaMoverYTransicionar(puntoCofreArma, Estado.EsperandoCofreArma));
                break;

            case Estado.EsperandoCofreArma:
                rutinaActual = StartCoroutine(RutinaEsperarJugador(cajaPresentacionCofreArma));
                break;

            case Estado.YendoseIntermedio:
                rutinaActual = StartCoroutine(RutinaMoverYTransicionar(puntoIntermedio, Estado.YendosePuertaJefe));
                break;

            case Estado.YendosePuertaJefe:
                rutinaActual = StartCoroutine(RutinaMoverYTransicionar(puntoPuertaJefe, Estado.EsperandoPuertaJefe));
                break;

            case Estado.EsperandoPuertaJefe:
                rutinaActual = StartCoroutine(RutinaEsperarPuertaJefe());
                break;

            case Estado.Terminado:
                rutinaActual = StartCoroutine(RutinaVigilarPuertaTerminado());
                break;
        }
    }

    private IEnumerator RutinaAcercarse()
    {
        while (DistanciaA(jugadorTransform) > distanciaPrimerAcercamiento)
        {
            MoverHacia(jugadorTransform);
            yield return null;
        }

        rutinaActual = null;
        estadoActual = Estado.Hablando;
        if (cajaDialogoNPC != null) cajaDialogoNPC.ActivarDialogo(scriptJugador);
    }

    private IEnumerator RutinaMoverYTransicionar(Transform destino, Estado siguienteEstado)
    {
        while (destino != null && DistanciaA(destino) > 0.1f)
        {
            MoverHacia(destino);
            yield return null;
        }

        rutinaActual = null;
        CambiarEstado(siguienteEstado);
    }

    private IEnumerator RutinaEsperarPrimeraFase()
    {
        while (true)
        {
            if (jugadorTransform != null &&
                (jugadorTransform.position.x > limiteXPrimeraFase || jugadorTransform.position.y > limiteYPrimeraFase))
            {
                InterrumpirConDialogo(Estado.EsperandoAlJugador, dialogoTeAlejaste);
                yield break;
            }

            if (DistanciaA(jugadorTransform) <= distanciaDeParada)
            {
                rutinaActual = null;
                estadoActual = Estado.Hablando;
                if (cajaDialogoFinal != null) cajaDialogoFinal.ActivarDialogo(scriptJugador);
                yield break;
            }

            yield return null;
        }
    }

    private IEnumerator RutinaEsperarJugador(Dialogues dialogoAlLlegar)
    {
        while (DistanciaA(jugadorTransform) > distanciaDeParada)
        {
            yield return null;
        }

        rutinaActual = null;
        estadoActual = Estado.Hablando;
        if (dialogoAlLlegar != null) dialogoAlLlegar.ActivarDialogo(scriptJugador);
    }

    private IEnumerator RutinaEsperarPuertaJefe()
    {
        while (true)
        {
            if (VerificarBloqueoPuertaJefe(Estado.EsperandoPuertaJefe))
            {
                yield break;
            }

            if (DistanciaA(jugadorTransform) <= distanciaDeParada)
            {
                rutinaActual = null;
                CambiarEstado(Estado.Terminado);
                if (cajaDialogoPuertaJefe != null) cajaDialogoPuertaJefe.ActivarDialogo(scriptJugador);
                yield break;
            }

            yield return null;
        }
    }

    private IEnumerator RutinaVigilarPuertaTerminado()
    {
        if (lineaDePuertaJefe == null)
        {
            rutinaActual = null;
            yield break;
        }

        while (!TieneArmaYHabilidadEquipada())
        {
            if (VerificarBloqueoPuertaJefe(Estado.Terminado))
            {
                yield break;
            }

            yield return null;
        }

        rutinaActual = null;
    }

    private bool VerificarBloqueoPuertaJefe(Estado estadoRetorno)
    {
        if (lineaDePuertaJefe == null || jugadorTransform == null) return false;

        if (Vector2.Distance(jugadorTransform.position, lineaDePuertaJefe.position) < 2f && !TieneArmaYHabilidadEquipada())
        {
            InterrumpirConDialogo(estadoRetorno, dialogoFaltaArmaYHabilidad);
            return true;
        }

        return false;
    }

    private void InterrumpirConDialogo(Estado estadoRetorno, Dialogues dialogo)
    {
        estadoAntesDeInterrupcion = estadoRetorno;
        EmpujarJugadorAtras(transform.position);
        rutinaActual = null;
        estadoActual = Estado.Hablando;
        if (dialogo != null) dialogo.ActivarDialogo(scriptJugador);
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

    private void BloquearJugador()
    {
        if (scriptJugador != null)
        {
            scriptJugador.puedeMoverse = false;
            Rigidbody2D rbJugador = scriptJugador.GetComponent<Rigidbody2D>();
            if (rbJugador != null) rbJugador.linearVelocity = Vector2.zero;
        }
    }

    private void DesbloquearJugador()
    {
        if (scriptJugador != null)
        {
            scriptJugador.puedeMoverse = true;
            PlayerShoot disparo = scriptJugador.GetComponent<PlayerShoot>();
            if (disparo != null) disparo.enabled = true;
        }
    }

    private void EmpujarJugadorAtras(Vector3 puntoAtraccion)
    {
        BloquearJugador();
        if (jugadorTransform != null)
        {
            jugadorTransform.position = Vector3.MoveTowards(jugadorTransform.position, puntoAtraccion, 1.5f);
        }
    }

    public void IniciarHuida() { if (tutorialCompletado) return; CambiarEstado(Estado.Yendose); MostrarIcono(); }
    public void IrACofreHabilidad() { if (tutorialCompletado) return; CambiarEstado(Estado.YendoseCofreHabilidad); MostrarIcono(); }
    public void IrACofreArma() { if (tutorialCompletado) return; CambiarEstado(Estado.YendoseCofreArma); MostrarIcono(); }
    public void IrAlPuntoIntermedio() { if (tutorialCompletado) return; CambiarEstado(Estado.YendoseIntermedio); MostrarIcono(); }
    public void IrAPuertaDelJefe() { if (tutorialCompletado) return; CambiarEstado(Estado.YendosePuertaJefe); MostrarIcono(); }

    public void DescartarCofreYContinuar()
    {
        if (tutorialCompletado) return;
        StartCoroutine(RutinaDescartarYExplicar());
    }

    private IEnumerator RutinaDescartarYExplicar()
    {
        yield return null;

        float distanciaAHabilidad = DistanciaA(puntoCofreHabilidad);
        float distanciaAArma = DistanciaA(puntoCofreArma);

        if (distanciaAHabilidad < distanciaAArma)
        {
            ExplicarHabilidad(scriptJugador);
        }
        else
        {
            ExplicarArma(scriptJugador);
        }
    }

    public void ReanudarEstadoAnterior()
    {
        if (tutorialCompletado) return;
        CambiarEstado(estadoAntesDeInterrupcion);
    }

    public void JugadorSeAdelantoAlArma()
    {
        if (tutorialCompletado) return;
        CambiarEstado(Estado.Hablando);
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
        if (tutorialCompletado) return;

        if (MemoriaTutoriales.Instancia != null)
        {
            MemoriaTutoriales.Instancia.yaMostroArma = true;
        }

        if (estadoActual == Estado.YendosePuertaJefe || estadoActual == Estado.EsperandoPuertaJefe || estadoActual == Estado.Terminado)
        {
            return;
        }

        CambiarEstado(Estado.Hablando);
        if (dialogoExplicacionArma != null) dialogoExplicacionArma.ActivarDialogo(jugador);
    }

    public void ExplicarHabilidad(MovimientoJugador jugador)
    {
        if (tutorialCompletado) return;

        if (MemoriaTutoriales.Instancia != null)
        {
            MemoriaTutoriales.Instancia.yaMostroHabilidad = true;
        }

        if (estadoActual == Estado.YendosePuertaJefe || estadoActual == Estado.EsperandoPuertaJefe || estadoActual == Estado.Terminado)
        {
            return;
        }

        CambiarEstado(Estado.Hablando);
        if (dialogoExplicacionHabilidad != null) dialogoExplicacionHabilidad.ActivarDialogo(jugador);
    }
}