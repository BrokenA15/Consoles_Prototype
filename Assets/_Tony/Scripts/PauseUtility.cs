using UnityEngine;
using System.Collections;

public class PauseUtility : MonoBehaviour
{
    public static IEnumerator WaitForSecondsPausable(float duration)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            if (PauseManager.Instance == null || !PauseManager.Instance.IsPaused)
            {
                elapsed += Time.deltaTime;
            }
            yield return null;
        }
    }
}
