using UnityEngine;

public class SharkBiteWarning : MonoBehaviour
{
    [Header("Warning")]
    [SerializeField] private GameObject warningObject;

    private void Start()
    {
        Hide();
    }
    
    public void Show(Vector2 position, float size)
    {
        if (warningObject == null)
            return;

        warningObject.SetActive(true);

        transform.position = position;
        SetSize(size);
    }

    public void SetPosition(Vector2 position)
    {
        transform.position = position;
    }

    public void SetSize(float size)
    {
        if (warningObject == null)
            return;

        Vector3 scale =
            warningObject.transform.localScale;

        scale.x = size;
        scale.y = size;

        warningObject.transform.localScale = scale;
    }

    public void Hide()
    {
        if (warningObject == null)
            return;

        warningObject.SetActive(false);
    }
}
