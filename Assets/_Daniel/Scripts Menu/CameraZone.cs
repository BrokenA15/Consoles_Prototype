using UnityEngine;

public class CameraZone2 : MonoBehaviour
{
    [Header("Configuración de la Cámara Fija")]
    [Tooltip("El punto exacto donde se quedará la cámara fija al entrar a esta sala.")]
    public Transform targetCameraPosition; 

    [Header("Referencias")]
    [Tooltip("Arrastra aquí tu Main Camera")]
    public Transform mainCameraTransform;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // 1. Desactivar el script que sigue al jugador (ej. CameraFollow)
            // Asegúrate de reemplazar "CameraFollow" por el nombre exacto del script que sigue a tu cámara si le pusiste otro nombre.
            CameraFollow cameraFollowScript = mainCameraTransform.GetComponent<CameraFollow>();
            if (cameraFollowScript != null)
            {
                cameraFollowScript.enabled = false;
            }

            // 2. Mover la cámara a la posición fija de la sala (manteniendo el eje Z original, ej. -10)
            if (targetCameraPosition != null)
            {
                Vector3 newCamPos = targetCameraPosition.position;
                newCamPos.z = mainCameraTransform.position.z; // Mantener la profundidad
                mainCameraTransform.position = newCamPos;
            }

            Debug.Log("¡Puerta cruzada! La cámara ahora está fija.");
            
            // Opcional: Destruir este trigger para que solo pase una vez
            // Destroy(gameObject);
        }
    }
}