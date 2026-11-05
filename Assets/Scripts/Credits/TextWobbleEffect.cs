using TMPro;
using UnityEngine;
using UnityEngine.XR;

public class TextWobbleEffect : MonoBehaviour
{
    [SerializeField] private TMP_Text textComponent;
    [SerializeField] private float wobbleSpeed = 2f;
    [SerializeField] private float wobbleAmplitude = 10f;

    private MeshInfo[] cachedMeshInfo;

    private void Update()
    {
        ApplyWobble();
    }

    private void ApplyWobble()
    {
        textComponent.ForceMeshUpdate();
        TMP_TextInfo textInfo = textComponent.textInfo;

        for (int i = 0; i < textInfo.characterCount; i++)
        {
            TMP_CharacterInfo charInfo = textInfo.characterInfo[i];

            if (!charInfo.isVisible)
            {
                continue;
            }

            int vertexIndex = charInfo.vertexIndex;
            int materialIndex = charInfo.materialReferenceIndex;

            Vector3[] vertices = textInfo.meshInfo[materialIndex].vertices;

            for (int j = 0; j < 4; j++)
            {
                Vector3 originalVertex = vertices[vertexIndex + j];
                float wobbleOffset = Mathf.Sin(Time.time * wobbleSpeed + originalVertex.x * 0.01f) * wobbleAmplitude;
                vertices[vertexIndex + j] = originalVertex + new Vector3(0f, wobbleOffset, 0f);
            }
        }

        for (int i = 0; i < textInfo.meshInfo.Length; i++)
        {
            textInfo.meshInfo[i].mesh.vertices = textInfo.meshInfo[i].vertices;
            textComponent.UpdateGeometry(textInfo.meshInfo[i].mesh, i);
        }
    }
}