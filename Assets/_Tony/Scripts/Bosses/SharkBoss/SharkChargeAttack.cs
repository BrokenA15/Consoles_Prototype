using System.Collections;
using UnityEngine;

public class SharkChargeAttack : SharkAttack
{
    private SharkChargeAttackData data;

    public SharkChargeAttack(
        SharkAttackController controller,
        SharkChargeAttackData data
    ) : base(controller)
    {
        this.data = data;
    }

    public override IEnumerator Execute()
    {
        yield return new WaitForSeconds(
            data.preparationTime
        );

        Vector2 originalPosition =
            controller.SharkTransform.position;

        int chargeCount = Random.Range(
            data.minCharges,
            data.maxCharges + 1
        );
        
        bool firstChargeFromLeft = true;
        
        Vector2 firstLane = GetPlayerLane();

        Vector2 firstOutsidePosition =
            GetOutsidePosition(
                firstLane.y,
                firstChargeFromLeft
            );

        while (!controller.SharkMovement.HasReached(
            firstOutsidePosition))
        {
            controller.SharkMovement.MoveTo(
                firstOutsidePosition,
                data.exitSpeed
            );

            yield return new WaitForFixedUpdate();
        }

        controller.SharkMovement.SetPosition(
            firstOutsidePosition
        );

        for (int i = 0; i < chargeCount; i++)
        {
            bool chargeFromLeft;
            Vector2 lane;

            if (i == 0)
            {
              
                chargeFromLeft = firstChargeFromLeft;
                lane = firstLane;
            }
            else
            {
             
                chargeFromLeft = Random.value < 0.5f;
                lane = GetPlayerLane();
            }

            Vector2 startPosition =
                GetOutsidePosition(
                    lane.y,
                    chargeFromLeft
                );

            Vector2 endPosition =
                GetOppositeOutsidePosition(
                    lane.y,
                    chargeFromLeft
                );

           
            controller.SharkMovement.SetPosition(
                startPosition
            );

         
            controller.SharkWarning.ShowHorizontalWarning(
                lane.y,
                controller.SharkMovement.GetArenaMinBounds().x,
                controller.SharkMovement.GetArenaMaxBounds().x
            );

            yield return new WaitForSeconds(
                data.warningDuration
            );

            controller.SharkWarning.HideWarning();

            if (controller.SharkBulletSpawner != null)
            {
                controller.StartCoroutine(
                    controller.SharkBulletSpawner.SpawnChargeTrail(
                        startPosition,
                        endPosition,
                        data.chargeSpeed
                    )
                );
            }
            
            // Carga.
            while (!controller.SharkMovement.HasReached(
                endPosition))
            {
                controller.SharkMovement.MoveTo(
                    endPosition,
                    data.chargeSpeed
                );

                yield return new WaitForFixedUpdate();
            }

            controller.SharkMovement.SetPosition(
                endPosition
            );

            if (i < chargeCount - 1)
            {
                yield return new WaitForSeconds(
                    data.timeBetweenCharges
                );
            }
        }

       
        Vector2 leftOutsidePosition =
            GetOutsidePosition(
                originalPosition.y,
                true
            );

        controller.SharkMovement.SetPosition(
            leftOutsidePosition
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

        controller.SharkWarning.HideWarning();
    }

    private Vector2 GetRandomLane()
    {
        Vector2 minBounds =
            controller.SharkMovement.GetArenaMinBounds();

        Vector2 maxBounds =
            controller.SharkMovement.GetArenaMaxBounds();

        float y = Random.Range(
            minBounds.y + data.laneMargin,
            maxBounds.y - data.laneMargin
        );

        return new Vector2(0f, y);
    }

    private Vector2 GetPlayerLane()
    {
        Vector2 playerPosition =
            controller.PlayerTransform.position;

        Vector2 minBounds =
            controller.SharkMovement.GetArenaMinBounds();

        Vector2 maxBounds =
            controller.SharkMovement.GetArenaMaxBounds();

        float y = Mathf.Clamp(
            playerPosition.y,
            minBounds.y + data.laneMargin,
            maxBounds.y - data.laneMargin
        );

        return new Vector2(
            0f,
            y
        );
    }
    
    private Vector2 GetOutsidePosition(
        float y,
        bool fromLeft
    )
    {
        Vector2 minBounds =
            controller.SharkMovement.GetArenaMinBounds();

        Vector2 maxBounds =
            controller.SharkMovement.GetArenaMaxBounds();

        float outsideDistance =
            controller.SharkMovement.GetOutsideDistance();

        if (fromLeft)
        {
            return new Vector2(
                minBounds.x - outsideDistance,
                y
            );
        }

        return new Vector2(
            maxBounds.x + outsideDistance,
            y
        );
    }

    private Vector2 GetOppositeOutsidePosition(
        float y,
        bool fromLeft
    )
    {
        Vector2 minBounds =
            controller.SharkMovement.GetArenaMinBounds();

        Vector2 maxBounds =
            controller.SharkMovement.GetArenaMaxBounds();

        float outsideDistance =
            controller.SharkMovement.GetOutsideDistance();

        if (fromLeft)
        {
            return new Vector2(
                maxBounds.x + outsideDistance,
                y
            );
        }

        return new Vector2(
            minBounds.x - outsideDistance,
            y
        );
    }
}