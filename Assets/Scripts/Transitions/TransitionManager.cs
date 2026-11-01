using UnityEngine;
using UnityEngine.EventSystems;
using System;
using System.Collections;

public class TransitionManager : MonoBehaviour
{
    public static TransitionManager Instance { get; private set; }

    [SerializeField] private Animator transitionAnimator;
    [SerializeField] private float transitionHalfTime = 0.5f;

    public bool IsTransitioning { get; private set; }

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        if (transitionAnimator != null)
        {
            transitionAnimator.gameObject.SetActive(false);
        }
    }

    public void PlayTransition(Action onMidTransition, Action onTransitionEnd = null)
    {
        if (IsTransitioning) return;
        StartCoroutine(TransitionRoutine(onMidTransition, onTransitionEnd));
    }

    private IEnumerator TransitionRoutine(Action onMidTransition, Action onTransitionEnd)
    {
        IsTransitioning = true;

        // Bloqueo seguro: En lugar de apagar el EventSystem, deshabilitamos su navegación
        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.sendNavigationEvents = false;
        }

        if (transitionAnimator != null)
        {
            transitionAnimator.gameObject.SetActive(true);
            transitionAnimator.SetTrigger("Start");
        }

        yield return new WaitForSecondsRealtime(transitionHalfTime);

        onMidTransition?.Invoke();

        if (transitionAnimator != null)
        {
            transitionAnimator.SetTrigger("End");
        }

        yield return new WaitForSecondsRealtime(transitionHalfTime);

        if (transitionAnimator != null)
        {
            transitionAnimator.gameObject.SetActive(false);
        }

        // Restauración segura
        if (EventSystem.current != null)
        {
            EventSystem.current.sendNavigationEvents = true;
        }

        onTransitionEnd?.Invoke();
        IsTransitioning = false;
    }
}