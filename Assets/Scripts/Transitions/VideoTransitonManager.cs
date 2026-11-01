using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

public class VideoTransitionManager : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private GameObject videoScreenPanel;
    [SerializeField] private VideoPlayer videoPlayer;
    [SerializeField] private RawImage targetRawImage;
    [SerializeField] private GameObject currentActivePanel;

    private void Awake()
    {
        if (videoScreenPanel != null)
        {
            videoScreenPanel.SetActive(false);
        }
    }

    public void PlayTransitionAndLoadScene(string sceneName)
    {
        StartCoroutine(ForcePlaySceneRoutine(sceneName));
    }

    public void PlayTransitionAndOpenPanel(GameObject panelToOpen)
    {
        StartCoroutine(ForcePlayPanelRoutine(panelToOpen));
    }

    private IEnumerator ForcePlaySceneRoutine(string sceneName)
    {
        if (videoScreenPanel != null && videoPlayer != null)
        {
            videoScreenPanel.SetActive(true);

            // Configuraciones para forzar la reproducción sin bloqueos
            videoPlayer.waitForFirstFrame = false;
            videoPlayer.skipOnDrop = true;
            videoPlayer.Prepare();

            float timer = 0f;
            while (!videoPlayer.isPrepared && timer < 1.5f)
            {
                timer += Time.unscaledDeltaTime;
                yield return null;
            }

            if (targetRawImage != null && videoPlayer.texture != null)
            {
                targetRawImage.texture = videoPlayer.texture;
            }

            videoPlayer.Play();

            // Esperamos a que termine o aseguramos un respaldo de tiempo
            while (videoPlayer.isPlaying)
            {
                yield return null;
            }

            SceneManager.LoadScene(sceneName);
        }
    }

    private IEnumerator ForcePlayPanelRoutine(string panelToOpen)
    {
        if (videoScreenPanel != null && videoPlayer != null)
        {
            videoScreenPanel.SetActive(true);

            videoPlayer.waitForFirstFrame = false;
            videoPlayer.skipOnDrop = true;
            videoPlayer.Prepare();

            float timer = 0f;
            while (!videoPlayer.isPrepared && timer < 1.5f)
            {
                timer += Time.unscaledDeltaTime;
                yield return null;
            }

            if (targetRawImage != null && videoPlayer.texture != null)
            {
                targetRawImage.texture = videoPlayer.texture;
            }

            videoPlayer.Play();

            while (videoPlayer.isPlaying)
            {
                yield return null;
            }

            if (currentActivePanel != null)
            {
                currentActivePanel.SetActive(false);
            }

            if (panelToOpen != null)
            {
                panelToOpen.SetActive(true);
                currentActivePanel = panelToOpen;
            }

            videoScreenPanel.SetActive(false);
        }
    }
}