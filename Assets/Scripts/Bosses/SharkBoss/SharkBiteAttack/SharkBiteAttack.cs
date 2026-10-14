using System.Collections;
using UnityEngine;

public class SharkBiteAttack : SharkAttack
{
    private SharkBiteAttackData data;
    
    private float biteGapAngle;
    private float biteRotationAngle;

    
    public SharkBiteAttack(
        SharkAttackController controller,
        SharkBiteAttackData data
    ) : base(controller)
    {
        this.data = data;
    }

    public override IEnumerator Execute()
    {
        yield return PauseUtility.WaitForSecondsPausable(data.preparationTime);

        Vector2 originalPosition =
            controller.SharkTransform.position;
        
        Vector2 outsidePosition =
            controller.SharkMovement.GetOutsidePosition(
                Vector2.left
            );

        while (!controller.SharkMovement.HasReached(
            outsidePosition))
        {
            controller.SharkMovement.MoveTo(
                outsidePosition,
                data.exitSpeed
            );

            yield return new WaitForFixedUpdate();
        }

        controller.SharkMovement.SetPosition(
            outsidePosition
        );
        
        controller.SharkMovement.SetSharkVisible(false);
        controller.SharkMovement.SetContactHitbox(false);

        Vector2 targetPosition =
            controller.PlayerTransform.position;
        
        ShowWarning(
            targetPosition,
            data.warningStartSize
        );

        float elapsedTime = 0f;

        while (elapsedTime < data.warningDuration)
        {
            if (PauseManager.Instance != null && PauseManager.Instance.IsPaused)
            {
                yield return null;
                continue;
            }
            float deltaTime = Time.deltaTime;
            
            elapsedTime += deltaTime;
            
            Vector2 playerPosition =
                controller.PlayerTransform.position;

            Vector2 currentWarningPosition =
                controller.SharkBiteWarning.transform.position;

            Vector2 newWarningPosition =
                Vector2.MoveTowards(
                    currentWarningPosition,
                    playerPosition,
                    data.warningFollowSpeed *
                    Time.deltaTime
                );

            controller.SharkBiteWarning.SetPosition(
                newWarningPosition
            );
            
            float progress =
                Mathf.Clamp01(
                    elapsedTime /
                    data.warningDuration
                );

            float currentSize =
                Mathf.Lerp(
                    data.warningStartSize,
                    data.warningEndSize,
                    progress
                );

            SetWarningSize(currentSize);
            yield return null;
        }
        
        Vector2 bitePosition =
            controller.SharkWarning.transform.position;
        
        controller.SharkMovement.SetPosition(
            bitePosition
        );
        
        controller.SharkBiteWarning.Hide();
        
        controller.SharkMovement.SetSharkVisible(
            true
        );
        controller.SharkMovement.SetContactHitbox(true);
        yield return StartBite(
            bitePosition
        );
        
        controller.SharkMovement.SetSharkVisible(
            false
        );
        controller.SharkMovement.SetContactHitbox(false);

        controller.SharkMovement.SetPosition(
            outsidePosition
        );
        
        while (!controller.SharkMovement.HasReached(
            originalPosition))
        {
            controller.SharkMovement.MoveTo(
                originalPosition,
                data.returnSpeed
            );

            yield return new WaitForFixedUpdate();
        }

        controller.SharkMovement.SetPosition(
            originalPosition
        );
        
        controller.SharkBiteWarning.Hide();
        controller.SharkMovement.SetSharkVisible(true);
        controller.SharkMovement.SetContactHitbox(true);
    }

    private void ShowWarning(
        Vector2 position,
        float size
    )
    {
        controller.SharkBiteWarning.Show(
            position,
            size
        );
    }

    private void SetWarningSize(float size)
    {
        controller.SharkBiteWarning.SetSize(size);
    }

    private int GetBulletCount()
    {
        BossHealth.BossPhase currentPhase = controller.BossHealth.CurrentPhase;

        if (currentPhase == BossHealth.BossPhase.Phase1)
        {
            return Random.Range(data.biteBulletsPerBurstP1, data.biteBulletsPerBurstP1 + 1);
        }
        return Random.Range(data.biteBulletsPerBurstP2, data.biteBulletsPerBurstP2 + 1);
    }
    private IEnumerator StartBite(Vector2 bitePosition)
    {
        biteGapAngle = 0f;
        BossHealth.BossPhase currentPhase = controller.BossHealth.CurrentPhase;
        int bulletCount = GetBulletCount();
        for (int i = 0; i < data.biteBursts; i++)
        {
            if (controller.SharkBulletSpawner != null)
            {
                if (PauseManager.Instance != null && PauseManager.Instance.IsPaused)
                {
                    yield return null;
                    i--;
                    continue;
                }
                controller.SharkBulletSpawner.SpawnBiteRing(
                        bitePosition, bulletCount, data.biteBulletSpeed,
                        data.biteBulletDamage, data.biteGapSize, biteRotationAngle);
            }
            
            biteRotationAngle += data.BiteRotationStep;
            biteRotationAngle %= 360f;

            yield return PauseUtility.WaitForSecondsPausable(data.biteBurstInterval);
        }
    }
}