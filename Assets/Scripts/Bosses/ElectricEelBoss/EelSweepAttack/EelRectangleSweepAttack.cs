using UnityEngine;
using System.Collections;

[CreateAssetMenu(
    fileName = "EelRectangleSweepAttack",
    menuName = "Eel/Attacks/Rectangle Sweep Attack"
)]
public class EelRectangleSweepAttack : EelAttackData
{
    [Header("Prefabs")]
    [SerializeField]
    private GameObject rectangleWarningPrefab;

    [SerializeField]
    private GameObject rectangleHitboxPrefab;

    [Header("Phase 1")]
    [Min(1)]
    [SerializeField]
    private int phase1Repetitions = 4;
    [Min(0f)]
    [SerializeField]
    private float warningDuration1 = 1f;
    [Header("Phase 2")]
    [Min(1)]
    [SerializeField]
    private int phase2Repetitions = 6;
    [Min(0f)]
    [SerializeField]
    private float warningDuration2 = 1f;
    
    [Min(0f)]
    [SerializeField]
    private float hitboxDuration = 1f;

    [Header("Rectangle Sizes")]
    [SerializeField, Min(0.01f)]
    private float warningLength = 150f;

    [SerializeField, Min(0.01f)]
    private float hitboxLength = 50f;

    [SerializeField, Min(0.01f)]
    private float rectangleBaseLength = 1f;

    public override IEnumerator Execute(EelAttackController controller )
    {
        int repetitionCount = GetRepetitionCount(controller);

        float warningDuration = GetWarningDuration(controller);
        
        Transform player = controller.PlayerTransform;

        if (player == null)
        {
            yield break;
        }

        Vector2 warningPosition =player.position;

        Quaternion warningRotation = GetRandomRotation();

        GameObject currentWarning =
            Instantiate(rectangleWarningPrefab, warningPosition, warningRotation);

        SetRectangleLength(currentWarning, warningLength);

        for (int i = 0; i < repetitionCount; i++)
        {
           
            yield return PauseUtility.WaitForSecondsPausable(warningDuration);

          
            if (currentWarning != null)
            {
                Destroy(currentWarning);
            }

            GameObject rectangleHitbox =
                Instantiate(rectangleHitboxPrefab, warningPosition, warningRotation);

            SetRectangleLength(rectangleHitbox, hitboxLength);

            if (i < repetitionCount - 1)
            {
                player = controller.PlayerTransform;

                if (player == null)
                {
                    yield break;
                }

                warningPosition = player.position;

                warningRotation = GetRandomRotation();

                currentWarning = Instantiate(rectangleWarningPrefab, warningPosition, warningRotation);

                SetRectangleLength(currentWarning, warningLength);
            }
            
            yield return PauseUtility.WaitForSecondsPausable(hitboxDuration);

            if (rectangleHitbox != null)
            {
                Destroy(rectangleHitbox);
            }
        }

        if (currentWarning != null)
        {
            Destroy(currentWarning);
        }
    }

    private float GetWarningDuration(EelAttackController controller)
    {
        EelBossHealth.BossPhase currentPhase = controller.BossHealth.CurrentPhase;

        if (currentPhase == EelBossHealth.BossPhase.Phase1)
        {
            return warningDuration1;
        }

        return warningDuration2;
    }
    
    private int GetRepetitionCount(EelAttackController controller)
    {
        EelBossHealth.BossPhase currentPhase = controller.BossHealth.CurrentPhase;

        if (currentPhase == EelBossHealth.BossPhase.Phase1)
        {
            return phase1Repetitions;
        }

        return phase2Repetitions;
    }

    private Quaternion GetRandomRotation()
    {
        float randomAngle = Random.Range(0f, 360f);

        return Quaternion.Euler(0f, 0f, randomAngle);
    }

    private void SetRectangleLength(GameObject rectangle,float targetLength)
    {
        if (rectangle == null)
            return;

        Transform rectangleTransform = rectangle.transform;

        Vector3 currentScale = rectangleTransform.localScale;

        float scaleMultiplier = targetLength / rectangleBaseLength;

        rectangleTransform.localScale =
            new Vector3(currentScale.x * scaleMultiplier, currentScale.y, currentScale.z);
    }
}
