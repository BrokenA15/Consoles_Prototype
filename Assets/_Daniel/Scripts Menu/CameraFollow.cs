using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;          // Arrastra aquí el objeto del jugador
    public Vector3 offset = new Vector3(0f, 0f, -10f); // Desplazamiento de la cámara
    public float smoothSpeed = 5f;    // Velocidad de suavizado

    void LateUpdate()
    {
        if (player == null) return;

        // Posición deseada con el offset
        Vector3 targetPosition = player.position + offset;
        
        // Movimiento suave usando Lerp
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, targetPosition, smoothSpeed * Time.deltaTime);
        
        // Aplicar la nueva posición a la cámara
        transform.position = smoothedPosition;
    }
}