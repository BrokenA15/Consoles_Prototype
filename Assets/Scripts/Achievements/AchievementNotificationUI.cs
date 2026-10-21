
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AchievementNotificationUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private RectTransform notificationPanel;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private Image achievementIcon;
    [SerializeField] private TMP_Text achievementTitle;
    [SerializeField] private TMP_Text achievementDescription;

    [Header("Animation")]
    [SerializeField] private Vector2 visiblePosition = new(-30f, -30f);
    [SerializeField] private Vector2 hiddenOffset = new(500f, 0f);
    [Min(0.01f)]
    [SerializeField] private float animationDuration = 0.3f;

    [Header("Display")]
    [Min(0f)]
    [SerializeField] private float displayDuration = 3f;

    private readonly Queue<AchievementData> notificationQueue = new();

    private Coroutine queueCoroutine;
    private Vector2 hiddenPosition;

    private void Awake()
    {
        if (notificationPanel == null)
            notificationPanel = transform as RectTransform;

        if (canvasGroup == null && notificationPanel != null)
            canvasGroup = notificationPanel.GetComponent<CanvasGroup>();

        hiddenPosition = visiblePosition + hiddenOffset;

        HideNotification();
    }

    private void OnEnable()
    {
        SubscribeToAchievementManager();
    }

    private void Start()
    {
        // Respaldo por si el gestor aún no existía en OnEnable.
        SubscribeToAchievementManager();
    }

    private void OnDisable()
    {
        UnsubscribeFromAchievementManager();

        if (queueCoroutine != null)
        {
            StopCoroutine(queueCoroutine);
            queueCoroutine = null;
        }

        notificationQueue.Clear();
        HideNotification();
    }

    private void SubscribeToAchievementManager()
    {
        if (AchievementManager.Instance == null)
            return;

        AchievementManager.Instance.OnAchievementUnlocked -=
            HandleAchievementUnlocked;

        AchievementManager.Instance.OnAchievementUnlocked +=
            HandleAchievementUnlocked;
    }

    private void UnsubscribeFromAchievementManager()
    {
        if (AchievementManager.Instance != null)
        {
            AchievementManager.Instance.OnAchievementUnlocked -=
                HandleAchievementUnlocked;
        }
    }

    private void HandleAchievementUnlocked(AchievementData achievement)
    {
        if (achievement == null)
            return;

        notificationQueue.Enqueue(achievement);

        if (queueCoroutine == null)
            queueCoroutine = StartCoroutine(ProcessNotificationQueue());
    }

    private IEnumerator ProcessNotificationQueue()
    {
        while (notificationQueue.Count > 0)
        {
            AchievementData achievement = notificationQueue.Dequeue();

            UpdateNotificationContent(achievement);

            yield return AnimateNotification(
                hiddenPosition,
                visiblePosition,
                0f,
                1f
            );

            float elapsed = 0f;

            while (elapsed < displayDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }

            yield return AnimateNotification(
                visiblePosition,
                hiddenPosition,
                1f,
                0f
            );
        }

        HideNotification();
        queueCoroutine = null;
    }

    private void UpdateNotificationContent(AchievementData achievement)
    {
        if (achievementTitle != null)
            achievementTitle.text = achievement.AchievementName;

        if (achievementDescription != null)
            achievementDescription.text = achievement.Description;

        if (achievementIcon != null)
        {
            achievementIcon.sprite = achievement.Icon;
            achievementIcon.enabled = achievement.Icon != null;
        }
    }

    private IEnumerator AnimateNotification(
        Vector2 startPosition,
        Vector2 targetPosition,
        float startAlpha,
        float targetAlpha)
    {
        if (notificationPanel == null || canvasGroup == null)
            yield break;

        notificationPanel.gameObject.SetActive(true);

        float elapsed = 0f;

        notificationPanel.anchoredPosition = startPosition;
        canvasGroup.alpha = startAlpha;

        while (elapsed < animationDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(elapsed / animationDuration);

            float easedProgress = Mathf.SmoothStep(0f, 1f, progress);

            notificationPanel.anchoredPosition = Vector2.Lerp(
                startPosition,
                targetPosition,
                easedProgress
            );

            canvasGroup.alpha = Mathf.Lerp(
                startAlpha,
                targetAlpha,
                easedProgress
            );

            yield return null;
        }

        notificationPanel.anchoredPosition = targetPosition;
        canvasGroup.alpha = targetAlpha;
    }

    private void HideNotification()
    {
        if (notificationPanel != null)
        {
            notificationPanel.anchoredPosition = hiddenPosition;
            notificationPanel.gameObject.SetActive(false);
        }

        if (canvasGroup != null)
            canvasGroup.alpha = 0f;
    }
}
