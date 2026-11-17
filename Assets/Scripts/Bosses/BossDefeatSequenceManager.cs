using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BossDefeatSequenceManager : MonoBehaviour
{
    public static BossDefeatSequenceManager Instance { get; private set; }

    [Header("Player")]
    [SerializeField] private MovimientoJugador playerMovement;
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private Rigidbody2D playerRigidbody;
    [SerializeField] private PlayerShoot playerShoot;
    
    [Header("Boss Shake")]
    [SerializeField] private Transform bossVisualTransform;
    [SerializeField] private Animator deathAnim1;
    [SerializeField] private Transform secondBossVisualTransform;
    [SerializeField] private Animator deathAnim2;
    [SerializeField, Min(0f)] private float shakeDuration = 5f;
    [SerializeField, Min(0f)] private float shakeMagnitude = 0.15f;

    [Header("Screen Fade")]
    [SerializeField] private CanvasGroup fadeGroup;
    [SerializeField, Min(0f)] private float fadeDuration = 1f;
    [SerializeField] private string targetSceneName = "BossSelector";

    [Header("Boss Components To Stop")]
    [SerializeField] private Behaviour[] bossBehavioursToStop;

    [Header("Eel Components")]
    [SerializeField] private EelMovement[] eelMovementsToStop;
    [SerializeField] private EelAttackController[] eelAttackControllersToStop;
    private bool _sequenceStarted;

     private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        deathAnim1.SetBool("IsDead", false);

        if (deathAnim2 != null)
        {
            deathAnim2.SetBool("IsDead", false);
        }
        
        if (playerMovement == null)
            playerMovement = FindFirstObjectByType<MovimientoJugador>();

        if (playerHealth == null)
            playerHealth = FindFirstObjectByType<PlayerHealth>();

        if (playerRigidbody == null && playerMovement != null)
            playerRigidbody = playerMovement.GetComponent<Rigidbody2D>();

        if (playerShoot == null)
            playerShoot = FindFirstObjectByType<PlayerShoot>();
        
        if (fadeGroup != null)
        {
            fadeGroup.alpha = 0f;
            fadeGroup.interactable = false;
            fadeGroup.blocksRaycasts = false;
        }
    }

    public void BeginDefeatSequence(Transform defeatedBossTransform)
    {
        if (_sequenceStarted)
            return;

        _sequenceStarted = true;
        if (bossVisualTransform == null)
            bossVisualTransform = defeatedBossTransform;

        LockPlayer();
        StopBossBehaviours();
        StartCoroutine(DefeatSequenceRoutine());
    }

    private void LockPlayer()
    {
        if (playerMovement == null)
            playerMovement = FindFirstObjectByType<MovimientoJugador>();

        if (playerHealth == null)
            playerHealth = FindFirstObjectByType<PlayerHealth>();

        if (playerRigidbody == null && playerMovement != null)
            playerRigidbody = playerMovement.GetComponent<Rigidbody2D>();

        if (playerMovement != null)
            playerMovement.enabled = false;

        if (playerShoot == null)
            playerShoot = FindFirstObjectByType<PlayerShoot>();

        if (playerShoot != null)
            playerShoot.StopShootingPermanently();
        
        if (playerRigidbody != null)
        {
            playerRigidbody.linearVelocity = Vector2.zero;
            playerRigidbody.angularVelocity = 0f;
        }

        if (playerHealth != null)
            playerHealth.SetInvulnerable(true);
    }

    private void StopBossBehaviours()
    {
        if (eelMovementsToStop != null)
        {
            foreach (EelMovement eelMovement in eelMovementsToStop)
            {
                if (eelMovement == null)
                    continue;

                eelMovement.StopMovementPermanently();
                eelMovement.enabled = false;
            }
        }
        if (eelAttackControllersToStop != null)
        {    
            foreach (EelAttackController eelAttackController in eelAttackControllersToStop)
            {
                if (eelAttackController == null)
                    continue;
        
                eelAttackController.StopAttackingPermanently();
                eelAttackController.enabled = false;
            } 
        }
        
        if (bossBehavioursToStop != null)
        {
            foreach (Behaviour bossBehaviour in bossBehavioursToStop)
            {
                if (bossBehaviour != null && bossBehaviour != this)
                    bossBehaviour.enabled = false;
            }
        }
    }

    private IEnumerator DefeatSequenceRoutine()
    {
        yield return ShakeBoss();
        yield return FadeToBlack();

        SceneManager.LoadScene(targetSceneName);
    }

    private IEnumerator ShakeBoss()
    {
        if (shakeDuration <= 0f ||
            (bossVisualTransform == null &&
             secondBossVisualTransform == null))
        {
            yield break;
        }

        Vector3 firstOriginalPosition = bossVisualTransform != null
            ? bossVisualTransform.localPosition : Vector3.zero;

        Vector3 secondOriginalPosition = secondBossVisualTransform != null
            ? secondBossVisualTransform.localPosition : Vector3.zero;

        float elapsed = 0f;
        while (elapsed < shakeDuration)
        {
            if (IsPaused())
            {
                yield return null;
                continue;
            }
            elapsed += Time.deltaTime;
            float remaining = Mathf.Clamp01(1f - elapsed / shakeDuration);

            Vector2 firstOffset = Random.insideUnitCircle * shakeMagnitude * remaining;
            Vector2 secondOffset = Random.insideUnitCircle * shakeMagnitude * remaining;
          
            
            if (bossVisualTransform != null)
            {
                bossVisualTransform.localPosition =
                    firstOriginalPosition + new Vector3(firstOffset.x, firstOffset.y, 0f);
                deathAnim1.SetBool("IsDead", true);
            }

            if (secondBossVisualTransform != null)
            {
                secondBossVisualTransform.localPosition =
                    secondOriginalPosition + new Vector3(secondOffset.x, secondOffset.y, 0f);
                deathAnim2.SetBool("IsDead", true);
            }
            yield return null;
        }
        if (bossVisualTransform != null)
            bossVisualTransform.localPosition = firstOriginalPosition;

        if (secondBossVisualTransform != null)
            secondBossVisualTransform.localPosition = secondOriginalPosition;

    }
    
    private IEnumerator FadeToBlack()
    {
        if (fadeGroup == null)
        {
            yield break;
        }

        fadeGroup.gameObject.SetActive(true);
        fadeGroup.interactable = false;
        fadeGroup.blocksRaycasts = true;
        fadeGroup.alpha = 0f;

        if (fadeDuration <= 0f)
        {
            fadeGroup.alpha = 1f;
            yield break;
        }

        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            if (!IsPaused())
                elapsed += Time.deltaTime;

            fadeGroup.alpha = Mathf.Clamp01(elapsed / fadeDuration);
            yield return null;
        }
        fadeGroup.alpha = 1f;
    }

    private bool IsPaused()
    {
        return PauseManager.Instance != null && PauseManager.Instance.IsPaused;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
