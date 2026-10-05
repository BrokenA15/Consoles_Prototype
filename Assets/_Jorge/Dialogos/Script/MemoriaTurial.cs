using UnityEngine;

public class MemoriaTutoriales : MonoBehaviour
{
    private static MemoriaTutoriales _instancia;

    // Magia pura: Si el objeto no existe, se crea solo. 
    // Así es imposible que falle o que se repitan los tutoriales.
    public static MemoriaTutoriales Instancia
    {
        get
        {
            if (_instancia == null)
            {
                GameObject obj = new GameObject("CerebroTutoriales_Automatico");
                _instancia = obj.AddComponent<MemoriaTutoriales>();
                DontDestroyOnLoad(obj); // Sobrevive a los cambios de escena
            }
            return _instancia;
        }
    }

    public bool yaMostroArma = false;
    public bool yaMostroHabilidad = false;
}
