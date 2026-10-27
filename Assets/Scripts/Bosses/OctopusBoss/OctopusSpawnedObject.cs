using UnityEngine;

[DisallowMultipleComponent]
public class OctopusSpawnedObject : MonoBehaviour
{
    private OctopusManager _manager;

    private void Awake()
    {
        _manager = FindFirstObjectByType<OctopusManager>();

        if (_manager != null)
            _manager.RegisterSpawnedObject(gameObject);
    }

    private void OnDestroy()
    {
        if (_manager != null) 
            _manager.UnregisterSpawnedObject(gameObject);
    }
    
}
