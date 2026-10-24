using UnityEngine;

public class CameraZone2 : MonoBehaviour
{
    [Header("Configuración de la Cámara Fija")]
    public Transform targetCameraPosition; 

    [Header("Referencias")]
    public Transform mainCameraTransform;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            CameraFollow cameraFollowScript = mainCameraTransform.GetComponent<CameraFollow>();
            if (cameraFollowScript != null)
            {
                cameraFollowScript.enabled = false;
            }

            if (targetCameraPosition != null)
            {
                Vector3 newCamPos = targetCameraPosition.position;
                newCamPos.z = mainCameraTransform.position.z; 
                mainCameraTransform.position = newCamPos;
            }
            
            // Opcional: Destruir este trigger para que solo pase una vez
            // Destroy(gameObject);
        }
    }
}