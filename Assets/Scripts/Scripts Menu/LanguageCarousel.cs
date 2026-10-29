using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class LanguageCarousel : MonoBehaviour, ISelectHandler, IDeselectHandler, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private RectTransform[] languageButtons;
    [SerializeField] private GameObject[] selectionFrames;
    [SerializeField] private GameObject visualIndicator;
    [SerializeField] private float spacingOffset = 220f;
    [SerializeField] private float transitionSpeed = 12f;
    [SerializeField] private float selectedScale = 1.2f;
    [SerializeField] private float normalScale = 0.9f;
    [SerializeField] private Button carouselContainerButton;

    private int currentIndex = 0;
    private bool isLocked = false;
    private bool isHoveredOrSelected = false;

    private void Start()
    {
        UpdateCarouselPositions(true);
        UpdateSelectionFrames();

        if (visualIndicator != null)
        {
            visualIndicator.SetActive(false);
        }
    }

    private void Update()
    {
        if (EventSystem.current == null) return;

        GameObject currentSelected = EventSystem.current.currentSelectedGameObject;
        bool isCurrentSelectedInCarousel = IsObjectInCarousel(currentSelected);

        // Verificamos si el elemento contenedor está seleccionado actualmente por teclado/mando
        bool isContainerSelected = (carouselContainerButton != null && currentSelected == carouselContainerButton.gameObject);

        if (visualIndicator != null)
        {
            visualIndicator.SetActive((isContainerSelected || isHoveredOrSelected) && !isLocked);
        }

        if (isLocked)
        {
            if (isCurrentSelectedInCarousel)
            {
                CheckCurrentSelection(currentSelected);

                if (CheckConfirmInputPressed())
                {
                    UnlockSelection();
                }
            }
        }
        else
        {
            if (isContainerSelected)
            {
                if (CheckConfirmInputPressed())
                {
                    LockSelection();
                }
            }
        }

        SmoothTransition();
    }

    public void OnSelect(BaseEventData eventData)
    {
        isHoveredOrSelected = true;
    }

    public void OnDeselect(BaseEventData eventData)
    {
        isHoveredOrSelected = false;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHoveredOrSelected = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHoveredOrSelected = false;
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

        if (visualIndicator != null)
        {
            visualIndicator.SetActive(false);
        }

        if (languageButtons[currentIndex] != null && EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(languageButtons[currentIndex].gameObject);
        }
    }

    public void UnlockSelection()
    {
        isLocked = false;

        if (carouselContainerButton != null && EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(carouselContainerButton.gameObject);
        }
    }

    private void UpdateSelectionFrames()
    {
        if (selectionFrames == null) return;

        for (int i = 0; i < selectionFrames.Length; i++)
        {
            if (selectionFrames[i] != null)
            {
                selectionFrames[i].SetActive(i == currentIndex && isLocked);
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
                canvasGroup.interactable = isLocked;
                canvasGroup.blocksRaycasts = isLocked;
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
                    canvasGroup.interactable = isLocked;
                    canvasGroup.blocksRaycasts = isLocked;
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
            if (languageButtons[currentIndex] != null && EventSystem.current != null && isLocked)
            {
                EventSystem.current.SetSelectedGameObject(null);
                EventSystem.current.SetSelectedGameObject(languageButtons[currentIndex].gameObject);
            }
        }
    }
}