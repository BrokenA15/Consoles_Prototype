using UnityEngine;
using UnityEngine.UI;

public class UITransparentePorProximidad : MonoBehaviour
{
    [Header("Referencias")]
    public Transform jugador;
    public CanvasGroup canvasGroup;

    [Header("Configuración de Distancia")]
    [Tooltip("Distancia en píxeles desde el BORDE del panel para que empiece a desaparecer.")]
    public float distanciaDesvanecimiento = 150f;

    [Header("Configuración de Transparencia")]
    [Range(0f, 1f)]
    public float opacidadMinima = 0.3f;
    public float velocidadTransicion = 5f;

    private Camera camaraPrincipal;
    private RectTransform rectTransform;
    private Canvas miCanvas; // Necesitamos saber de qué Canvas viene

    private void Start()
    {
        camaraPrincipal = Camera.main;
        rectTransform = GetComponent<RectTransform>();
        miCanvas = GetComponentInParent<Canvas>(); // Busca el HUD padre

        if (jugador == null)
        {
            GameObject objJugador = GameObject.FindGameObjectWithTag("Player");
            if (objJugador != null) jugador = objJugador.transform;
        }

        if (canvasGroup == null)
        {
            canvasGroup = GetComponent<CanvasGroup>();
            if (canvasGroup == null) canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }
    }

    private void Update()
    {
        // Validaciones de seguridad
        if (jugador == null || canvasGroup == null || rectTransform == null || miCanvas == null) return;
        if (camaraPrincipal == null) camaraPrincipal = Camera.main;

        // 1. Obtenemos dónde está el jugador en la pantalla
        Vector2 posicionJugadorPantalla = camaraPrincipal.WorldToScreenPoint(jugador.position);

        // 2. Revisamos si el Canvas usa una cámara específica (Screen Space - Camera) o ninguna (Overlay)
        Camera camaraUI = miCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : miCanvas.worldCamera;

        // 3. Convertimos la posición del jugador a las coordenadas internas del dibujo del panel
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, posicionJugadorPantalla, camaraUI, out Vector2 puntoLocal))
        {
            // Obtenemos los límites (bordes) de nuestro panel
            Rect rect = rectTransform.rect;

            // 4. Calculamos la distancia exacta hacia el BORDE más cercano del panel
            float distanciaX = Mathf.Max(0, Mathf.Max(rect.xMin - puntoLocal.x, puntoLocal.x - rect.xMax));
            float distanciaY = Mathf.Max(0, Mathf.Max(rect.yMin - puntoLocal.y, puntoLocal.y - rect.yMax));

            // Distancia real (Si el pez está tocando la UI o está adentro, esto da 0)
            float distanciaAlBorde = Mathf.Sqrt(distanciaX * distanciaX + distanciaY * distanciaY);

            // 5. Aplicamos la matemática de transparencia
            float opacidadObjetivo = 1f;

            if (distanciaAlBorde < distanciaDesvanecimiento)
            {
                // Si la distancia es 0 (está adentro), el factor es 0 y aplica la opacidad mínima directo.
                float factor = distanciaAlBorde / distanciaDesvanecimiento;
                opacidadObjetivo = Mathf.Lerp(opacidadMinima, 1f, factor);
            }

            // Transición suave
            canvasGroup.alpha = Mathf.Lerp(canvasGroup.alpha, opacidadObjetivo, Time.deltaTime * velocidadTransicion);
        }
    }
}