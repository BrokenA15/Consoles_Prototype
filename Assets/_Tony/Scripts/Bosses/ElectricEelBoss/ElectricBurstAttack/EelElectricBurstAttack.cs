using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "EelElectricBurstAttack",
    menuName = "Eel/Attacks/Electric Burst Attack"
)]
public class EelElectricBurstAttack : EelAttackData
{
    [Header("Prefabs")]
    [SerializeField] private GameObject rectangleWarningPrefab;
    [SerializeField] private GameObject rectangleHitboxPrefab;
    [SerializeField] private GameObject expandingCirclePrefab;

    [Header("Point Attack")]
    [Min(0f)]
    [SerializeField] private float pointWarningDuration = 1f;

    [Min(0f)]
    [SerializeField] private float pointDamageDuration = 1f;

    [Header("Rectangle")]
    [Min(0f)]
    [SerializeField] private float rectangleWarningDuration = 1f;

    [Min(0.01f)]
    [SerializeField] private float rectangleBaseLength = 1f;

    [Header("Circle")]
    [Min(0f)]
    [SerializeField] private float circleDuration1 = 4f;
    [Min(0f)]
    [SerializeField] private float circleDuration2 = 2f;
    
    [Min(0.01f)]
    [SerializeField] private float circleStartScale = 0.1f;

    [Min(0.01f)]
    [SerializeField] private float circleEndScale = 20f;

    public override IEnumerator Execute(EelAttackController controller)
    {
        IReadOnlyList<Transform> warningPatterns =
            controller.ElectricWarningPatterns;

        if (warningPatterns.Count == 0)
        {
            yield break;
        }

        Transform selectedPattern =
            warningPatterns[
                Random.Range(
                    0,
                    warningPatterns.Count
                )
            ];

        if (selectedPattern == null)
            yield break;

        EelElectricWarning[] warningAreas =
            selectedPattern.GetComponentsInChildren<EelElectricWarning>(
                true
            );

        if (warningAreas.Length < 2)
        {
            yield break;
        }

        int firstIndex = Random.Range(0, warningAreas.Length);

        int secondIndex;

        do
        {
            secondIndex = Random.Range(0, warningAreas.Length);
        }
        while (secondIndex == firstIndex);

        EelElectricWarning firstWarningArea =
            warningAreas[firstIndex];

        EelElectricWarning secondWarningArea =
            warningAreas[secondIndex];

        if (firstWarningArea == null ||
            secondWarningArea == null)
        {
            yield break;
        }

        Transform firstPoint =
            firstWarningArea.transform;

        Transform secondPoint =
            secondWarningArea.transform;
        
        firstWarningArea.ShowWarning();
        secondWarningArea.ShowWarning();

        yield return new WaitForSeconds(
            pointWarningDuration
        );
        firstWarningArea.ActivateDamage();
        secondWarningArea.ActivateDamage();

         Vector2 firstPosition = firstPoint.position;
        
         Vector2 secondPosition = secondPoint.position;
        
         Vector2 direction = secondPosition - firstPosition;
        
         float distance = direction.magnitude;
        
         if (distance <= 0.01f)
             yield break;
        
         Vector2 center = (firstPosition + secondPosition) * 0.5f;
        
         float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

         yield return new WaitForSeconds(1f);
          GameObject rectangleWarning = Instantiate(rectangleWarningPrefab, 
              center, Quaternion.Euler(
                  0f,
                  0f,
                  angle));
         
          SetRectangleLength(rectangleWarning, distance);
         
          yield return new WaitForSeconds(rectangleWarningDuration);
          firstWarningArea.Hide();
          secondWarningArea.Hide();
          
         
          if (rectangleWarning != null)
          {
              Destroy(rectangleWarning);
          }
          
          GameObject rectangleHitbox =
              Instantiate(
                  rectangleHitboxPrefab,
                  center,
                  Quaternion.Euler(
                      0f,
                      0f,
                      angle
                  )
              );
          
          SetRectangleLength(
              rectangleHitbox,
              distance
          );

          yield return new WaitForSeconds(1f);

          if (rectangleHitbox != null)
          {
              Destroy(rectangleHitbox);
          }
          GameObject circle = Instantiate(expandingCirclePrefab, center, Quaternion.identity);

          float circleDuration = GetCircleDuration(controller);

          yield return ExpandCircle(circle, circleDuration);
    }
    
    private void SetRectangleLength(GameObject rectangle, float targetLength)
    {
        if (rectangle == null)
            return;

        Transform rectangleTransform = rectangle.transform;

        Vector3 currentScale = rectangleTransform.localScale;

        float scaleMultiplier = targetLength / rectangleBaseLength;

        rectangleTransform.localScale = new Vector3(
                currentScale.x *
                scaleMultiplier,
                currentScale.y,
                currentScale.z
            );
    }
    
    private float GetCircleDuration(
        EelAttackController controller
    )
    {
        EelBossHealth.BossPhase currentPhase =
            controller.BossHealth.CurrentPhase;

        if (currentPhase ==
            EelBossHealth.BossPhase.Phase1)
        {
            return circleDuration1;
        }

        return circleDuration2;
    }
    
    private IEnumerator ExpandCircle(GameObject circle, float circleDuration)
    {
        if (circle == null)
            yield break;

        Transform circleTransform = circle.transform;

        circleTransform.localScale = Vector3.one * circleStartScale;

        float elapsedTime = 0f;

        while (elapsedTime < circleDuration)
        {
            elapsedTime += Time.deltaTime;

            float progress = Mathf.Clamp01(elapsedTime / circleDuration);

            float currentScale = Mathf.Lerp(circleStartScale, circleEndScale, progress);

            circleTransform.localScale = Vector3.one * currentScale;

            yield return null;
        }

        circleTransform.localScale = Vector3.one * circleEndScale;

        Destroy(circle);
    }
}
