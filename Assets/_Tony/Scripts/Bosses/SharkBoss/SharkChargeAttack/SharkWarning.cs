using UnityEngine;

public class SharkWarning : MonoBehaviour
{
    [Header("Warning")]
    [SerializeField] private GameObject warningObject;

    [SerializeField] private float warningWidth = 1f;

    public void ShowHorizontalWarning(float y, float minX, float maxX)
    {
        if (warningObject == null)
            return;

        warningObject.SetActive(true);

        Vector3 position = warningObject.transform.position;

        position.x = (minX + maxX) / 2f;
        position.y = y;
        
        warningObject.transform.position = position;
        
        Vector3 scale = warningObject.transform.localScale;

        scale.x = maxX - minX;
        scale.y = warningWidth;

        warningObject.transform.localScale = scale;
    }

    public void HideWarning()
    {
        if (warningObject == null)
            return;

        warningObject.SetActive(false);
    }
}
