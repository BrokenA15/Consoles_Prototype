
using UnityEngine;

[RequireComponent(typeof(Camera))]
public class ControlCamara2D : MonoBehaviour
{
    [Header("Configuracion de camara")]
    [SerializeField] private float zoomVertical = 5f;

    private Camera camara;

    private void Awake()
    {
        camara = GetComponent<Camera>();

        ActualizarCamara();
    }

    private void LateUpdate()
    {
        // Actualizar cuando cambie la relacion de aspecto
        ActualizarCamara();
    }

    private void ActualizarCamara()
    {
        if (camara == null)
            return;

        // Mantener el mismo espacio vertical
        camara.orthographic = true;
        camara.orthographicSize = zoomVertical;
    }
}
