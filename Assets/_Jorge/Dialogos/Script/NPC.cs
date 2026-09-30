using UnityEngine;

public class NPC : MonoBehaviour
{
    [Header("Referencias")]
    public Transform jugadorTransform;
    public MovimientoJugador scriptJugador;
    public Transform puntoDeHuida;

    [Header("Configuración")]
    public float velocidadNPC = 4f;
    public float distanciaDeParada = 1.5f;

    [Header("Diálogos del NPC")]
    [Tooltip("El diálogo que lanza al acercarse a ti")]
    public Dialogues cajaDialogoNPC;

    [Tooltip("NUEVO: El diálogo que lanza al llegar a su destino")]
    public Dialogues cajaDialogoFinal;

    private enum Estado { Quieto, Acercandose, Hablando, Yendose, Terminado }
    private Estado estadoActual = Estado.Quieto;

    void Update()
    {
        if (estadoActual == Estado.Acercandose)
        {
            transform.position = Vector2.MoveTowards(transform.position, jugadorTransform.position, velocidadNPC * Time.deltaTime);

            if (Vector2.Distance(transform.position, jugadorTransform.position) <= distanciaDeParada)
            {
                Debug.Log("<color=cyan>[NPC] Llegué al jugador. Activando diálogo...</color>");
                estadoActual = Estado.Hablando;
                cajaDialogoNPC.ActivarDialogo(scriptJugador);
            }
        }
        else if (estadoActual == Estado.Yendose)
        {
            transform.position = Vector2.MoveTowards(transform.position, puntoDeHuida.position, velocidadNPC * Time.deltaTime);

            if (Vector2.Distance(transform.position, puntoDeHuida.position) <= 0.1f)
            {
                Debug.Log("<color=cyan>[NPC] Llegué al final. Lanzando último diálogo y quedándome quieto.</color>");
                estadoActual = Estado.Terminado;

                // Ya NO lo apagamos con gameObject.SetActive(false)

                // Activamos el último diálogo si es que le pusiste uno en el Inspector
                if (cajaDialogoFinal != null)
                {
                    cajaDialogoFinal.ActivarDialogo(scriptJugador);
                }
            }
        }
    }

    public void IniciarAcercamiento()
    {
        Debug.Log("<color=cyan>[NPC] Empiezo a caminar hacia el jugador.</color>");
        estadoActual = Estado.Acercandose;
    }

    public void IniciarHuida()
    {
        Debug.Log("<color=cyan>[NPC] Terminé mi primer diálogo. Me voy al punto final.</color>");
        estadoActual = Estado.Yendose;
    }
}