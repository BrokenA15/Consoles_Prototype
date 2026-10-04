using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "EelElectricAttack",
    menuName = "Eel/Attacks/Electric Attack"
)]
public class EelElectricAttack : EelAttackData
{
    [Header("Timing")]
    [Min(0f)]
    [SerializeField] private float warningDuration = 1.5f;

    [Min(0f)]
    [SerializeField] private float damageDuration = 1f;

    public override IEnumerator Execute(
        EelAttackController controller
    )
    {
        IReadOnlyList<Transform> warningPatterns = controller.ElectricWarningPatterns;

        if (warningPatterns.Count == 0)
        {
            yield break;
        }

        Transform selectedPattern = warningPatterns[Random.Range(0, warningPatterns.Count)];

        if (selectedPattern == null)
            yield break;

        EelElectricWarning[] warnings =
            selectedPattern.GetComponentsInChildren<EelElectricWarning>(true);

        if (warnings.Length == 0)
        {
            yield break;
        }

        foreach (EelElectricWarning warning in warnings)
        {
            if (warning == null)
                continue;

            warning.ShowWarning();
        }

        yield return new WaitForSeconds(
            warningDuration
        );

        foreach (EelElectricWarning warning in warnings)
        {
            if (warning == null)
                continue;

            warning.ActivateDamage();
        }

        yield return new WaitForSeconds(
            damageDuration
        );

        foreach (EelElectricWarning warning in warnings)
        {
            if (warning == null)
                continue;

            warning.Hide();
        }
    }
}