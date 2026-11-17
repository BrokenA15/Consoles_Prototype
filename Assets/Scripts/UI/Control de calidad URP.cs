
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class ControlCalidadURP : MonoBehaviour
{
    public void AplicarCalidad(int indice)
    {
        UniversalRenderPipelineAsset urp =
            GraphicsSettings.currentRenderPipeline
            as UniversalRenderPipelineAsset;

        if (urp == null)
        {
            Debug.LogWarning("El proyecto no utiliza URP.");
            return;
        }

        switch (indice)
        {
            case 0:
                urp.renderScale = 1.0f;
                break;

            case 1:
                urp.renderScale = 0.85f;
                break;

            case 2:
                urp.renderScale = 0.70f;
                break;
        }

        Debug.Log("Escala de renderizado: " + urp.renderScale);
    }
}
