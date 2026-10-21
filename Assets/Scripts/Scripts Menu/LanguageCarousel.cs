using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class LanguageCarousel : MonoBehaviour
{
    [SerializeField] private RectTransform[] languageButtons;
    [SerializeField] private float spacingOffset = 220f;
    [SerializeField] private float transitionSpeed = 12f;
    [SerializeField] private float selectedScale = 1.2f;
    [SerializeField] private float normalScale = 0.9f;

    private int currentIndex = 0;

    private void Start()
    {
        UpdateCarouselPositions(true);
    }

    private void Update()
    {
        CheckCurrentSelection();
        SmoothTransition();
    }

    private void CheckCurrentSelection()
    {
        if (EventSystem.current == null) return;

        GameObject currentSelected = EventSystem.current.currentSelectedGameObject;
        if (currentSelected == null) return;

        for (int i = 0; i < languageButtons.Length; i++)
        {
            if (languageButtons[i] != null && languageButtons[i].gameObject == currentSelected)
            {
                if (currentIndex != i)
                {
                    currentIndex = i;
                }
                break;
            }
        }
    }

    private void SmoothTransition()
    {
        if (languageButtons == null || languageButtons.Length == 0) return;

        int total = languageButtons.Length;

        for (int i = 0; i < total; i++)
        {
            if (languageButtons[i] == null) continue;

            int offset = (i - currentIndex) % total;
            if (offset > total / 2) offset -= total;
            if (offset < -total / 2) offset += total;

            float targetX = offset * spacingOffset;
            Vector2 targetPosition = new Vector2(targetX, languageButtons[i].anchoredPosition.y);

            languageButtons[i].anchoredPosition = Vector2.Lerp(
                languageButtons[i].anchoredPosition,
                targetPosition,
                Time.unscaledDeltaTime * transitionSpeed
            );

            bool isSelected = (i == currentIndex);
            float targetAlpha = (Mathf.Abs(offset) <= 1) ? (isSelected ? 1f : 0.6f) : 0f;
            float targetScale = isSelected ? selectedScale : normalScale;

            CanvasGroup canvasGroup = languageButtons[i].GetComponent<CanvasGroup>();
            if (canvasGroup != null)
            {
                canvasGroup.alpha = Mathf.Lerp(canvasGroup.alpha, targetAlpha, Time.unscaledDeltaTime * transitionSpeed);
                canvasGroup.interactable = (Mathf.Abs(offset) <= 1);
                canvasGroup.blocksRaycasts = (Mathf.Abs(offset) <= 1);
            }

            Vector3 targetScaleVector = Vector3.one * targetScale;
            languageButtons[i].localScale = Vector3.Lerp(
                languageButtons[i].localScale,
                targetScaleVector,
                Time.unscaledDeltaTime * transitionSpeed
            );

            // Asegura que el elemento seleccionado esté al frente en la jerarquía visual (Order in UI)
            if (isSelected)
            {
                languageButtons[i].SetAsLastSibling();
            }
        }
    }

    private void UpdateCarouselPositions(bool instant)
    {
        if (languageButtons == null || languageButtons.Length == 0) return;

        int total = languageButtons.Length;

        for (int i = 0; i < total; i++)
        {
            if (languageButtons[i] == null) continue;

            int offset = (i - currentIndex) % total;
            if (offset > total / 2) offset -= total;
            if (offset < -total / 2) offset += total;

            float targetX = offset * spacingOffset;
            Vector2 targetPosition = new Vector2(targetX, languageButtons[i].anchoredPosition.y);
            bool isSelected = (i == currentIndex);
            float targetAlpha = (Mathf.Abs(offset) <= 1) ? (isSelected ? 1f : 0.6f) : 0f;
            float targetScale = isSelected ? selectedScale : normalScale;

            if (instant)
            {
                languageButtons[i].anchoredPosition = targetPosition;
                languageButtons[i].localScale = Vector3.one * targetScale;

                CanvasGroup canvasGroup = languageButtons[i].GetComponent<CanvasGroup>();
                if (canvasGroup != null)
                {
                    canvasGroup.alpha = targetAlpha;
                    canvasGroup.interactable = (Mathf.Abs(offset) <= 1);
                    canvasGroup.blocksRaycasts = (Mathf.Abs(offset) <= 1);
                }
            }
        }
    }

    public void SetSelectedIndex(int index)
    {
        if (index >= 0 && index < languageButtons.Length)
        {
            currentIndex = index;
            if (languageButtons[currentIndex] != null && EventSystem.current != null)
            {
                EventSystem.current.SetSelectedGameObject(null);
                EventSystem.current.SetSelectedGameObject(languageButtons[currentIndex].gameObject);
            }
        }
    }
}