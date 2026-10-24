using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class LanguageCarousel : MonoBehaviour
{
    [SerializeField] private RectTransform[] languageButtons;
    [SerializeField] private GameObject[] selectionFrames;
    [SerializeField] private float spacingOffset = 220f;
    [SerializeField] private float transitionSpeed = 12f;
    [SerializeField] private float selectedScale = 1.2f;
    [SerializeField] private float normalScale = 0.9f;
    [SerializeField] private Button backButtonToRelease;

    private int currentIndex = 0;
    private bool isLocked = false;

    private void Start()
    {
        UpdateCarouselPositions(true);
        UpdateSelectionFrames();
    }

    private void Update()
    {
        if (EventSystem.current == null) return;

        GameObject currentSelected = EventSystem.current.currentSelectedGameObject;
        bool isCurrentSelectedInCarousel = IsObjectInCarousel(currentSelected);

        if (isLocked)
        {
            if (isCurrentSelectedInCarousel && CheckConfirmInputPressed())
            {
                UnlockSelection();
            }
        }
        else
        {
            if (isCurrentSelectedInCarousel)
            {
                CheckCurrentSelection(currentSelected);

                if (CheckConfirmInputPressed())
                {
                    LockSelection();
                }
            }
        }

        SmoothTransition();
    }

    private bool IsObjectInCarousel(GameObject obj)
    {
        if (obj == null) return false;

        for (int i = 0; i < languageButtons.Length; i++)
        {
            if (languageButtons[i] != null && languageButtons[i].gameObject == obj)
            {
                return true;
            }
        }
        return false;
    }

    private void CheckCurrentSelection(GameObject currentSelected)
    {
        for (int i = 0; i < languageButtons.Length; i++)
        {
            if (languageButtons[i] != null && languageButtons[i].gameObject == currentSelected)
            {
                if (currentIndex != i)
                {
                    currentIndex = i;
                    UpdateSelectionFrames();
                }
                break;
            }
        }
    }

    private bool CheckConfirmInputPressed()
    {
        return (Gamepad.current != null && Gamepad.current.buttonSouth.wasPressedThisFrame) ||
               (Keyboard.current != null && Keyboard.current.enterKey.wasPressedThisFrame) ||
               (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame);
    }

    public void LockSelection()
    {
        isLocked = true;

        if (backButtonToRelease != null && EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(backButtonToRelease.gameObject);
        }
    }

    public void UnlockSelection()
    {
        isLocked = false;
        SetSelectedIndex(currentIndex);
    }

    private void UpdateSelectionFrames()
    {
        if (selectionFrames == null) return;

        for (int i = 0; i < selectionFrames.Length; i++)
        {
            if (selectionFrames[i] != null)
            {
                selectionFrames[i].SetActive(i == currentIndex);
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

                // El control puede navegar a los lados solo si no está bloqueado.
                canvasGroup.interactable = isLocked ? isSelected : (Mathf.Abs(offset) <= 1);

                // El ratón ignora por completo las banderas de los lados, evitando interacciones accidentales.
                canvasGroup.blocksRaycasts = isSelected;
            }

            Vector3 targetScaleVector = Vector3.one * targetScale;
            languageButtons[i].localScale = Vector3.Lerp(
                languageButtons[i].localScale,
                targetScaleVector,
                Time.unscaledDeltaTime * transitionSpeed
            );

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
                    canvasGroup.interactable = isLocked ? isSelected : (Mathf.Abs(offset) <= 1);
                    canvasGroup.blocksRaycasts = isSelected;
                }
            }
        }
    }

    public void SetSelectedIndex(int index)
    {
        if (index >= 0 && index < languageButtons.Length)
        {
            currentIndex = index;
            UpdateSelectionFrames();
            if (languageButtons[currentIndex] != null && EventSystem.current != null)
            {
                EventSystem.current.SetSelectedGameObject(null);
                EventSystem.current.SetSelectedGameObject(languageButtons[currentIndex].gameObject);
            }
        }
    }
}