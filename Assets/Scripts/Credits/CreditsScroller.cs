using UnityEngine;

public class CreditsScroller : MonoBehaviour
{
    [SerializeField] private float scrollSpeed = 50f;
    [SerializeField] private float startPositionY = -1000f;
    [SerializeField] private float resetPositionY = 1000f;

    private RectTransform rectTransform;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    private void Update()
    {
        ScrollCredits();
    }

    private void ScrollCredits()
    {
        Vector2 currentPosition = rectTransform.anchoredPosition;
        currentPosition.y += scrollSpeed * Time.deltaTime;

        if (currentPosition.y >= resetPositionY)
        {
            currentPosition.y = startPositionY;
        }

        rectTransform.anchoredPosition = currentPosition;
    }
}