using UnityEngine;

public class MemoriaTutoriales : MonoBehaviour
{
    private static MemoriaTutoriales _instancia;

    
    public static MemoriaTutoriales Instancia
    {
        get
        {
            if (_instancia == null)
            {
                GameObject obj = new GameObject("CerebroTutoriales_Automatico");
                _instancia = obj.AddComponent<MemoriaTutoriales>();
                DontDestroyOnLoad(obj); 
            }
            return _instancia;
        }
    }

    public bool yaMostroArma = false;
    public bool yaMostroHabilidad = false;
}