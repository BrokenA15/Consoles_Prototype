using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Canvas))]
public class AutoAssignCanvasCamera : MonoBehaviour
{
    private Canvas _canvas;

    private void Awake()
    {
        _canvas = GetComponent<Canvas>();
        AsignarCamara();
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        AsignarCamara();
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void LateUpdate()
    {
        // Respaldo por si la cámara anterior se destruye o la nueva se instancia después
        if (_canvas.worldCamera == null)
        {
            AsignarCamara();
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        AsignarCamara();
    }

    private void AsignarCamara()
    {
        if (_canvas == null) return;

        Camera cam = Camera.main;
        if (cam == null)
        {
            cam = FindFirstObjectByType<Camera>();
        }

        if (cam != null)
        {
            _canvas.worldCamera = cam;
        }
    }
}